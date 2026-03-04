using System.Collections.Generic;

namespace AXONlib.Models;

public class AxonNotification
{
	public int id { get; set; }

	public int integracao_id { get; set; }

	public string host { get; set; }

	public string endereco { get; set; }

	public string porta { get; set; }

	public string usuario { get; set; }

	public string senha { get; set; }

	public List<AxonNotificationScript> notificacoes { get; set; }
}
