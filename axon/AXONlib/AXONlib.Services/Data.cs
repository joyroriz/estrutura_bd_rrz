using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using AXONlib.Helpers;
using AXONlib.Models;
using FirebirdSql.Data.FirebirdClient;

namespace AXONlib.Services;

public class Data
{
	private readonly bool isDebug;

	private readonly string defaultStatus = "P";

	private readonly string notificationTableName = "AXON_LOG_NOTIFICACAO";

	private readonly Log log;

	private readonly CommonHelper cmmhelper;

	private readonly AppConfigModel appConfigModel;

	private readonly List<AxonNotification> axonNotificationModelList;

	private List<Notification> notificationList;

	private List<Notification> notificationListSend;

	private string debugText;

	private FbCommand rootCmd;

	private Connection rootConn;

	private FbDataReader rootDr;

	public Data(AppConfigModel appConfigModel, List<AxonNotification> axonNotificationModelList)
	{
		isDebug = bool.Parse(appConfigModel.systemDebug);
		this.appConfigModel = appConfigModel;
		this.axonNotificationModelList = axonNotificationModelList;
		log = new Log();
		cmmhelper = new CommonHelper();
	}

	private Notification CreateSendNotificationModel(string campaignId, string campaignName, string cpf, string name, string fone, string dtRef, string finalMsg, string status, string docNumber, string attType, string profCode, string profName, string channel, string instance, string value, string dynParams)
	{
		return new Notification
		{
			campaingNumber = campaignId,
			campaignName = campaignName,
			cpf = cpf,
			name = name,
			phone = fone,
			dtRef = dtRef,
			message = finalMsg,
			dtSend = null,
			status = status,
			documentNumber = docNumber,
			attendanceType = attType,
			professionalCode = profCode,
			professionalName = profName,
			channel = channel,
			instance = instance,
			value = value,
			dynParams = dynParams
		};
	}

	public bool CreateQueueNotifications()
	{
		bool success = false;
		debugText = "[DEBUG] [CreateQueueNotifications]";
		try
		{
			List<AxonNotification> connLocalDataList = axonNotificationModelList.FindAll((AxonNotification el) => el.integracao_id == 1 || el.integracao_id == 3);
			if (isDebug)
			{
				log.RecordLog($"{debugText} [connLocalDataList] Count: {connLocalDataList.Count}");
			}
			for (int i = 0; i < connLocalDataList.Count; i++)
			{
				AxonNotification el2 = connLocalDataList[i];
				notificationList = new List<Notification>();
				if (isDebug)
				{
					log.RecordLog(debugText + " [connLocalData]: " + el2.host + ", " + el2.endereco);
					log.RecordLog($"{debugText} [notificationScriptList] Count: {el2.notificacoes.Count}");
				}
				rootConn = new Connection(el2.host, "", el2.endereco, el2.usuario, el2.senha);
				using (rootCmd = new FbCommand("", rootConn.ToConnectFirebird()))
				{
					for (int ii = 0; ii < el2.notificacoes.Count; ii++)
					{
						AxonNotificationScript ell = el2.notificacoes[ii];
						int rowCount = 0;
						string scriptSql = ell.sql.Replace("dd/MM/yyyy", DateTime.Now.AddDays(Convert.ToInt32(ell.regra_envio_dias)).ToString("yyyy.MM.dd"));
						rootCmd.CommandText = scriptSql.Replace("\"", "'");
						if (isDebug)
						{
							log.RecordLog(debugText + " [scriptSql]: " + cmmhelper.messQuery(rootCmd.CommandText));
						}
						rootDr = rootCmd.ExecuteReader();
						while (rootDr.Read())
						{
							CreateMessages(ell);
							rowCount++;
						}
						rootDr.Close();
					}
					CreateMessagesQueue();
					RemoveOldMessagesFromQueue();
					rootConn.DisconnectFirebird(rootCmd.Connection);
					FbConnection.ClearAllPools();
				}
			}
			success = true;
			return success;
		}
		catch (Exception ex)
		{
			if (rootCmd != null)
			{
				rootConn.DisconnectFirebird(rootCmd.Connection);
				FbConnection.ClearAllPools();
			}
			log.RecordLog(ex.ToString());
			return success;
		}
	}

	public bool SendNotificationDataToApi()
	{
		bool success = false;
		try
		{
			List<AxonNotification> connLocalDataList = axonNotificationModelList.FindAll((AxonNotification el) => el.integracao_id == 1 || el.integracao_id == 3);
			if (isDebug)
			{
				log.RecordLog($"{debugText} [connLocalDataList] Count: {connLocalDataList.Count}");
			}
			for (int i = 0; i < connLocalDataList.Count; i++)
			{
				notificationListSend = new List<Notification>();
				AxonNotification el2 = connLocalDataList[i];
				if (isDebug)
				{
					log.RecordLog(debugText + " [connLocalData]: " + el2.host + ", " + el2.endereco);
					log.RecordLog($"{debugText} [notificationScriptList] Count: {el2.notificacoes.Count}");
				}
				rootConn = new Connection(el2.host, "", el2.endereco, el2.usuario, el2.senha);
				using (rootCmd = new FbCommand("", rootConn.ToConnectFirebird()))
				{
					SelectMessagesFromQueue();
					if (notificationListSend.Count > 0)
					{
						List<Notification> newDataListNotificationSendWhatApp = new List<Notification>();
						List<Notification> newDataListNotificationSendSms = new List<Notification>();
						WhatsApp whatsAppHelper = new WhatsApp();
						foreach (Notification item3 in notificationListSend)
						{
							if (item3.channel.ToUpper().Equals(MsgChannel.WHATSAPP.ToString()))
							{
								newDataListNotificationSendWhatApp.Add(item3);
							}
							else
							{
								newDataListNotificationSendSms.Add(item3);
							}
						}
						WhatsAppAdiantiUnofficialAPI whatsAdiantiApi = new WhatsAppAdiantiUnofficialAPI(appConfigModel);
						List<WhatsAppAdiantiAPIBody> newDataListWhatsAdiantiSend = whatsAppHelper.ConvertSmsModelToWhatsAdiantiModel(newDataListNotificationSendWhatApp, el2.endereco);
						if (newDataListWhatsAdiantiSend.Count > 0)
						{
							foreach (WhatsAppAdiantiAPIBody item in whatsAdiantiApi.SendWhatsMsgToApi(newDataListWhatsAdiantiSend))
							{
								if (!string.IsNullOrEmpty(item.status) && item.status.Equals("success"))
								{
									newDataListNotificationSendWhatApp.Find((Notification x) => x.id.Equals(item.nrSeq)).status = "00";
								}
							}
						}
						AxonNotification connSettings = axonNotificationModelList.Find((AxonNotification ell) => ell.integracao_id == 2);
						notificationListSend.Clear();
						if (newDataListNotificationSendSms.Count > 0)
						{
							OtimaAPI otima = new OtimaAPI(newDataListNotificationSendSms, appConfigModel.systemCnpj, connSettings.host, connSettings.usuario, connSettings.senha);
							notificationListSend.AddRange(otima.SendSmsToApi());
						}
						notificationListSend.AddRange(newDataListNotificationSendWhatApp);
						foreach (Notification item2 in notificationListSend)
						{
							rootCmd.CommandText = string.Format("UPDATE {0}\r\n                                SET IE_STATUS = '{1}',\r\n                                DT_ENVIO = '{2}'\r\n                                WHERE NR_SEQUENCIA = {3};", notificationTableName, item2.status, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), Convert.ToInt32(item2.id));
							rootCmd.ExecuteNonQuery();
						}
					}
					else
					{
						log.RecordLog("Os dados de Notificações já foram enviados ou não possui dados.");
					}
					rootConn.DisconnectFirebird(rootCmd.Connection);
					FbConnection.ClearAllPools();
				}
			}
			success = true;
			return success;
		}
		catch (Exception ex)
		{
			log.RecordLog(ex.ToString());
			if (rootCmd != null)
			{
				rootConn.DisconnectFirebird(rootCmd.Connection);
				FbConnection.ClearAllPools();
				return success;
			}
			return success;
		}
	}

	private void CreateMessages(AxonNotificationScript ell)
	{
		StringBuilder sbDynParams = new StringBuilder();
		if (ell.endpoit_parametros != null && ell.endpoit_parametros.Count > 0)
		{
			for (int i = 0; i < ell.endpoit_parametros.Count; i++)
			{
				EndpointParameter item = ell.endpoit_parametros[i];
				try
				{
					sbDynParams.Append($"{item.sendKey}:{rootDr[item.sqlColumn]}");
				}
				catch
				{
					sbDynParams.Append(item.sendKey + ":null");
				}
				if (i + 1 < ell.endpoit_parametros.Count)
				{
					sbDynParams.Append(',');
				}
			}
		}
		string cgc_cpf = rootDr["cgc_cpf"].ToString();
		string nome = rootDr["nome"].ToString().Replace("'", "").Replace("\"", "");
		string fone1 = rootDr["fone1"].ToString();
		string fone2 = rootDr["fone2"].ToString();
		string celular = rootDr["celular"].ToString();
		string dt_referencia;
		try
		{
			dt_referencia = Convert.ToDateTime(rootDr["dt_referencia"]).ToString("yyyy.MM.dd HH:mm:ss");
		}
		catch
		{
			dt_referencia = DateTime.Now.ToString("yyyy.MM.dd HH:mm:ss");
		}
		string documento;
		try
		{
			documento = rootDr["documento"].ToString();
		}
		catch
		{
			documento = "0";
		}
		string value;
		try
		{
			value = rootDr["valor"].ToString();
		}
		catch
		{
			value = "0";
		}
		string ds_tipo_atendimento;
		try
		{
			ds_tipo_atendimento = rootDr["ds_tipo_atendimento"].ToString();
		}
		catch
		{
			ds_tipo_atendimento = "nd";
		}
		string resp_atend;
		try
		{
			resp_atend = rootDr["resp_atend"].ToString();
		}
		catch
		{
			resp_atend = "nd";
		}
		string nome_resp_atend;
		try
		{
			nome_resp_atend = rootDr["nome_resp_atend"].ToString().Replace("'", "").Replace("\"", "");
		}
		catch
		{
			nome_resp_atend = "nd";
		}
		string nome2 = nome.Split(' ')[0];
		DateTime refDate = Convert.ToDateTime(dt_referencia);
		string finalMessage = ell.mensagem.Replace("[cliente]", nome2).Replace("[profissional]", nome_resp_atend).Replace("[data_agendamento]", refDate.ToString("dd/MM/yyyy HH:mm"))
			.Replace("[data_vencimento]", refDate.ToString("dd/MM/yyyy"))
			.Replace("dd/MM/yyyy", $"{refDate:dd/MM/yyyy}")
			.Replace("HH:mm", $"{refDate:HH:mm}");
		FormatPhoneMobileB formatPhone = new FormatPhoneMobileB(appConfigModel.systemDDD);
		if (!string.IsNullOrEmpty(fone1))
		{
			string fone1Format = formatPhone.FormatNumber(fone1);
			if (!string.IsNullOrEmpty(fone1Format))
			{
				notificationList.Add(CreateSendNotificationModel(ell.id.ToString(), ell.nome, cgc_cpf, nome, fone1Format, dt_referencia, finalMessage, defaultStatus, documento, ds_tipo_atendimento, resp_atend, nome_resp_atend, ell.tipo, ell.instance_id, value, sbDynParams.ToString()));
			}
		}
		if (!string.IsNullOrEmpty(fone2) && !fone2.Equals(fone1) && !fone2.Equals(celular))
		{
			string fone2Format = formatPhone.FormatNumber(fone2);
			if (!string.IsNullOrEmpty(fone2Format))
			{
				notificationList.Add(CreateSendNotificationModel(ell.id.ToString(), ell.nome, cgc_cpf, nome, fone2Format, dt_referencia, finalMessage, defaultStatus, documento, ds_tipo_atendimento, resp_atend, nome_resp_atend, ell.tipo, ell.instance_id, value, sbDynParams.ToString()));
			}
		}
		if (!string.IsNullOrEmpty(celular) && !celular.Equals(fone1) && !celular.Equals(fone2))
		{
			string celularFormat = formatPhone.FormatNumber(celular);
			if (!string.IsNullOrEmpty(celularFormat))
			{
				notificationList.Add(CreateSendNotificationModel(ell.id.ToString(), ell.nome, cgc_cpf, nome, celularFormat, dt_referencia, finalMessage, defaultStatus, documento, ds_tipo_atendimento, resp_atend, nome_resp_atend, ell.tipo, ell.instance_id, value, sbDynParams.ToString()));
			}
		}
	}

	private void CreateMessagesQueue()
	{
		string sqlCheck = "SELECT 1 FROM RDB$RELATIONS WHERE rdb$relation_name = '" + notificationTableName + "'";
		rootCmd.CommandText = sqlCheck;
		rootDr = rootCmd.ExecuteReader();
		if (!rootDr.Read())
		{
			CreateNotificationTable();
			rootDr.Close();
		}
		if (isDebug)
		{
			log.RecordLog($"{debugText} [notificationList] Count: {notificationList.Count}");
		}
		List<Notification> notificationListDistinct = (from x in notificationList
			group x by new { x.name, x.phone, x.campaingNumber, x.professionalName } into y
			select y.First()).ToList();
		if (isDebug)
		{
			log.RecordLog($"{debugText} [notificationListDistinct] Count: {notificationListDistinct.Count}");
		}
		int insertCount = 0;
		foreach (Notification item in notificationListDistinct)
		{
			rootCmd.CommandText = "SELECT COUNT(*) \r\n                        FROM " + notificationTableName + " \r\n                        WHERE\r\n                            NR_CPF = '" + item.cpf.Replace(".", "").Replace("-", "") + "' AND\r\n                            NM_PACIENTE = '" + item.name + "' AND\r\n                            NR_FONE = '" + item.phone + "' AND\r\n                            NR_CAMPANHA = '" + item.campaingNumber + "' AND\r\n                            NM_PROFISSIONAL = '" + item.professionalName + "' AND\r\n                            CAST(DT_REFERENCIA AS DATE) = '" + Convert.ToDateTime(item.dtRef).ToString("yyyy-MM-dd") + "' AND\r\n                            COALESCE(NR_DOCUMENTO, 0) = COALESCE('" + item.documentNumber + "', 0);";
			rootDr = rootCmd.ExecuteReader();
			rootDr.Read();
			if (Convert.ToInt32(rootDr.GetValue(0)) == 0)
			{
				rootCmd.CommandText = "INSERT INTO " + notificationTableName + " (\r\n                            NR_CAMPANHA,\r\n                            DS_CAMPANHA,\r\n                            NR_CPF,\r\n                            NM_PACIENTE,\r\n                            NR_FONE,\r\n                            NR_DOCUMENTO,\r\n                            DT_REFERENCIA,\r\n                            DS_TIPO_ATENDIMENTO,\r\n                            NM_PROFISSIONAL,\r\n                            DS_MENSAGEM,\r\n                            DT_ENVIO,\r\n                            IE_STATUS,\r\n                            DT_ATUALIZACAO,\r\n                            CD_PROFISSIONAL,\r\n                            CANAL,\r\n                            INSTANCIA,\r\n                            VALOR,\r\n                            PARAMETROS\r\n                        ) VALUES (\r\n                            " + item.campaingNumber + ",\r\n                            '" + item.campaignName + "',\r\n                            '" + item.cpf.Replace(".", "").Replace("-", "") + "',\r\n                            '" + item.name + "',\r\n                            '" + item.phone + "',\r\n                            '" + item.documentNumber + "',\r\n                            '" + Convert.ToDateTime(item.dtRef).ToString("yyyy-MM-dd HH:mm:ss") + "',\r\n                            '" + item.attendanceType + "',\r\n                            '" + item.professionalName + "',\r\n                            '" + item.message + "',\r\n                            NULL,\r\n                            'P',\r\n                            '" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "',\r\n                            '" + item.professionalCode + "',\r\n                            '" + item.channel + "',\r\n                            '" + item.instance + "',\r\n                            '" + item.value + "',\r\n                            '" + item.dynParams + "'\r\n                        );";
				rootCmd.ExecuteNonQuery();
				insertCount++;
			}
			rootDr.Close();
		}
		if (isDebug)
		{
			log.RecordLog($"{debugText} [{notificationTableName}] [insertCount]: {insertCount}");
		}
	}

	private void RemoveOldMessagesFromQueue()
	{
		int previousDays = Convert.ToInt32(appConfigModel.serviceNotificationsPrevDays);
		DateTime previousDate = DateTime.Now.AddDays(previousDays);
		rootCmd.CommandText = "DELETE FROM " + notificationTableName + " WHERE CAST(DT_ATUALIZACAO AS DATE) < '" + previousDate.ToString("yyyy-MM-dd") + "';";
		if (isDebug)
		{
			log.RecordLog(debugText + " [deleteSql]: " + cmmhelper.messQuery(rootCmd.CommandText));
		}
		rootCmd.ExecuteNonQuery();
	}

	private void SelectMessagesFromQueue()
	{
		rootCmd.CommandText = $"SELECT FIRST {Convert.ToInt32(appConfigModel.servicePackageSize)} * FROM {notificationTableName} WHERE IE_STATUS = 'P';";
		if (isDebug)
		{
			log.RecordLog(debugText + " [selectFirstSql]: " + cmmhelper.messQuery(rootCmd.CommandText));
		}
		rootDr = rootCmd.ExecuteReader();
		notificationListSend.Clear();
		int selectCount = 0;
		while (rootDr.Read())
		{
			Notification dataSmsSend = new Notification();
			dataSmsSend.id = rootDr["NR_SEQUENCIA"].ToString();
			dataSmsSend.campaingNumber = rootDr["NR_CAMPANHA"].ToString();
			dataSmsSend.campaignName = rootDr["DS_CAMPANHA"].ToString();
			dataSmsSend.cpf = rootDr["NR_CPF"].ToString();
			dataSmsSend.name = rootDr["NM_PACIENTE"].ToString();
			dataSmsSend.phone = rootDr["NR_FONE"].ToString();
			dataSmsSend.documentNumber = rootDr["NR_DOCUMENTO"].ToString();
			dataSmsSend.attendanceType = rootDr["DS_TIPO_ATENDIMENTO"].ToString();
			dataSmsSend.professionalName = rootDr["NM_PROFISSIONAL"].ToString();
			dataSmsSend.message = rootDr["DS_MENSAGEM"].ToString();
			dataSmsSend.dtSend = rootDr["DT_ENVIO"].ToString();
			dataSmsSend.status = rootDr["IE_STATUS"].ToString();
			dataSmsSend.dtUpdate = rootDr["DT_ATUALIZACAO"].ToString();
			dataSmsSend.professionalCode = rootDr["CD_PROFISSIONAL"].ToString();
			dataSmsSend.channel = rootDr["CANAL"].ToString();
			dataSmsSend.instance = rootDr["INSTANCIA"].ToString();
			dataSmsSend.value = rootDr["VALOR"].ToString();
			dataSmsSend.dynParams = rootDr["PARAMETROS"].ToString();
			try
			{
				dataSmsSend.dtRef = Convert.ToDateTime(rootDr["DT_REFERENCIA"]).ToString("dd/MM/yyyy HH:mm");
			}
			catch (Exception)
			{
				dataSmsSend.dtRef = rootDr["DT_REFERENCIA"].ToString();
			}
			notificationListSend.Add(dataSmsSend);
			selectCount++;
		}
		if (isDebug)
		{
			log.RecordLog($"{debugText} [notificationListSend] Count: {notificationListSend.Count}");
		}
		rootDr.Close();
	}

	private void CreateNotificationTable()
	{
		int length = Constant.DbFileldMaxLength;
		string sqlCreate = $"CREATE TABLE {notificationTableName} (\r\n                NR_SEQUENCIA INTEGER NOT NULL PRIMARY KEY,\r\n                NR_CAMPANHA INTEGER,\r\n                DS_CAMPANHA VARCHAR({length}),\r\n                NR_CPF VARCHAR({length}),\r\n                NM_PACIENTE VARCHAR({length}),\r\n                NR_FONE VARCHAR({length}),\r\n                NR_DOCUMENTO VARCHAR({length}),\r\n                DT_REFERENCIA TIMESTAMP,\r\n                DS_TIPO_ATENDIMENTO VARCHAR({length}),\r\n                NM_PROFISSIONAL VARCHAR({length}),\r\n                DS_MENSAGEM VARCHAR(5000),\r\n                DT_ENVIO TIMESTAMP,\r\n                IE_STATUS VARCHAR({length}),\r\n                DT_ATUALIZACAO TIMESTAMP,\r\n                CD_PROFISSIONAL VARCHAR({length}),\r\n                CANAL VARCHAR({length}),\r\n                INSTANCIA VARCHAR({length}),\r\n                VALOR VARCHAR({length}),\r\n                PARAMETROS VARCHAR(5000)\r\n            );";
		string seqName = "NLE_ID_SEQUENCE";
		string trgName = "NLE_ID_TRIGGER";
		string sqlSequence = "CREATE SEQUENCE " + seqName + ";";
		string sqlTrigger = "CREATE TRIGGER " + trgName + " BEFORE INSERT\r\n                ON " + notificationTableName + " AS\r\n                BEGIN\r\n                    IF (NEW.NR_SEQUENCIA IS NULL)\r\n                THEN\r\n                    NEW.NR_SEQUENCIA = NEXT VALUE FOR " + seqName + ";\r\n                END";
		rootCmd.CommandText = sqlCreate;
		rootCmd.ExecuteNonQuery();
		rootCmd.CommandText = sqlSequence;
		rootCmd.ExecuteNonQuery();
		rootCmd.CommandText = sqlTrigger;
		rootCmd.ExecuteNonQuery();
	}
}
