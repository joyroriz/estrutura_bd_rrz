using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace psODCIntegrador;

[Table("DATMOV")]
public class datamovimento
{
	[Key]
	[Column(Order = 1)]
	[DatabaseGenerated(DatabaseGeneratedOption.None)]
	public DateTime DATA { get; set; }

	[Key]
	[Column(Order = 2)]
	[DatabaseGenerated(DatabaseGeneratedOption.None)]
	public string LOJA { get; set; }

	public string ABRIU { get; set; }

	public string FECHOU { get; set; }
}
