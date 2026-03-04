using System;

namespace psODCIntegrador;

public class recebidobaixa
{
	public int EntryId { get; set; }

	public string CustomerDocument { get; set; }

	public string Document { get; set; }

	public DateTime ReceivedDate { get; set; }

	public string DatabaseType { get; set; }

	public decimal ParcelValue { get; set; }

	public decimal ReceivedValue { get; set; }

	public DateTime DueDate { get; set; }

	public bool Confirmed { get; set; }
}
