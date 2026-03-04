using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Web.Services.Protocols;
using System.Xml;
using System.Xml.Serialization;

namespace psODCIntegrador.webserviceODC;

[Serializable]
[GeneratedCode("System.Xml", "4.8.4084.0")]
[DebuggerStepThrough]
[DesignerCategory("code")]
[XmlType(Namespace = "http://pontualsistemas.net.br/")]
[XmlRoot(Namespace = "http://pontualsistemas.net.br/", IsNullable = false)]
public class ValidationSoapHeader : SoapHeader
{
	private string unidadeLogadaField;

	private string chaveAcessoField;

	private string secField;

	private XmlAttribute[] anyAttrField;

	public string UnidadeLogada
	{
		get
		{
			return unidadeLogadaField;
		}
		set
		{
			unidadeLogadaField = value;
		}
	}

	public string ChaveAcesso
	{
		get
		{
			return chaveAcessoField;
		}
		set
		{
			chaveAcessoField = value;
		}
	}

	public string Sec
	{
		get
		{
			return secField;
		}
		set
		{
			secField = value;
		}
	}

	[XmlAnyAttribute]
	public XmlAttribute[] AnyAttr
	{
		get
		{
			return anyAttrField;
		}
		set
		{
			anyAttrField = value;
		}
	}
}
