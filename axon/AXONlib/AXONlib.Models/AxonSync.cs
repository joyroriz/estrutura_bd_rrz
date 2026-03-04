using System.Collections.Generic;

namespace AXONlib.Models;

public class AxonSync
{
	public string tabela { get; set; }

	public int system_unit_id { get; set; }

	public List<object> registros { get; set; }
}
