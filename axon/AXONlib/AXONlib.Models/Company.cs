using System;
using System.Collections.Generic;

namespace AXONlib.Models;

public class Company
{
	private string _DT_ATUALIZACAO;

	public string Id { get; set; }

	public string CD_SERIAL { get; set; }

	public string IE_SITUACAO { get; set; }

	public string CD_CNPJ { get; set; }

	public string NM_RAZAO_SOCIAL { get; set; }

	public string NM_FANTASIA { get; set; }

	public string CD_CEP { get; set; }

	public string DS_ENDERECO { get; set; }

	public string NR_ENDERECO { get; set; }

	public string DS_COMPLEMENTO { get; set; }

	public string DS_BAIRRO { get; set; }

	public string DS_MUNICIPIO { get; set; }

	public string SG_ESTADO { get; set; }

	public string NM_USUARIO { get; set; }

	public string NR_DDD_TELEFONE { get; set; }

	public string NR_TELEFONE { get; set; }

	public string DS_EMAIL { get; set; }

	public List<IntegrationConnection> CONEXAO_INTEGRACAO { get; set; }

	public List<FunctionParameter> FUNCAO_PARAMETRO { get; set; }

	public List<Interfacee> INTERFACE { get; set; }

	public List<RuleSendingSms> REGRA_ENVIO_SMS { get; set; }

	public string DT_ATUALIZACAO
	{
		get
		{
			return _DT_ATUALIZACAO;
		}
		set
		{
			_DT_ATUALIZACAO = Convert.ToDateTime(value).ToString("yyyy-MM-ddTHH:mm:ss");
		}
	}
}
