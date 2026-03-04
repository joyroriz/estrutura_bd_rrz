using System;

namespace AXONlib.Models;

public class RuleSendingSms
{
	private string _DT_ATUALIZACAO;

	public string Id { get; set; }

	public string CD_EMPRESA { get; set; }

	public string CD_INTERFACE { get; set; }

	public string NR_TIPO_MENSAGEM { get; set; }

	public string DS_MENSAGEM { get; set; }

	public string NM_USUARIO { get; set; }

	public string IE_SITUACAO { get; set; }

	public string QT_DIAS { get; set; }

	public string CD_FILA { get; set; }

	public string INSTANCIA { get; set; }

	public string E_SMS { get; set; }

	public string E_WHATSAPP { get; set; }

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
