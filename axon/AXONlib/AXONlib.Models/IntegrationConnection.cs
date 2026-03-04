using System;

namespace AXONlib.Models;

public class IntegrationConnection
{
	private string _DT_ATUALIZACAO;

	public string Id { get; set; }

	public string CD_EMPRESA { get; set; }

	public string NR_SEQ_SISTEMA { get; set; }

	public string IE_COMUNICACAO { get; set; }

	public string IE_BANCO_DADOS { get; set; }

	public string DS_FONTE_DADOS { get; set; }

	public string DS_DIRETORIO { get; set; }

	public string NR_USUARIO_INTEG { get; set; }

	public string DS_SENHA_INTEG { get; set; }

	public string NM_USUARIO { get; set; }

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
