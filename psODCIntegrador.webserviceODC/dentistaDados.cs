using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace psODCIntegrador.webserviceODC;

[Serializable]
[GeneratedCode("System.Xml", "4.8.4084.0")]
[DebuggerStepThrough]
[DesignerCategory("code")]
[XmlType(Namespace = "http://pontualsistemas.net.br/")]
public class dentistaDados
{
	private string codigoField;

	private string nomeField;

	private string departamentoField;

	private decimal? comissaoField;

	private decimal? cotaMensalField;

	private string lojaField;

	private string ativoField;

	private string agendaField;

	private string nomeCompletoField;

	private string emailField;

	private string telefoneField;

	private string cROField;

	public string Codigo
	{
		get
		{
			return codigoField;
		}
		set
		{
			codigoField = value;
		}
	}

	public string Nome
	{
		get
		{
			return nomeField;
		}
		set
		{
			nomeField = value;
		}
	}

	public string Departamento
	{
		get
		{
			return departamentoField;
		}
		set
		{
			departamentoField = value;
		}
	}

	[XmlElement(IsNullable = true)]
	public decimal? Comissao
	{
		get
		{
			return comissaoField;
		}
		set
		{
			comissaoField = value;
		}
	}

	[XmlElement(IsNullable = true)]
	public decimal? CotaMensal
	{
		get
		{
			return cotaMensalField;
		}
		set
		{
			cotaMensalField = value;
		}
	}

	public string Loja
	{
		get
		{
			return lojaField;
		}
		set
		{
			lojaField = value;
		}
	}

	public string Ativo
	{
		get
		{
			return ativoField;
		}
		set
		{
			ativoField = value;
		}
	}

	public string Agenda
	{
		get
		{
			return agendaField;
		}
		set
		{
			agendaField = value;
		}
	}

	public string NomeCompleto
	{
		get
		{
			return nomeCompletoField;
		}
		set
		{
			nomeCompletoField = value;
		}
	}

	public string Email
	{
		get
		{
			return emailField;
		}
		set
		{
			emailField = value;
		}
	}

	public string Telefone
	{
		get
		{
			return telefoneField;
		}
		set
		{
			telefoneField = value;
		}
	}

	public string CRO
	{
		get
		{
			return cROField;
		}
		set
		{
			cROField = value;
		}
	}
}
