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
public class contasreceberatualizacao
{
	private string cPF_CNPJField;

	private string nOMEField;

	private DateTime? nASCIMENTOField;

	private string eMAILField;

	private string tELEFONE1Field;

	private string tELEFONE2Field;

	private string tELEFONE3Field;

	private string dOCUMENTOField;

	private string tIPOBANCOField;

	private DateTime vENCIMENTOField;

	private decimal vALORField;

	private DateTime? pAGAMENTOField;

	private decimal? vALOR_PAGOField;

	private DateTime? mODIFICADOField;

	private int contasReceberIdField;

	private int clienteIdField;

	public string CPF_CNPJ
	{
		get
		{
			return cPF_CNPJField;
		}
		set
		{
			cPF_CNPJField = value;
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

	[XmlElement(IsNullable = true)]
	public DateTime? NASCIMENTO
	{
		get
		{
			return nASCIMENTOField;
		}
		set
		{
			nASCIMENTOField = value;
		}
	}

	public string EMAIL
	{
		get
		{
			return eMAILField;
		}
		set
		{
			eMAILField = value;
		}
	}

	public string TELEFONE1
	{
		get
		{
			return tELEFONE1Field;
		}
		set
		{
			tELEFONE1Field = value;
		}
	}

	public string TELEFONE2
	{
		get
		{
			return tELEFONE2Field;
		}
		set
		{
			tELEFONE2Field = value;
		}
	}

	public string TELEFONE3
	{
		get
		{
			return tELEFONE3Field;
		}
		set
		{
			tELEFONE3Field = value;
		}
	}

	public string DOCUMENTO
	{
		get
		{
			return dOCUMENTOField;
		}
		set
		{
			dOCUMENTOField = value;
		}
	}

	public string TIPOBANCO
	{
		get
		{
			return tIPOBANCOField;
		}
		set
		{
			tIPOBANCOField = value;
		}
	}

	public DateTime VENCIMENTO
	{
		get
		{
			return vENCIMENTOField;
		}
		set
		{
			vENCIMENTOField = value;
		}
	}

	public decimal VALOR
	{
		get
		{
			return vALORField;
		}
		set
		{
			vALORField = value;
		}
	}

	[XmlElement(IsNullable = true)]
	public DateTime? PAGAMENTO
	{
		get
		{
			return pAGAMENTOField;
		}
		set
		{
			pAGAMENTOField = value;
		}
	}

	[XmlElement(IsNullable = true)]
	public decimal? VALOR_PAGO
	{
		get
		{
			return vALOR_PAGOField;
		}
		set
		{
			vALOR_PAGOField = value;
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

	public int ContasReceberId
	{
		get
		{
			return contasReceberIdField;
		}
		set
		{
			contasReceberIdField = value;
		}
	}

	public int ClienteId
	{
		get
		{
			return clienteIdField;
		}
		set
		{
			clienteIdField = value;
		}
	}
}
