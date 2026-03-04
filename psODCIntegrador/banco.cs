using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace psODCIntegrador;

[Table("BANCOB")]
public class banco
{
	[Key]
	[Column(Order = 1)]
	[DatabaseGenerated(DatabaseGeneratedOption.None)]
	public string NUM_BANCO { get; set; }

	[Key]
	[Column(Order = 2)]
	[DatabaseGenerated(DatabaseGeneratedOption.None)]
	public string NUM_AGENCIA { get; set; }

	[Key]
	[Column(Order = 3)]
	[DatabaseGenerated(DatabaseGeneratedOption.None)]
	public string NUM_CONTA { get; set; }

	public string DIG_AGENCIA { get; set; }

	public string NOME_AGENCIA { get; set; }

	public string DIG_CONTA { get; set; }

	public string NUM_CEDENTE { get; set; }

	public string DIG_CEDENTE { get; set; }

	public string CARTEIRA { get; set; }

	public string CONVENIO { get; set; }

	public string NOME_CLIENTE { get; set; }

	public string CNPJ_CPF { get; set; }

	public string NOME_CEDENTE { get; set; }

	public string NN_INICIAL { get; set; }

	public string NN_FINAL { get; set; }

	public string NN_PROXIMO { get; set; }

	public string TIPO_BOLETO { get; set; }

	public string TIPO_COBRANCA { get; set; }

	public decimal JUROS_MES { get; set; }

	public string INSTRUCAO_1 { get; set; }

	public string INSTRUCAO_2 { get; set; }

	public string INSTRUCAO_3 { get; set; }

	public string INSTRUCAO_4 { get; set; }

	public string TERMINAL { get; set; }

	public string DESCRICAO { get; set; }

	public string PADRAO { get; set; }

	public string NOME_BANCO { get; set; }

	public string CLINICA { get; set; }

	public string CONTRATO { get; set; }

	public string ORTODONTIA { get; set; }

	public string MODALIDADE { get; set; }

	public string IMPRESSAO { get; set; }

	public string NUM_REMESSA { get; set; }

	public string PROTESTO_SN { get; set; }

	public string DIAS_PROTESTO { get; set; }

	public string ENDERECO_CEDENTE { get; set; }

	public string COD_BAIXA_DEVOLUCAO { get; set; }

	public string DIAS_BAIXA_DEVOLUCAO { get; set; }

	public string REMESSA_TESTE { get; set; }

	public string ID { get; set; }

	public string CNAB { get; set; }

	public string NAO_GERAR_BOLETO { get; set; }
}
