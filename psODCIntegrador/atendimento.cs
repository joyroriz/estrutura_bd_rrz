using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace psODCIntegrador;

[Table("ATD333")]
public class atendimento
{
	[Key]
	[Column(Order = 1)]
	[DatabaseGenerated(DatabaseGeneratedOption.None)]
	public string PARCELA { get; set; }

	public string LANCTO { get; set; }

	public string DOCUMENTO { get; set; }

	public string CNPJ_CPF { get; set; }

	public string RESP_ATEND { get; set; }

	public DateTime? DATA_ATEND { get; set; }

	public string PRODUTO { get; set; }
}
