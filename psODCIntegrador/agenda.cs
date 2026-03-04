using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace psODCIntegrador;

[Table("AGENDA")]
public class agenda
{
	[Key]
	[Column(Order = 1)]
	[DatabaseGenerated(DatabaseGeneratedOption.None)]
	public string LANCTO { get; set; }

	[Key]
	[Column(Order = 2)]
	[DatabaseGenerated(DatabaseGeneratedOption.None)]
	public int LINHA { get; set; }

	[Key]
	[Column(Order = 3)]
	[DatabaseGenerated(DatabaseGeneratedOption.None)]
	public int? COLUNA { get; set; }

	public int? ID_AGENDA { get; set; }

	public string CNPJ_CPF { get; set; }

	public string NOME { get; set; }

	public DateTime? DATA { get; set; }

	public string HORA { get; set; }

	public string CODIGO_RESP { get; set; }

	public string RESPONSAVEL { get; set; }

	public string FALTOU { get; set; }

	public string OBS { get; set; }

	public string TERMINAL { get; set; }

	public string USUARIO { get; set; }

	public string FICHA { get; set; }

	public string AVISO { get; set; }

	public string DEPARTAMENTO { get; set; }

	public DateTime? DATA_EXC { get; set; }

	public DateTime? MODIFICADO { get; set; }

	public string USUARIO_EXC { get; set; }

	public string ENCAIXE { get; set; }

	public string FONE_1 { get; set; }

	public string FONE_2 { get; set; }
}
