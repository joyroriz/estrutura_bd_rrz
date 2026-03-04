namespace AXONlib.Models;

public class WhatsAppAPIBody
{
	public string nrSeq { get; set; }

	public string id { get; set; }

	public string phone { get; set; }

	public string messageId { get; set; }

	public string message { get; set; }

	public string instance_id { get; set; }

	public int delayMessage { get; set; }

	public string zaapId { get; set; }

	public WhatsAppAPIButtonList buttonList { get; set; }
}
