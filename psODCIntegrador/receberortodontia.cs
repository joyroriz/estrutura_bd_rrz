using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace psODCIntegrador;

[Table("MAN111")]
public class receberortodontia
{
	[Key]
	[Column(Order = 1)]
	[DatabaseGenerated(DatabaseGeneratedOption.None)]
	public string LANCTO { get; set; }

	[Key]
	[Column(Order = 2)]
	[DatabaseGenerated(DatabaseGeneratedOption.None)]
	public string CNPJ_CPF { get; set; }

	public DateTime? VENCTO { get; set; }

	public int? NUM_MAN { get; set; }

	public DateTime? DATA_PAGTO { get; set; }

	public string TIPO_PAGTO { get; set; }

	public decimal? VALOR { get; set; }

	public string MES_ANO { get; set; }

	public string CAMPOX { get; set; }

	public string DIA_MES_ANO { get; set; }

	public string RESPONSAVEL { get; set; }

	public DateTime? DATA_ATEND { get; set; }

	public int? RESP_ATEND { get; set; }

	public string NOME_RESP_ATEND { get; set; }

	public string OBS { get; set; }

	public string RETORNO { get; set; }

	public DateTime? DATA_LANC { get; set; }

	public string HORA { get; set; }

	public decimal? VALOR_PARCELA { get; set; }

	public string NOSSO_NUMERO { get; set; }

	public string TIPO_MAN { get; set; }

	public DateTime? VENCTO_ORIG { get; set; }

	public decimal? VALOR_ORIG { get; set; }

	public string MOTIVO_ALTERAR { get; set; }

	public string AUTORIZA_ALTERAR { get; set; }

	public string MOTIVO_INCLUIR { get; set; }

	public string AUTORIZA_INCLUIR { get; set; }

	public decimal? VALOR_CALCULADO { get; set; }

	public string AUTORIZA_RECEBER { get; set; }

	public string MOTIVO_RECEBER { get; set; }

	public DateTime? EMISSAO { get; set; }

	public string BANCO { get; set; }

	public DateTime? DATA_ALTERACAO { get; set; }

	public string OPERACAO { get; set; }

	public string DOCUMENTO { get; set; }

	public string NOME_TIPO { get; set; }

	public string TIPO_COBRANCA { get; set; }

	public string TERMINAL { get; set; }

	public string REMESSA { get; set; }

	public string SENHA_ATEND { get; set; }

	public string USUARIO { get; set; }

	public string EM_ATENDIMENTO { get; set; }

	public string NOME_ATEND { get; set; }

	public string CALC_JUROS { get; set; }

	public string USU_VENDA { get; set; }

	public string COBRADORA { get; set; }

	public string COBRANCA { get; set; }

	public DateTime? DATA_MODIFICADO { get; set; }

	public DateTime? DATA_REMESSA { get; set; }

	public string SITUACAO_REMESSA { get; set; }

	public string CONTA { get; set; }

	public string NSU_TRANSACAO { get; set; }

	public string COBRANCA_ORTO { get; set; }

	public DateTime? DATA_REMESSA_CARTAO { get; set; }

	public string CONTROLE_CARTAO { get; set; }

	public int? UNIDADE { get; set; }

	public string HORA_ATEND { get; set; }

	public string HORA_FINAL { get; set; }

	public decimal? DESCONTO_BOLETO { get; set; }
}
