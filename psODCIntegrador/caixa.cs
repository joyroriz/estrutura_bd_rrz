using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace psODCIntegrador;

[Table("CXD555")]
public class caixa
{
	[Key]
	[DatabaseGenerated(DatabaseGeneratedOption.None)]
	public string LANCTO { get; set; }

	public string HISTORICO { get; set; }

	public DateTime? DATA { get; set; }

	public string TIPO { get; set; }

	public string CALCULO { get; set; }

	public decimal? VALOR { get; set; }

	public string PERIODO { get; set; }

	public DateTime? TRANSMISSAO { get; set; }

	public DateTime? DT_DEPOSITO { get; set; }

	public string DOCUMENTO { get; set; }

	public string LOTE { get; set; }

	public string VALOR_RECEBER { get; set; }

	public string BANCO { get; set; }

	public string AGENCIA { get; set; }

	public string CONTA { get; set; }

	public string RESPONSAVEL { get; set; }

	public string HORA { get; set; }

	public string TERMINAL { get; set; }

	public string OBS1 { get; set; }

	public string OBS2 { get; set; }

	public string OBS3 { get; set; }

	public string LOJA { get; set; }

	public string USUARIO { get; set; }

	public DateTime? MODIFICADO { get; set; }

	public decimal? VLR_BRUTO { get; set; }

	public string FECHAR_DIRETO { get; set; }

	public string CNPJ_CPF { get; set; }

	public string NUM_CONVENIO { get; set; }

	public string CONTROLE_ROYALTIES { get; set; }

	public decimal? ROY_ODO { get; set; }

	public decimal? PRO_ODO { get; set; }

	public decimal? ROY_MED { get; set; }

	public decimal? PRO_MED { get; set; }
}
