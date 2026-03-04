using System.Collections.Generic;

namespace AXONlib.Models;

public class AxonPayloadList<T>
{
	public string status { get; set; }

	public List<T> data { get; set; }
}
