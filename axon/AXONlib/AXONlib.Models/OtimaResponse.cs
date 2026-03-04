using System.Collections.Generic;

namespace AXONlib.Models;

public class OtimaResponse
{
	public long count { get; set; }

	public long count_success { get; set; }

	public long campaignId { get; set; }

	public long shippingLotId { get; set; }

	public string shippingLotName { get; set; }

	public List<OtimaSms> sendSmsMultiResponse { get; set; }

	public string status { get; set; }
}
