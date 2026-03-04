namespace AXONlib.Models;

public class InputQuery
{
	public string id { get; set; }

	public int system_unit_id { get; set; }

	public int dados_sincronizacao_odc_id { get; set; }

	public string sql_atualizacao { get; set; }

	public string criado_em { get; set; }

	public string executado_em { get; set; }

	public WhatsAppAdiantiAPIParam parametros { get; set; }
}
