using System.Collections.Generic;

namespace AXONlib.Models;

public class OtimaReceived
{
	public string statusCode { get; set; }

	public string statusDescription { get; set; }

	public string detailCode { get; set; }

	public string detailDescription { get; set; }

	public List<OtimaSmsReceived> receivedMessages { get; set; }
}
