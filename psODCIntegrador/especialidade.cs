using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace psODCIntegrador;

[Table("ESPECIALIDADE")]
public class especialidade
{
	[Key]
	[Column(Order = 1)]
	[DatabaseGenerated(DatabaseGeneratedOption.None)]
	public int CODIGO { get; set; }

	public string NOME { get; set; }

	public DateTime? MODIFICADO { get; set; }

	public string ATIVO { get; set; }

	public string USUARIO { get; set; }
}
