using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace psODCIntegrador;

[Table("EMD101")]
public class cliente
{
	[Key]
	[DatabaseGenerated(DatabaseGeneratedOption.None)]
	public string CGC_CPF { get; set; }

	public string NOME { get; set; }

	public string INSC_RG { get; set; }

	public string CLIENTE { get; set; }

	public string FORNECEDOR { get; set; }

	public DateTime? DT_CADASTRO { get; set; }

	public DateTime? DT_ULTMOV { get; set; }

	public DateTime? DT_NASCIMENTO { get; set; }

	public decimal? VR_LIMITE { get; set; }

	public string OBS1 { get; set; }

	public string ENDERECO { get; set; }

	public string BAIRRO { get; set; }

	public string CEP { get; set; }

	public string CIDADE { get; set; }

	public string ESTADO { get; set; }

	public string FONE1 { get; set; }

	public string FONE2 { get; set; }

	public string CELULAR { get; set; }

	public string EMAIL { get; set; }

	public DateTime? TRANSMISSAO { get; set; }

	public string FUNCAO { get; set; }

	public DateTime? MODIFICADO { get; set; }

	public string LOJA { get; set; }

	public string PAI { get; set; }

	public string MAE { get; set; }

	public string NUM_BLOQUEIO { get; set; }

	public DateTime? DATA_BLOQUEIO { get; set; }

	public string USU_BLOQUEIO { get; set; }

	public string NUM_ENDERECO { get; set; }

	public string HIST_BLOQUEIO { get; set; }

	public string COD_VENDEDOR { get; set; }
}
