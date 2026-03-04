using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace psODCIntegrador;

[Table("CONFIG")]
public class config
{
	[Key]
	[DatabaseGenerated(DatabaseGeneratedOption.None)]
	public int CONTROLE { get; set; }

	public string NUM_LOJA { get; set; }

	public string VER_CNPJ_CPF { get; set; }

	public int? ULT_LANCAMENTO { get; set; }

	public string ULT_PRODUTO { get; set; }

	public string ULT_BARRA { get; set; }

	public int? ULT_NF { get; set; }

	public int? ULT_BAIXA { get; set; }

	public string ESTILO_LANCAMENTO { get; set; }

	public string ESTILO_TROCA { get; set; }

	public int? ULT_CUPOM { get; set; }

	public int? ULT_ORCAMENTO { get; set; }

	public int? TABELA_OFERECER { get; set; }

	public decimal? VALOR_MAX_VENDA { get; set; }

	public decimal? VALOR_MIN_VENDA { get; set; }

	public string FORMA_OFERECER { get; set; }

	public decimal? PERC_MAX_DESCONTO { get; set; }

	public int? ULT_LANC_CAIXA { get; set; }

	public decimal? LIMITE_CREDIARIO { get; set; }

	public string ALTERAR_MOV { get; set; }

	public int? LIMPAR_ARQUIVOS { get; set; }

	public string COMISSAO_OFERECER { get; set; }

	public string TIPO_OFERECER { get; set; }

	public int? TAM_BARRA { get; set; }

	public int? ULT_TROCA { get; set; }

	public string COD_VENDA { get; set; }

	public string COD_TROCA_ENTRADA { get; set; }

	public string COD_TROCA_SAIDA { get; set; }

	public string CGC_CNPJ_OFERECER { get; set; }

	public string VER_SALDO { get; set; }

	public string VER_MOV_ESTOQUE { get; set; }

	public string VER_TROCA { get; set; }

	public string VER_CONTAS_REC { get; set; }

	public string ALT_VLR_MOV_ESTOQUE { get; set; }

	public string VER_CUSTO { get; set; }

	public decimal? ICMS_DENTRO { get; set; }

	public string AVISAR_NEGATIVO { get; set; }

	public int? ULT_MANUTENCAO { get; set; }

	public string VER_MANUTENCAO { get; set; }

	public string VER_ATENDIMENTO { get; set; }

	public string COD_COMPRA { get; set; }

	public string VER_MAN_INATIVO { get; set; }

	public int? TEMP_MAN_INATIVO { get; set; }

	public string VER_ATEND_MAN_ORC { get; set; }

	public int? ULT_ATENDIMENTO { get; set; }

	public int? ULT_LISTA { get; set; }

	public string VER_ESTOQUE_NEG { get; set; }

	public int? ULT_AGENDA { get; set; }

	public int? ULT_CNPJ_CPF { get; set; }

	public string EXC_PARC_CONTAS { get; set; }

	public string VER_AGENDA { get; set; }

	public string CONVENIO { get; set; }

	public decimal? VLR_TITULAR { get; set; }

	public decimal? VLR_DEPENDENTE { get; set; }

	public string BAIXAR_VARIAS_PARCELAS { get; set; }

	public string ODONTO { get; set; }

	public string LOJA { get; set; }

	public string RESP_OFERECER { get; set; }

	public decimal? PROPAGANDA { get; set; }

	public string MOSTRAR_GRADE { get; set; }

	public decimal? ROYALTIES { get; set; }

	public string COM_INSTANTANEO { get; set; }

	public string NUM_IP { get; set; }

	public int? CALC_CASA_DECIMAL { get; set; }

	public string AUTENTICA_MECANICA { get; set; }

	public string CST_OFERECER { get; set; }

	public string NCM_OFERECER { get; set; }

	public string CFOP_OFERECER { get; set; }

	public string COD_BAIXA_FICHA { get; set; }

	public string CONVENIO_2 { get; set; }

	public string SINCRONIZAR_SN { get; set; }

	public string CALC_AUTOM_ORTO { get; set; }

	public string TERM_CAIXA { get; set; }

	public string FECHAR_META_VENDA { get; set; }

	public string TERMINAL_CAIXA { get; set; }

	public string CARTAO_PRAMELHOR { get; set; }

	public string CAMINHO_PRAMELHOR { get; set; }

	public decimal? CONVENIO_VIVO { get; set; }

	public string OBRIGAR_PRIMEIRA_PARCELA { get; set; }

	public string CONTROLE_CARTAO { get; set; }

	public string HAB_AG_DOMINGO { get; set; }

	public string PROTESTAR_BOLETO { get; set; }

	public string DIAS_PROTESTAR_BOLETO { get; set; }

	public string ALERTA_PAGAMENTO { get; set; }

	public string BLOQUEAR_SISTEMA { get; set; }

	public string AUTENTICA_DUAS_VIAS { get; set; }

	public string HAB_CONTRATO_ODC { get; set; }

	public string VER_LISTA_ORCAMENTO { get; set; }

	public string NOVO_CAD_PRODUTO { get; set; }

	public decimal? LIMITE_RECARGA { get; set; }

	public string UNIDADE_1 { get; set; }

	public string UNIDADE_2 { get; set; }

	public string ORALSYSTEM { get; set; }

	public decimal? PORC_DESCONTO_BOLETO { get; set; }

	public string HABILITA_UNIDADES { get; set; }

	public int? ATUALIZAR_CADASTRO { get; set; }

	public string UNIDADE_3 { get; set; }

	public string UNIDADE_4 { get; set; }

	public string ORCAMENTO_ODONTOGRAMA { get; set; }

	public string INCLUIR_PARCELAS_CLINICA { get; set; }

	public string GRUPO_PROTESE { get; set; }

	public string VERSAO { get; set; }

	public string AGENDA_NOVO_MODELO { get; set; }

	public DateTime? DATA_NOVO_MODELO { get; set; }

	public string DES_ATUAL_AUTOMATICA { get; set; }

	public string EXCLUIR_CAIXA { get; set; }

	public string GRUPO_OROFACIAL { get; set; }
}
