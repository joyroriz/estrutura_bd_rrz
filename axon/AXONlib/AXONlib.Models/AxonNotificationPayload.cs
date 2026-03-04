using System.Collections.Generic;

namespace AXONlib.Models;

public class AxonNotificationPayload
{
	public string status { get; set; }

	public List<AxonNotification> data { get; set; }
}
