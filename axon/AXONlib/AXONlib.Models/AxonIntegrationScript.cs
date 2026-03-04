using System.Collections.Generic;

namespace AXONlib.Models;

public class AxonIntegrationScript
{
	public int id { get; set; }

	public string nome { get; set; }

	public string tabela { get; set; }

	public string sql { get; set; }

	public string ativo { get; set; }

	public int integracao_script_id { get; set; }

	public string data_sincronizacao { get; set; }

	public List<string> pk { get; set; }
}
