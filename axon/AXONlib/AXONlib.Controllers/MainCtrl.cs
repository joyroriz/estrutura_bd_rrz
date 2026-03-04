using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.ServiceProcess;
using AXONlib.Helpers;
using AXONlib.Models;
using AXONlib.Services;
using Newtonsoft.Json.Linq;

namespace AXONlib.Controllers;

public class MainCtrl
{
	private readonly string tryMsg = "O sistema tentará novamente dentro de alguns minutos.";

	private readonly Log log;

	private readonly AppConfigModel appConfigModel;

	private readonly DataSync dataSyncService;

	private readonly AxonApiIntegration axonApiIntegration;

	private bool isRunning;

	private string updateFile64;

	private List<AxonIntegration> axonIntegrationModelList;

	private List<AxonNotification> axonNotificationModelList;

	private Data dataService;

	public MainCtrl(AppConfigModel appConfigModel)
	{
		this.appConfigModel = appConfigModel;
		log = new Log();
		dataSyncService = new DataSync(appConfigModel);
		axonApiIntegration = new AxonApiIntegration(appConfigModel);
	}

	public void CheckSendTime()
	{
		int dateTimeInt = Convert.ToInt32(DateTime.Now.ToString("HH"));
		int exeTimeStart = 8;
		int exeTimeEnd = 22;
		try
		{
			string[] array = appConfigModel.serviceIntervalStartEnd.Split(';');
			exeTimeStart = Convert.ToInt32(array[0]);
			exeTimeEnd = Convert.ToInt32(array[1]);
		}
		catch (Exception ex)
		{
			Console.WriteLine("[AVISO] Não foi possível obter as configurações de intervalo, início e fim. Detalhes: " + ex.Message);
		}
		if (dateTimeInt >= exeTimeStart && dateTimeInt <= exeTimeEnd)
		{
			GetData(isAuto: true);
		}
	}

	public void GetData(bool isAuto)
	{
		if (!isAuto)
		{
			if (new WinService().ServiceStatus() == ServiceControllerStatus.Running)
			{
				log.RecordLog("[AVISO] É necessário parar o serviço (AXONService) para efetuar o envio manualmente.");
				return;
			}
			log.RecordLog("Processo iniciado pelo usuário");
		}
		else
		{
			log.RecordLog("Processo iniciado pelo serviço");
		}
		if (!isRunning)
		{
			isRunning = true;
			bool serviceMessageActive;
			bool serviceSyncActive;
			bool serviceInputActive;
			try
			{
				serviceMessageActive = Convert.ToBoolean(appConfigModel.serviceMessageActive);
				serviceSyncActive = Convert.ToBoolean(appConfigModel.serviceSyncActive);
				serviceInputActive = Convert.ToBoolean(appConfigModel.serviceInputActive);
			}
			catch (Exception)
			{
				log.RecordLog("[ERRO] Não foi possível obter os serviços ativos, operação cancelada");
				isRunning = false;
				return;
			}
			if (!serviceMessageActive && !serviceSyncActive && !serviceInputActive)
			{
				log.RecordLog("[AVISO] Nenhum serviço está ativo, operação cancelada.");
				isRunning = false;
				return;
			}
			if (string.IsNullOrEmpty(appConfigModel.systemDDD) || appConfigModel.systemDDD == "0")
			{
				log.RecordLog("[AVISO] Não foi definido um DDD padrão para a formatação dos telefones, operação cancelada.");
				isRunning = false;
				return;
			}
			string updateFilePath = AppDomain.CurrentDomain.BaseDirectory + "AXONupdate.txt";
			if (File.Exists(updateFilePath))
			{
				if (SetUpdateDate())
				{
					File.Delete(updateFilePath);
				}
			}
			else if (CheckUpdate() && new FileService().CreateUpdateFile(updateFile64))
			{
				log.RecordLog("O sistema encontrou uma atualização");
				Process.Start(AppDomain.CurrentDomain.BaseDirectory + "AXONupdate.exe");
				Environment.Exit(0);
				return;
			}
			SetIamAlive();
			GetInterations();
			GetNotifications();
			if (axonIntegrationModelList == null || axonNotificationModelList == null)
			{
				log.RecordLog("[ERRO] Não foi possível obter os dados de interações e notificações, operação cancelada");
				isRunning = false;
				return;
			}
			if (serviceMessageActive)
			{
				GetDataForMsg(isAuto);
			}
			if (serviceSyncActive)
			{
				GetDataForSync(isAuto);
			}
			if (serviceInputActive)
			{
				GetDataForInput(isAuto);
			}
			isRunning = false;
		}
		else if (!isAuto)
		{
			log.RecordLog("[AVISO] O sistema ainda está ocupado em um processo de envio, tente novamente mais tarde.");
		}
	}

	private void GetDataForMsg(bool isAuto)
	{
		string errorMsg = "Não foi possível criar a fila de mensagens.";
		log.RecordLog("Criando fila de mensagens, aguarde...");
		dataService = new Data(appConfigModel, axonNotificationModelList);
		if (dataService.CreateQueueNotifications())
		{
			log.RecordLog("Preparando o envio das mensagens, aguarde...");
			ProcessQueueMsg(isAuto);
		}
		else if (isAuto)
		{
			log.RecordLog(errorMsg);
			log.RecordLog(tryMsg);
		}
		else
		{
			log.RecordLog(errorMsg);
		}
	}

	private void ProcessQueueMsg(bool isAuto)
	{
		string errorMsg = "Falha ao tentar enviar os dados de Notificações para API.";
		if (dataService.SendNotificationDataToApi())
		{
			log.RecordLog("Dados de Notificações enviados com sucesso!");
		}
		else if (isAuto)
		{
			log.RecordLog(errorMsg);
			log.RecordLog(tryMsg);
		}
		else
		{
			log.RecordLog(errorMsg);
		}
	}

	private void GetDataForSync(bool isAuto)
	{
		string errorMsg = "Falha na sincronização dos dados.";
		try
		{
			log.RecordLog("Criando fila de dados para sincronização, aguarde...");
			dataSyncService.GetData(axonIntegrationModelList);
			log.RecordLog("Dados de sincronização enviados com sucesso!");
		}
		catch (Exception ex)
		{
			log.RecordLog(ex.Message);
			if (isAuto)
			{
				log.RecordLog(errorMsg);
				log.RecordLog(tryMsg);
			}
			else
			{
				log.RecordLog(errorMsg);
			}
		}
	}

	private void GetDataForInput(bool isAuto)
	{
		string errorMsg = "Falha na requisição para obter as queries de entrada.";
		try
		{
			log.RecordLog("Obtendo as queries de entrada, aguarde...");
			new DataInput(appConfigModel).GetQueries(axonIntegrationModelList);
			log.RecordLog("Queries processadas com sucesso!");
		}
		catch (Exception ex)
		{
			log.RecordLog(ex.Message);
			if (isAuto)
			{
				log.RecordLog(errorMsg);
				log.RecordLog(tryMsg);
			}
			else
			{
				log.RecordLog(errorMsg);
			}
		}
	}

	private bool SetUpdateDate()
	{
		bool success = false;
		AxonIntegrationPayloadUpdate axonPayloadModel = axonApiIntegration.SetUpdateDate(appConfigModel.systemCnpj);
		if (axonPayloadModel != null && axonPayloadModel.status == "success")
		{
			success = true;
		}
		return success;
	}

	private bool CheckUpdate()
	{
		bool hasUpdate = false;
		AxonIntegrationPayloadUpdate axonPayloadModel = axonApiIntegration.CheckUpdate(appConfigModel.systemCnpj);
		if (axonPayloadModel != null && axonPayloadModel.status == "success" && axonPayloadModel.data.GetType() != typeof(bool))
		{
			AxonIntegrationPayloadUpdateData data = ((JObject)axonPayloadModel.data).ToObject<AxonIntegrationPayloadUpdateData>();
			updateFile64 = data.arquivo;
			hasUpdate = true;
		}
		return hasUpdate;
	}

	private void SetIamAlive()
	{
		AxonIntegrationPayloadAlt axonPayloadModel = axonApiIntegration.SetIamAlive(appConfigModel.systemCnpj);
		if (axonPayloadModel != null && axonPayloadModel.status == "success" && !axonPayloadModel.data)
		{
			log.RecordLog("O sistema não conseguiu avisar que está saudável.");
		}
	}

	private void GetInterations()
	{
		AxonIntegrationPayload axonPayloadModel = axonApiIntegration.GetInteractions(appConfigModel.systemCnpj);
		if (axonPayloadModel != null && axonPayloadModel.status == "success")
		{
			axonIntegrationModelList = axonPayloadModel.data;
		}
	}

	private void GetNotifications()
	{
		AxonNotificationPayload axonPayloadModel = new AxonApiSyncAndNotification(appConfigModel).GetNotifications(appConfigModel.systemCnpj);
		if (axonPayloadModel != null && axonPayloadModel.status == "success")
		{
			axonNotificationModelList = axonPayloadModel.data;
		}
	}
}
