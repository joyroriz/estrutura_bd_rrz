using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using AXONlib.Helpers;
using AXONlib.Models;
using FirebirdSql.Data.FirebirdClient;

namespace AXONlib.Services;

public class DataSync
{
	private readonly bool isDebug;

	private readonly Log log;

	private readonly AppConfigModel appConfigModel;

	private readonly CommonHelper cmmhelper;

	private FbCommand rootCmd;

	private Connection rootConn;

	private readonly CommonHelper commonHelper;

	public DataSync(AppConfigModel appConfigModel)
	{
		isDebug = bool.Parse(appConfigModel.systemDebug);
		this.appConfigModel = appConfigModel;
		log = new Log();
		cmmhelper = new CommonHelper();
		commonHelper = new CommonHelper();
	}

	public List<AxonIntegration> GetData(List<AxonIntegration> axonIntegrationModelList)
	{
		string debugText = "[DEBUG] [GetDataIntegration]";
		string currentSyncTable = "NONE";
		try
		{
			SystemUnit systemUnit = new CommonService().GetCompanyData(axonIntegrationModelList);
			List<AxonIntegration> axonConnModelList = axonIntegrationModelList.FindAll((AxonIntegration el) => el.integracao_id == 1 || el.integracao_id == 3);
			if (isDebug)
			{
				log.RecordLog($"{debugText} [axonConnModelList] Count: {axonConnModelList.Count}");
			}
			for (int i = 0; i < axonConnModelList.Count; i++)
			{
				AxonIntegration axonConnModel = axonConnModelList[i];
				if (isDebug)
				{
					log.RecordLog(debugText + " [connLocalData]: " + axonConnModel.host + ", " + axonConnModel.endereco);
					log.RecordLog($"{debugText} [integrationScriptList] Count: {axonConnModel.scripts.Count}");
				}
				List<AxonIntegrationScript> axonScriptModelList = axonConnModel.scripts;
				rootConn = new Connection(axonConnModel.host, "", axonConnModel.endereco, axonConnModel.usuario, axonConnModel.senha);
				using (rootCmd = new FbCommand("", rootConn.ToConnectFirebird()))
				{
					for (int j = 0; j < axonScriptModelList.Count; j++)
					{
						AxonIntegrationScript axonScript = axonScriptModelList[j];
						if (axonScript.pk != null)
						{
							currentSyncTable = axonScript.tabela;
							string fullLoad = (string.IsNullOrEmpty(axonScript.data_sincronizacao) ? "S" : "N");
							string scriptSql = axonScript.sql;
							string dtSync = (string.IsNullOrEmpty(axonScript.data_sincronizacao) ? "" : axonScript.data_sincronizacao.Split(' ')[0]);
							dynamic dynData = null;
							List<object> dynDataList = new List<object>();
							scriptSql = Regex.Replace(scriptSql, ":UNIDADE_ID", systemUnit.id.ToString(), RegexOptions.IgnoreCase);
							scriptSql = Regex.Replace(scriptSql, ":CARGA_FULL", "'" + fullLoad + "'", RegexOptions.IgnoreCase);
							scriptSql = Regex.Replace(scriptSql, ":DT_SYNCHRONIZE", "'" + dtSync + "'", RegexOptions.IgnoreCase);
							if (scriptSql.Substring(0, 6).Equals("SELECT"))
							{
								scriptSql = "SELECT FIRST " + appConfigModel.syncBodyLimit + scriptSql.Substring(6);
							}
							rootCmd.CommandText = scriptSql;
							if (isDebug)
							{
								log.RecordLog(debugText + " [scriptSql]: " + cmmhelper.messQuery(rootCmd.CommandText));
							}
							FbDataReader rootDr = rootCmd.ExecuteReader();
							while (rootDr.Read())
							{
								dynData = commonHelper.drToDynamic(rootDr);
								dynDataList.Add(dynData);
							}
							rootDr.Close();
							if (isDebug)
							{
								log.RecordLog($"{debugText} [dynDataList]: {dynDataList.Count}");
							}
							if (!((dynData != null && SendToApi(systemUnit.id, axonScript, dynDataList)) ? true : false))
							{
								continue;
							}
							DateTime now = DateTime.Now;
							foreach (dynamic item in dynDataList)
							{
								StringBuilder where = new StringBuilder();
								where.Append("WHERE");
								for (int iPk = 0; iPk < axonScript.pk.Count; iPk++)
								{
									string pkKey = axonScript.pk[iPk];
									string pkVal;
									try
									{
										pkVal = ((IDictionary<string, object>)item)[pkKey.ToLower()].ToString();
									}
									catch
									{
										pkVal = ((IDictionary<string, object>)item)[pkKey.ToUpper()].ToString();
									}
									where.Append(" " + pkKey + " = '" + pkVal + "'");
									if (iPk + 1 < axonScript.pk.Count)
									{
										where.Append(" AND");
									}
								}
								rootCmd.CommandText = string.Format("UPDATE {0} \r\n                                            SET DT_AXON = '{1}' \r\n                                            {2}", axonScript.tabela, now.ToString("yyyy-MM-dd HH:mm:ss"), where);
								if (isDebug)
								{
									log.RecordLog(debugText + " [updateScript]: " + cmmhelper.messQuery(rootCmd.CommandText));
								}
								rootCmd.ExecuteNonQuery();
							}
						}
						else
						{
							log.RecordLog("[AVISO] Não foi possível obter os dados da tabela: ." + axonScript.tabela + ". Propriedade pk está nula, verifique o retorno dos dados de integração.");
						}
					}
					rootConn.DisconnectFirebird(rootCmd.Connection);
					FbConnection.ClearAllPools();
				}
			}
			return axonConnModelList;
		}
		catch (Exception ex)
		{
			if (rootCmd != null)
			{
				rootConn.DisconnectFirebird(rootCmd.Connection);
				FbConnection.ClearAllPools();
			}
			throw new IntegrationDataException("[ERRO] Tabela: " + currentSyncTable + ". " + ex.Message);
		}
	}

	private bool SendToApi(int systemUnitId, AxonIntegrationScript axonScriptModel, List<dynamic> dataList)
	{
		string debugText = "[DEBUG] [SendToApiIntegration]";
		AxonSync axonSyncModel = new AxonSync
		{
			system_unit_id = systemUnitId,
			tabela = axonScriptModel.tabela,
			registros = dataList
		};
		AxonIntegrationPayloadAlt axonPayloadModel = new AxonApiSyncAndNotification(appConfigModel).Update(axonSyncModel);
		if (axonPayloadModel != null && axonPayloadModel.status.Equals("success"))
		{
			if (isDebug)
			{
				log.RecordLog($"{debugText} [axonSyncModel, dataList]: Table {axonSyncModel.tabela}, integrated ${dataList.Count} items.");
			}
			return true;
		}
		log.RecordLog("[ERRO] Não foi possível enviar os dados de integração. Tabela: ." + axonSyncModel.tabela);
		return false;
	}
}
