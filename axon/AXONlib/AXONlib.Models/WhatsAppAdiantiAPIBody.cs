using System.Collections.Generic;

namespace AXONlib.Models;

public class WhatsAppAdiantiAPIBody
{
	public int notificacao_id { get; set; }

	public string nrSeq { get; set; }

	public string name { get; set; }

	public string nome { get; set; }

	public string phone { get; set; }

	public string message { get; set; }

	public string instance_id { get; set; }

	public string queue_attendance_id { get; set; }

	public string fila_atendimento_id { get; set; }

	public string status { get; set; }

	public string buttonLabel { get; set; }

	public string title { get; set; }

	public object data { get; set; }

	public WhatsAppAdiantiAPIParam parametros { get; set; }

	public Dictionary<string, string> parametros_dinamicos { get; set; }

	public List<WhatsAppAdiantiAPIButtons> buttons { get; set; }

	public List<WhatsAppAdiantiAPIOptions> options { get; set; }
}
