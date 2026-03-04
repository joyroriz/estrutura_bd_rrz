using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace psODCIntegrador;

[Table("CADEMP")]
public class empresa
{
	[Key]
	[DatabaseGenerated(DatabaseGeneratedOption.None)]
	public int CONTROLE { get; set; }

	public string NOME { get; set; }

	public string FANTASIA { get; set; }

	public string ENDERECO { get; set; }

	public string BAIRRO { get; set; }

	public string CIDADE { get; set; }

	public string ESTADO { get; set; }

	public string CNPJ { get; set; }

	public string INSCR { get; set; }

	public string CEP { get; set; }

	public string CAIXAPOSTAL { get; set; }

	public string FONE { get; set; }

	public string FAX { get; set; }

	public string TIPO_BD { get; set; }
}
