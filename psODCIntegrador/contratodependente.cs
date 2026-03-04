using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace psODCIntegrador;

[Table("TABDEP")]
public class contratodependente
{
	[Key]
	[DatabaseGenerated(DatabaseGeneratedOption.None)]
	public int CONTROLE { get; set; }

	public string CODIGO { get; set; }

	public string NOME { get; set; }

	public int? NUM_DEP { get; set; }

	public double? VALOR { get; set; }
}
