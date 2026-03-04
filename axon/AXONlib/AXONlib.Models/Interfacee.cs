using System;

namespace AXONlib.Models;

public class Interfacee
{
	private string _DT_ATUALIZACAO;

	public string Id { get; set; }

	public string CD_EMPRESA { get; set; }

	public string NR_SEQ_SISTEMA { get; set; }

	public string NR_TIPO_MENSAGEM { get; set; }

	public string NM_USUARIO { get; set; }

	public string IE_SITUACAO { get; set; }

	public string CD_TIPO_INTERFACE { get; set; }

	public string DS_COMANDO { get; set; }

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
