using System;

namespace AXONlib.Models;

public class AttributeInterface
{
	public int id { get; set; }

	public bool fullLoad { get; set; }

	public bool active { get; set; }

	public string sql { get; set; }

	public string obs { get; set; }

	public string tableName { get; set; }

	public DateTime syncDateTime { get; set; }
}
