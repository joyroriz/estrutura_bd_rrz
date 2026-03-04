using System.Configuration;
using AXONlib.Models;

namespace AXONlib.Services;

public class AppConfigService
{
	private readonly Configuration config;

	private readonly AppConfigModel appConfigModel;

	public AppConfigService(Configuration config, AppConfigModel appConfigModel)
	{
		this.config = config;
		this.appConfigModel = appConfigModel;
	}

	public void FillApiData()
	{
		KeyValueConfigurationCollection settings = config.AppSettings.Settings;
		appConfigModel.systemCnpj = settings["systemCnpj"].Value;
		appConfigModel.systemDDD = settings["systemDDD"].Value;
		appConfigModel.serviceMessageActive = settings["serviceMessageActive"].Value;
		appConfigModel.serviceSyncActive = settings["serviceSyncActive"].Value;
		appConfigModel.serviceIntervalTime = settings["serviceIntervalTime"].Value;
		appConfigModel.serviceIntervalStartEnd = settings["serviceIntervalStartEnd"].Value;
		appConfigModel.servicePackageSize = settings["servicePackageSize"].Value;
		appConfigModel.serviceNotificationsPrevDays = settings["serviceNotificationsPrevDays"].Value;
		appConfigModel.syncBodyLimit = settings["syncBodyLimit"].Value;
		appConfigModel.smsReceivePreviousDays = settings["smsReceivePreviousDays"].Value;
		appConfigModel.intAuth = Constant.intAuth;
		appConfigModel.notificAuth = Constant.notificAuth;
		KeyValueConfigurationElement keySystemDebug = settings["systemDebug"];
		appConfigModel.systemDebug = ((keySystemDebug != null) ? keySystemDebug.Value : "false");
		KeyValueConfigurationElement keyIntEndpoint = settings["intEndpoint"];
		appConfigModel.intEndpoint = ((keyIntEndpoint != null) ? keyIntEndpoint.Value : Constant.intEndpoint);
		KeyValueConfigurationElement keyNotificEndpoint = settings["notificEndpoint"];
		appConfigModel.notificEndpoint = ((keyNotificEndpoint != null) ? keyNotificEndpoint.Value : Constant.notificEndpoint);
		string strServiceInputActive = "serviceInputActive";
		KeyValueConfigurationElement keyServiceInputActive = settings[strServiceInputActive];
		if (keyServiceInputActive != null)
		{
			appConfigModel.serviceInputActive = keyServiceInputActive.Value;
			return;
		}
		string value = "true";
		appConfigModel.serviceInputActive = value;
		config.AppSettings.Settings.Add(strServiceInputActive, value);
		config.Save(ConfigurationSaveMode.Modified);
		ConfigurationManager.RefreshSection("appSettings");
	}
}
