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
public class dentistaespecialidadeDados
{
	private int cODIGO_ESPECIALIDADEField;

	private int cODIGO_DENTISTAField;

	private DateTime? mODIFICADOField;

	private string uSUARIOField;

	public int CODIGO_ESPECIALIDADE
	{
		get
		{
			return cODIGO_ESPECIALIDADEField;
		}
		set
		{
			cODIGO_ESPECIALIDADEField = value;
		}
	}

	public int CODIGO_DENTISTA
	{
		get
		{
			return cODIGO_DENTISTAField;
		}
		set
		{
			cODIGO_DENTISTAField = value;
		}
	}

	[XmlElement(IsNullable = true)]
	public DateTime? MODIFICADO
	{
		get
		{
			return mODIFICADOField;
		}
		set
		{
			mODIFICADOField = value;
		}
	}

	public string USUARIO
	{
		get
		{
			return uSUARIOField;
		}
		set
		{
			uSUARIOField = value;
		}
	}
}
