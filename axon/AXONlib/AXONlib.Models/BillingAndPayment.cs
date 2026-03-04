namespace AXONlib.Models;

public class BillingAndPayment
{
	public string ID { get; set; }

	public string TYPE { get; set; }

	public string NR_CNPJ_CPF { get; set; }

	public string NM_PESSOA { get; set; }

	public string DT_NASCIMENTO { get; set; }

	public string DS_ENDERECO { get; set; }

	public string NR_ENDERECO { get; set; }

	public string DS_BAIRRO { get; set; }

	public string NM_CIDADE { get; set; }

	public string CD_CEP { get; set; }

	public string NR_FONE1 { get; set; }

	public string NR_FONE2 { get; set; }

	public string NR_CELULAR { get; set; }

	public string DT_CADASTRO { get; set; }

	public string CD_PESSOA_TITULAR { get; set; }

	public string NM_PESSOA_TITULAR { get; set; }

	public string CD_SERVICO { get; set; }

	public string DS_SERVICO { get; set; }

	public string NR_DOC_TITULO { get; set; }

	public string DS_TIPO_DOC { get; set; }

	public string DT_EMISSAO { get; set; }

	public string DT_VENCIMENTO { get; set; }

	public string NR_DUPLICATA { get; set; }

	public string NR_PARCELA { get; set; }

	public string VL_TITULO { get; set; }

	public string NR_LANCTO_TITULO { get; set; }

	public string DT_RECEBIMENTO { get; set; }

	public string VL_PARCELA { get; set; }

	public string VL_RECEBIDO { get; set; }

	public string DS_SITUACAO { get; set; }
}
