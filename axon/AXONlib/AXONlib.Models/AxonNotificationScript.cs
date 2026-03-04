using System.Collections.Generic;

namespace AXONlib.Models;

public class AxonNotificationScript
{
	public int id { get; set; }

	public string nome { get; set; }

	public string tipo { get; set; }

	public List<EndpointParameter> endpoit_parametros { get; set; }

	public string instance_id { get; set; }

	public string mensagem { get; set; }

	public string sql { get; set; }

	public string regra_envio { get; set; }

	public int regra_envio_dias { get; set; }

	public int regra_envio_intervalo { get; set; }

	public string regra_envio_inicio { get; set; }

	public string regra_envio_fim { get; set; }
}
