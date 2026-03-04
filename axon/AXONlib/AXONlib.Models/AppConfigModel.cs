namespace AXONlib.Models;

public class AppConfigModel
{
	public string systemCnpj { get; set; }

	public string systemDDD { get; set; }

	public string systemDebug { get; set; }

	public string serviceMessageActive { get; set; }

	public string serviceSyncActive { get; set; }

	public string serviceInputActive { get; set; }

	public string serviceIntervalTime { get; set; }

	public string serviceIntervalStartEnd { get; set; }

	public string servicePackageSize { get; set; }

	public string serviceNotificationsPrevDays { get; set; }

	public string smsEndpoint { get; set; }

	public string smsAuth { get; set; }

	public string smsUser { get; set; }

	public string smsPass { get; set; }

	public string smsReceivePreviousDays { get; set; }

	public string intEndpoint { get; set; }

	public string intAuth { get; set; }

	public string notificEndpoint { get; set; }

	public string notificAuth { get; set; }

	public string syncBodyLimit { get; set; }

	public string defaultApiEndpoint { get; set; }

	public string defaultApiUser { get; set; }

	public string defaultApiPass { get; set; }
}
