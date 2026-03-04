using System;

namespace AXONlib.Models;

public class DomainValue
{
	private string _DT_ATUALIZACAO;

	public string Id { get; set; }

	public string CD_DOMINIO { get; set; }

	public string VL_DOMINIO { get; set; }

	public string DS_VALOR_DOMINIO { get; set; }

	public string NM_USUARIO { get; set; }

	public string IE_SITUACAO { get; set; }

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
