using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace psODCIntegrador;

[Table("ESPDEN")]
public class dentistaespecialidade
{
	[Key]
	[Column(Order = 1)]
	[DatabaseGenerated(DatabaseGeneratedOption.None)]
	public int ID { get; set; }

	public int CODIGO_ESPECIALIDADE { get; set; }

	public int CODIGO_DENTISTA { get; set; }

	public DateTime? MODIFICADO { get; set; }

	public string USUARIO { get; set; }
}
