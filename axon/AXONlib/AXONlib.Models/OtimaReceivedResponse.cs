using System.Collections.Generic;

namespace AXONlib.Models;

public class OtimaReceivedResponse
{
	public string status { get; set; }

	public int count { get; set; }

	public List<OtimaSmsReceived> message { get; set; }
}
