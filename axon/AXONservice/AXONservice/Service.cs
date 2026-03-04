using System;
using System.ComponentModel;
using System.ServiceProcess;
using System.Timers;
using AXONlib.Controllers;
using AXONlib.Helpers;
using AXONlib.Models;
using AXONlib.Services;

namespace AXONservice;

public class Service : ServiceBase
{
	private Log log;

	private MainCtrl mainCtrl;

	private IContainer components;

	public Service()
	{
		InitializeComponent();
		log = new Log();
		mainCtrl = new MainCtrl(GetAppConfig());
	}

	protected override void OnStart(string[] args)
	{
		log.RecordLog("Serviço iniciado (AXONservice).");
		SetTimerInterval();
	}

	protected override void OnStop()
	{
		log.RecordLog("Serviço finalizado (AXONservice).");
	}

	public void SetTimerInterval()
	{
		Timer timer = new Timer();
		int serviceIntervalTimeDefault = 1800;
		int serviceIntervalTime = serviceIntervalTimeDefault;
		try
		{
			serviceIntervalTime = Convert.ToInt32(Program.AppConfig.AppSettings.Settings["serviceIntervalTime"].Value);
		}
		catch (Exception ex)
		{
			log.RecordLog("Não foi possível recuperar o valor do arquivo de configuração, o valor padrão (" + serviceIntervalTimeDefault + ") será utilizado. Detalhes: " + ex.Message);
		}
		timer.Interval = 1000 * serviceIntervalTime;
		timer.Elapsed += EventHandlerGetSendData;
		timer.Enabled = true;
		timer.Start();
	}

	public void EventHandlerGetSendData(object sender, ElapsedEventArgs e)
	{
		mainCtrl.CheckSendTime();
	}

	protected AppConfigModel GetAppConfig()
	{
		AppConfigModel appConfigModel = new AppConfigModel();
		new AppConfigService(Program.AppConfig, appConfigModel).FillApiData();
		return appConfigModel;
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		base.ServiceName = "Service";
	}
}
