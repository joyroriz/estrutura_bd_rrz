using System;

namespace AXONlib.Models;

public class ApplicationVersion
{
	public int CD_EMPRESA { get; set; }

	public string NM_FANTASIA { get; set; }

	public string CD_VERSAO { get; set; }

	public DateTime DT_VERSAO { get; set; }

	public DateTime DT_ATUALIZACAO { get; set; }
}
