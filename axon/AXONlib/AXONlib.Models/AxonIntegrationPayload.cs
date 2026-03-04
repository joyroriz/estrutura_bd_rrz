using System.Collections.Generic;

namespace AXONlib.Models;

public class AxonIntegrationPayload
{
	public string status { get; set; }

	public List<AxonIntegration> data { get; set; }
}
