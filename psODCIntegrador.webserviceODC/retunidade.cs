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
public class retunidade
{
	private string nomeField;

	private string cnpjField;

	private DateTime? dataField;

	public string nome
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

	public string cnpj
	{
		get
		{
			return cnpjField;
		}
		set
		{
			cnpjField = value;
		}
	}

	[XmlElement(IsNullable = true)]
	public DateTime? data
	{
		get
		{
			return dataField;
		}
		set
		{
			dataField = value;
		}
	}
}
