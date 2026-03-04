using System;

namespace AXONlib.Models;

public class FunctionParameter
{
	private string _DT_ATUALIZACAO;

	public string Id { get; set; }

	public string NR_SEQUENCIA { get; set; }

	public string CD_EMPRESA { get; set; }

	public string CD_FUNCAO { get; set; }

	public string DS_PARAMETRO { get; set; }

	public string NM_USUARIO { get; set; }

	public string VL_PARAMETRO_PADRAO { get; set; }

	public string VL_PARAMETRO_CLIENTE { get; set; }

	public string DS_OBSERVACAO { get; set; }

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
