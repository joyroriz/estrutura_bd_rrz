using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace psODCIntegrador;

[Table("BXD111")]
public class recebidoclinica
{
	[Key]
	[Column(Order = 1)]
	[DatabaseGenerated(DatabaseGeneratedOption.None)]
	public string LANCTO { get; set; }

	[Key]
	[Column(Order = 2)]
	[DatabaseGenerated(DatabaseGeneratedOption.None)]
	public string CGC_CPF { get; set; }

	[Key]
	[Column(Order = 3)]
	[DatabaseGenerated(DatabaseGeneratedOption.None)]
	public string DOCUMENTO { get; set; }

	[Key]
	[Column(Order = 4)]
	[DatabaseGenerated(DatabaseGeneratedOption.None)]
	public DateTime VENCTO { get; set; }

	public string DUPLICATA { get; set; }

	public string PARCELA { get; set; }

	public decimal? VR_PARCELA { get; set; }

	public decimal? VALOR { get; set; }

	public DateTime? BAIXA { get; set; }

	public string CAMPOX { get; set; }

	public DateTime? TRANSMISSAO { get; set; }

	public string OBS { get; set; }

	public string TIPO_DOC { get; set; }

	public string RESPONSAVEL { get; set; }

	public string CONTA_CORRENTE { get; set; }

	public string CONTA_DOCUMENTO { get; set; }

	public string LOJA { get; set; }

	public string USUARIO { get; set; }

	public DateTime? MODIFICADO { get; set; }

	public string TERMINAL { get; set; }

	public decimal? VR_CALCULADO { get; set; }

	public string MOTIVO { get; set; }

	public string GRUPO { get; set; }

	public string NOME_GRUPO { get; set; }

	public string NUM_BANCO { get; set; }

	public string COD_CAIXA { get; set; }

	public DateTime? DATA_REMESSA { get; set; }
}
