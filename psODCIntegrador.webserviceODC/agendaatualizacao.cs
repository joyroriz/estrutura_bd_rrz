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
public class agendaatualizacao
{
	private int? iD_AGENDAField;

	private string cNPJ_CPFField;

	private string nOMEField;

	private DateTime dATAField;

	private string hORAField;

	private string dEPARTAMENTOField;

	private int filialIdField;

	private int? clienteIdField;

	private string nomeClienteField;

	private string telefone1Field;

	private string telefone2Field;

	private string telefone3Field;

	private string telefone4Field;

	private string telefone5Field;

	[XmlElement(IsNullable = true)]
	public int? ID_AGENDA
	{
		get
		{
			return iD_AGENDAField;
		}
		set
		{
			iD_AGENDAField = value;
		}
	}

	public string CNPJ_CPF
	{
		get
		{
			return cNPJ_CPFField;
		}
		set
		{
			cNPJ_CPFField = value;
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

	public DateTime DATA
	{
		get
		{
			return dATAField;
		}
		set
		{
			dATAField = value;
		}
	}

	public string HORA
	{
		get
		{
			return hORAField;
		}
		set
		{
			hORAField = value;
		}
	}

	public string DEPARTAMENTO
	{
		get
		{
			return dEPARTAMENTOField;
		}
		set
		{
			dEPARTAMENTOField = value;
		}
	}

	public int FilialId
	{
		get
		{
			return filialIdField;
		}
		set
		{
			filialIdField = value;
		}
	}

	[XmlElement(IsNullable = true)]
	public int? ClienteId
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

	public string NomeCliente
	{
		get
		{
			return nomeClienteField;
		}
		set
		{
			nomeClienteField = value;
		}
	}

	public string Telefone1
	{
		get
		{
			return telefone1Field;
		}
		set
		{
			telefone1Field = value;
		}
	}

	public string Telefone2
	{
		get
		{
			return telefone2Field;
		}
		set
		{
			telefone2Field = value;
		}
	}

	public string Telefone3
	{
		get
		{
			return telefone3Field;
		}
		set
		{
			telefone3Field = value;
		}
	}

	public string Telefone4
	{
		get
		{
			return telefone4Field;
		}
		set
		{
			telefone4Field = value;
		}
	}

	public string Telefone5
	{
		get
		{
			return telefone5Field;
		}
		set
		{
			telefone5Field = value;
		}
	}
}
