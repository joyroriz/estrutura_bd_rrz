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
public class contasrecebidaatualizacao
{
	private string cPF_CNPJField;

	private string dOCUMENTOField;

	private string tIPOBANCOField;

	private DateTime vENCIMENTOField;

	private DateTime pAGAMENTOField;

	private decimal vALORField;

	private decimal vALOR_PARCELAField;

	private DateTime? mODIFICADOField;

	private int contasRecebidaIdField;

	private bool connfirmadoField;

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

	public DateTime PAGAMENTO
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

	public decimal VALOR_PARCELA
	{
		get
		{
			return vALOR_PARCELAField;
		}
		set
		{
			vALOR_PARCELAField = value;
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

	public int ContasRecebidaId
	{
		get
		{
			return contasRecebidaIdField;
		}
		set
		{
			contasRecebidaIdField = value;
		}
	}

	public bool Connfirmado
	{
		get
		{
			return connfirmadoField;
		}
		set
		{
			connfirmadoField = value;
		}
	}
}
