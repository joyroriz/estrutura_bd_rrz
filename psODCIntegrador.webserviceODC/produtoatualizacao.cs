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
public class produtoatualizacao
{
	private string cODIGOField;

	private string nOMEField;

	private string gRUPOField;

	private decimal? vRVENDAField;

	private decimal? vRCUSTOField;

	private decimal? vRMEDIOField;

	private string lOJAField;

	private string mODELOField;

	private int? oRCAMENTOField;

	private string tIPO_SIMBOLOField;

	private string sIMBOLOField;

	private string cONVENIOField;

	private string aTIVOField;

	private string pARTICULARField;

	private string uNIPLANField;

	private string pARTMEDField;

	private decimal? vALOR_ANTERIORField;

	private string pROD_MEDICINAField;

	private string tIPO_ATENDField;

	private int? sESSOESField;

	private int? vALIDADE_DIASField;

	private string vALIDADE_SUGESTAOField;

	private bool aTUALIZARField;

	private bool aTUALIZADOField;

	public string CODIGO
	{
		get
		{
			return cODIGOField;
		}
		set
		{
			cODIGOField = value;
		}
	}

	public string NOME
	{
		get
		{
			return nOMEField;
		}
		set
		{
			nOMEField = value;
		}
	}

	public string GRUPO
	{
		get
		{
			return gRUPOField;
		}
		set
		{
			gRUPOField = value;
		}
	}

	[XmlElement(IsNullable = true)]
	public decimal? VRVENDA
	{
		get
		{
			return vRVENDAField;
		}
		set
		{
			vRVENDAField = value;
		}
	}

	[XmlElement(IsNullable = true)]
	public decimal? VRCUSTO
	{
		get
		{
			return vRCUSTOField;
		}
		set
		{
			vRCUSTOField = value;
		}
	}

	[XmlElement(IsNullable = true)]
	public decimal? VRMEDIO
	{
		get
		{
			return vRMEDIOField;
		}
		set
		{
			vRMEDIOField = value;
		}
	}

	public string LOJA
	{
		get
		{
			return lOJAField;
		}
		set
		{
			lOJAField = value;
		}
	}

	public string MODELO
	{
		get
		{
			return mODELOField;
		}
		set
		{
			mODELOField = value;
		}
	}

	[XmlElement(IsNullable = true)]
	public int? ORCAMENTO
	{
		get
		{
			return oRCAMENTOField;
		}
		set
		{
			oRCAMENTOField = value;
		}
	}

	public string TIPO_SIMBOLO
	{
		get
		{
			return tIPO_SIMBOLOField;
		}
		set
		{
			tIPO_SIMBOLOField = value;
		}
	}

	public string SIMBOLO
	{
		get
		{
			return sIMBOLOField;
		}
		set
		{
			sIMBOLOField = value;
		}
	}

	public string CONVENIO
	{
		get
		{
			return cONVENIOField;
		}
		set
		{
			cONVENIOField = value;
		}
	}

	public string ATIVO
	{
		get
		{
			return aTIVOField;
		}
		set
		{
			aTIVOField = value;
		}
	}

	public string PARTICULAR
	{
		get
		{
			return pARTICULARField;
		}
		set
		{
			pARTICULARField = value;
		}
	}

	public string UNIPLAN
	{
		get
		{
			return uNIPLANField;
		}
		set
		{
			uNIPLANField = value;
		}
	}

	public string PARTMED
	{
		get
		{
			return pARTMEDField;
		}
		set
		{
			pARTMEDField = value;
		}
	}

	[XmlElement(IsNullable = true)]
	public decimal? VALOR_ANTERIOR
	{
		get
		{
			return vALOR_ANTERIORField;
		}
		set
		{
			vALOR_ANTERIORField = value;
		}
	}

	public string PROD_MEDICINA
	{
		get
		{
			return pROD_MEDICINAField;
		}
		set
		{
			pROD_MEDICINAField = value;
		}
	}

	public string TIPO_ATEND
	{
		get
		{
			return tIPO_ATENDField;
		}
		set
		{
			tIPO_ATENDField = value;
		}
	}

	[XmlElement(IsNullable = true)]
	public int? SESSOES
	{
		get
		{
			return sESSOESField;
		}
		set
		{
			sESSOESField = value;
		}
	}

	[XmlElement(IsNullable = true)]
	public int? VALIDADE_DIAS
	{
		get
		{
			return vALIDADE_DIASField;
		}
		set
		{
			vALIDADE_DIASField = value;
		}
	}

	public string VALIDADE_SUGESTAO
	{
		get
		{
			return vALIDADE_SUGESTAOField;
		}
		set
		{
			vALIDADE_SUGESTAOField = value;
		}
	}

	public bool ATUALIZAR
	{
		get
		{
			return aTUALIZARField;
		}
		set
		{
			aTUALIZARField = value;
		}
	}

	public bool ATUALIZADO
	{
		get
		{
			return aTUALIZADOField;
		}
		set
		{
			aTUALIZADOField = value;
		}
	}
}
