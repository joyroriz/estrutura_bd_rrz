using System.Configuration;
using System.Windows.Forms;
using AXONlib.Models;

namespace AXONui.Services;

public class SaveConfigSync
{
	public void SaveConfig(Settings settingsModel)
	{
		Configuration config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
		if (settingsModel.serviceMessageSmsActive != null && settingsModel.serviceBillingActive != null)
		{
			config.AppSettings.Settings.Remove("serviceMessageSmsActive");
			config.AppSettings.Settings.Remove("serviceBillingActive");
			config.AppSettings.Settings.Add("serviceMessageSmsActive", settingsModel.serviceMessageSmsActive);
			config.AppSettings.Settings.Add("serviceBillingActive", settingsModel.serviceBillingActive);
		}
		config.Save(ConfigurationSaveMode.Modified);
		ConfigurationManager.RefreshSection("appSettings");
		Configuration config2 = ConfigurationManager.OpenExeConfiguration(Application.ExecutablePath);
		if (settingsModel.serviceMessageSmsActive != null && settingsModel.serviceBillingActive != null)
		{
			config2.AppSettings.Settings.Remove("serviceMessageSmsActive");
			config2.AppSettings.Settings.Remove("serviceBillingActive");
			config2.AppSettings.Settings.Add("serviceMessageSmsActive", settingsModel.serviceMessageSmsActive);
			config2.AppSettings.Settings.Add("serviceBillingActive", settingsModel.serviceBillingActive);
		}
		config2.Save(ConfigurationSaveMode.Modified);
		ConfigurationManager.RefreshSection("appSettings");
	}

	public void SaveConnectionModeConfig(string workWithVps)
	{
		Configuration configuration = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
		configuration.AppSettings.Settings.Remove("workWithVps");
		configuration.AppSettings.Settings.Add("workWithVps", workWithVps);
		configuration.Save(ConfigurationSaveMode.Modified);
		ConfigurationManager.RefreshSection("appSettings");
		Configuration configuration2 = ConfigurationManager.OpenExeConfiguration(Application.ExecutablePath);
		configuration2.AppSettings.Settings.Remove("workWithVps");
		configuration2.AppSettings.Settings.Add("workWithVps", workWithVps);
		configuration2.Save(ConfigurationSaveMode.Modified);
		ConfigurationManager.RefreshSection("appSettings");
	}
}
