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
public class RetAtualizacao
{
	private bool novaVersaoUnisoftField;

	private string respostaUnisoftField;

	private byte[] arquivoUnisoftField;

	private bool novaVersaoIntegradorField;

	private string respostaIntegradorField;

	private byte[] arquivoIntegradorField;

	private bool novaVersaoUpdateField;

	private string respostaUpdateField;

	private byte[] arquivoUpdateField;

	private bool novaVersaoServicoField;

	private string respostaServicoField;

	private byte[] arquivoServicoField;

	public bool novaVersaoUnisoft
	{
		get
		{
			return novaVersaoUnisoftField;
		}
		set
		{
			novaVersaoUnisoftField = value;
		}
	}

	public string respostaUnisoft
	{
		get
		{
			return respostaUnisoftField;
		}
		set
		{
			respostaUnisoftField = value;
		}
	}

	[XmlElement(DataType = "base64Binary")]
	public byte[] arquivoUnisoft
	{
		get
		{
			return arquivoUnisoftField;
		}
		set
		{
			arquivoUnisoftField = value;
		}
	}

	public bool novaVersaoIntegrador
	{
		get
		{
			return novaVersaoIntegradorField;
		}
		set
		{
			novaVersaoIntegradorField = value;
		}
	}

	public string respostaIntegrador
	{
		get
		{
			return respostaIntegradorField;
		}
		set
		{
			respostaIntegradorField = value;
		}
	}

	[XmlElement(DataType = "base64Binary")]
	public byte[] arquivoIntegrador
	{
		get
		{
			return arquivoIntegradorField;
		}
		set
		{
			arquivoIntegradorField = value;
		}
	}

	public bool novaVersaoUpdate
	{
		get
		{
			return novaVersaoUpdateField;
		}
		set
		{
			novaVersaoUpdateField = value;
		}
	}

	public string respostaUpdate
	{
		get
		{
			return respostaUpdateField;
		}
		set
		{
			respostaUpdateField = value;
		}
	}

	[XmlElement(DataType = "base64Binary")]
	public byte[] arquivoUpdate
	{
		get
		{
			return arquivoUpdateField;
		}
		set
		{
			arquivoUpdateField = value;
		}
	}

	public bool novaVersaoServico
	{
		get
		{
			return novaVersaoServicoField;
		}
		set
		{
			novaVersaoServicoField = value;
		}
	}

	public string respostaServico
	{
		get
		{
			return respostaServicoField;
		}
		set
		{
			respostaServicoField = value;
		}
	}

	[XmlElement(DataType = "base64Binary")]
	public byte[] arquivoServico
	{
		get
		{
			return arquivoServicoField;
		}
		set
		{
			arquivoServicoField = value;
		}
	}
}
