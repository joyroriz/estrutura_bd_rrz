using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading;
using System.Web.Services;
using System.Web.Services.Description;
using System.Web.Services.Protocols;
using System.Xml.Serialization;
using psODCIntegrador.Properties;

namespace psODCIntegrador.webserviceODC;

[GeneratedCode("System.Web.Services", "4.8.4084.0")]
[DebuggerStepThrough]
[DesignerCategory("code")]
[WebServiceBinding(Name = "atualizacaoSoap", Namespace = "http://pontualsistemas.net.br/")]
public class atualizacao : SoapHttpClientProtocol
{
	private ValidationSoapHeader validationSoapHeaderValueField;

	private SendOrPostCallback DataHoraServidorOperationCompleted;

	private SendOrPostCallback ContasReceberAtualizarOperationCompleted;

	private SendOrPostCallback ContasReceberOperationCompleted;

	private SendOrPostCallback ContasRecebidasOperationCompleted;

	private SendOrPostCallback ContasRecebidasConfirmacaoOperationCompleted;

	private SendOrPostCallback AgendamentosOperationCompleted;

	private SendOrPostCallback DentistasOperationCompleted;

	private SendOrPostCallback DentistasV2OperationCompleted;

	private SendOrPostCallback DentistasEspecialidadesOperationCompleted;

	private SendOrPostCallback ProdutosAtualizacaoOperationCompleted;

	private SendOrPostCallback VerificaVersaoODCOldOperationCompleted;

	private SendOrPostCallback VerificaVersaoODCOperationCompleted;

	private SendOrPostCallback VersaoBDOperationCompleted;

	private SendOrPostCallback ComandoBDOperationCompleted;

	private SendOrPostCallback ConfirmaVersaoODCOperationCompleted;

	private SendOrPostCallback EnviarArquivosOperationCompleted;

	private SendOrPostCallback FinalizaEnvioArquivoOperationCompleted;

	private SendOrPostCallback EnviarNovaVersaoUnisofOperationCompleted;

	private SendOrPostCallback AtualizacaoOperationCompleted;

	private bool useDefaultCredentialsSetExplicitly;

	public ValidationSoapHeader ValidationSoapHeaderValue
	{
		get
		{
			return validationSoapHeaderValueField;
		}
		set
		{
			validationSoapHeaderValueField = value;
		}
	}

	public new string Url
	{
		get
		{
			return base.Url;
		}
		set
		{
			if (IsLocalFileSystemWebService(base.Url) && !useDefaultCredentialsSetExplicitly && !IsLocalFileSystemWebService(value))
			{
				base.UseDefaultCredentials = false;
			}
			base.Url = value;
		}
	}

	public new bool UseDefaultCredentials
	{
		get
		{
			return base.UseDefaultCredentials;
		}
		set
		{
			base.UseDefaultCredentials = value;
			useDefaultCredentialsSetExplicitly = true;
		}
	}

	public event DataHoraServidorCompletedEventHandler DataHoraServidorCompleted;

	public event ContasReceberAtualizarCompletedEventHandler ContasReceberAtualizarCompleted;

	public event ContasReceberCompletedEventHandler ContasReceberCompleted;

	public event ContasRecebidasCompletedEventHandler ContasRecebidasCompleted;

	public event ContasRecebidasConfirmacaoCompletedEventHandler ContasRecebidasConfirmacaoCompleted;

	public event AgendamentosCompletedEventHandler AgendamentosCompleted;

	public event DentistasCompletedEventHandler DentistasCompleted;

	public event DentistasV2CompletedEventHandler DentistasV2Completed;

	public event DentistasEspecialidadesCompletedEventHandler DentistasEspecialidadesCompleted;

	public event ProdutosAtualizacaoCompletedEventHandler ProdutosAtualizacaoCompleted;

	public event VerificaVersaoODCOldCompletedEventHandler VerificaVersaoODCOldCompleted;

	public event VerificaVersaoODCCompletedEventHandler VerificaVersaoODCCompleted;

	public event VersaoBDCompletedEventHandler VersaoBDCompleted;

	public event ComandoBDCompletedEventHandler ComandoBDCompleted;

	public event ConfirmaVersaoODCCompletedEventHandler ConfirmaVersaoODCCompleted;

	public event EnviarArquivosCompletedEventHandler EnviarArquivosCompleted;

	public event FinalizaEnvioArquivoCompletedEventHandler FinalizaEnvioArquivoCompleted;

	public event EnviarNovaVersaoUnisofCompletedEventHandler EnviarNovaVersaoUnisofCompleted;

	public event AtualizacaoCompletedEventHandler AtualizacaoCompleted;

	public atualizacao()
	{
		Url = Settings.Default.psODCIntegrador_webserviceODC_atualizacao;
		if (IsLocalFileSystemWebService(Url))
		{
			UseDefaultCredentials = true;
			useDefaultCredentialsSetExplicitly = false;
		}
		else
		{
			useDefaultCredentialsSetExplicitly = true;
		}
	}

	[SoapHeader("ValidationSoapHeaderValue")]
	[SoapDocumentMethod("http://pontualsistemas.net.br/DataHoraServidor", RequestNamespace = "http://pontualsistemas.net.br/", ResponseNamespace = "http://pontualsistemas.net.br/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string DataHoraServidor()
	{
		object[] array = Invoke("DataHoraServidor", new object[0]);
		return (string)array[0];
	}

	public void DataHoraServidorAsync()
	{
		DataHoraServidorAsync(null);
	}

	public void DataHoraServidorAsync(object userState)
	{
		if (DataHoraServidorOperationCompleted == null)
		{
			DataHoraServidorOperationCompleted = OnDataHoraServidorOperationCompleted;
		}
		InvokeAsync("DataHoraServidor", new object[0], DataHoraServidorOperationCompleted, userState);
	}

	private void OnDataHoraServidorOperationCompleted(object arg)
	{
		if (this.DataHoraServidorCompleted != null)
		{
			InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
			this.DataHoraServidorCompleted(this, new DataHoraServidorCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
		}
	}

	[SoapHeader("ValidationSoapHeaderValue")]
	[SoapDocumentMethod("http://pontualsistemas.net.br/ContasReceberAtualizar", RequestNamespace = "http://pontualsistemas.net.br/", ResponseNamespace = "http://pontualsistemas.net.br/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string ContasReceberAtualizar(string CNPJUnidade, string CNPJIntegrador)
	{
		object[] array = Invoke("ContasReceberAtualizar", new object[2] { CNPJUnidade, CNPJIntegrador });
		return (string)array[0];
	}

	public void ContasReceberAtualizarAsync(string CNPJUnidade, string CNPJIntegrador)
	{
		ContasReceberAtualizarAsync(CNPJUnidade, CNPJIntegrador, null);
	}

	public void ContasReceberAtualizarAsync(string CNPJUnidade, string CNPJIntegrador, object userState)
	{
		if (ContasReceberAtualizarOperationCompleted == null)
		{
			ContasReceberAtualizarOperationCompleted = OnContasReceberAtualizarOperationCompleted;
		}
		InvokeAsync("ContasReceberAtualizar", new object[2] { CNPJUnidade, CNPJIntegrador }, ContasReceberAtualizarOperationCompleted, userState);
	}

	private void OnContasReceberAtualizarOperationCompleted(object arg)
	{
		if (this.ContasReceberAtualizarCompleted != null)
		{
			InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
			this.ContasReceberAtualizarCompleted(this, new ContasReceberAtualizarCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
		}
	}

	[SoapHeader("ValidationSoapHeaderValue")]
	[SoapDocumentMethod("http://pontualsistemas.net.br/ContasReceber", RequestNamespace = "http://pontualsistemas.net.br/", ResponseNamespace = "http://pontualsistemas.net.br/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public contasrecebidaatualizacao[] ContasReceber(contasreceberatualizacao[] financeiro, string CNPJUnidade, string CNPJIntegrador, string tipoBanco, bool Confirmando)
	{
		object[] array = Invoke("ContasReceber", new object[5] { financeiro, CNPJUnidade, CNPJIntegrador, tipoBanco, Confirmando });
		return (contasrecebidaatualizacao[])array[0];
	}

	public void ContasReceberAsync(contasreceberatualizacao[] financeiro, string CNPJUnidade, string CNPJIntegrador, string tipoBanco, bool Confirmando)
	{
		ContasReceberAsync(financeiro, CNPJUnidade, CNPJIntegrador, tipoBanco, Confirmando, null);
	}

	public void ContasReceberAsync(contasreceberatualizacao[] financeiro, string CNPJUnidade, string CNPJIntegrador, string tipoBanco, bool Confirmando, object userState)
	{
		if (ContasReceberOperationCompleted == null)
		{
			ContasReceberOperationCompleted = OnContasReceberOperationCompleted;
		}
		InvokeAsync("ContasReceber", new object[5] { financeiro, CNPJUnidade, CNPJIntegrador, tipoBanco, Confirmando }, ContasReceberOperationCompleted, userState);
	}

	private void OnContasReceberOperationCompleted(object arg)
	{
		if (this.ContasReceberCompleted != null)
		{
			InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
			this.ContasReceberCompleted(this, new ContasReceberCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
		}
	}

	[SoapHeader("ValidationSoapHeaderValue")]
	[SoapDocumentMethod("http://pontualsistemas.net.br/ContasRecebidas", RequestNamespace = "http://pontualsistemas.net.br/", ResponseNamespace = "http://pontualsistemas.net.br/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public contasrecebidaatualizacao[] ContasRecebidas(contasrecebidaatualizacao[] financeiro, string CNPJUnidade, string CNPJIntegrador, string tipoBanco, bool Confirmando)
	{
		object[] array = Invoke("ContasRecebidas", new object[5] { financeiro, CNPJUnidade, CNPJIntegrador, tipoBanco, Confirmando });
		return (contasrecebidaatualizacao[])array[0];
	}

	public void ContasRecebidasAsync(contasrecebidaatualizacao[] financeiro, string CNPJUnidade, string CNPJIntegrador, string tipoBanco, bool Confirmando)
	{
		ContasRecebidasAsync(financeiro, CNPJUnidade, CNPJIntegrador, tipoBanco, Confirmando, null);
	}

	public void ContasRecebidasAsync(contasrecebidaatualizacao[] financeiro, string CNPJUnidade, string CNPJIntegrador, string tipoBanco, bool Confirmando, object userState)
	{
		if (ContasRecebidasOperationCompleted == null)
		{
			ContasRecebidasOperationCompleted = OnContasRecebidasOperationCompleted;
		}
		InvokeAsync("ContasRecebidas", new object[5] { financeiro, CNPJUnidade, CNPJIntegrador, tipoBanco, Confirmando }, ContasRecebidasOperationCompleted, userState);
	}

	private void OnContasRecebidasOperationCompleted(object arg)
	{
		if (this.ContasRecebidasCompleted != null)
		{
			InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
			this.ContasRecebidasCompleted(this, new ContasRecebidasCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
		}
	}

	[SoapHeader("ValidationSoapHeaderValue")]
	[SoapDocumentMethod("http://pontualsistemas.net.br/ContasRecebidasConfirmacao", RequestNamespace = "http://pontualsistemas.net.br/", ResponseNamespace = "http://pontualsistemas.net.br/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string ContasRecebidasConfirmacao(contasrecebidaatualizacao[] financeiro, string CNPJUnidade, string CNPJIntegrador)
	{
		object[] array = Invoke("ContasRecebidasConfirmacao", new object[3] { financeiro, CNPJUnidade, CNPJIntegrador });
		return (string)array[0];
	}

	public void ContasRecebidasConfirmacaoAsync(contasrecebidaatualizacao[] financeiro, string CNPJUnidade, string CNPJIntegrador)
	{
		ContasRecebidasConfirmacaoAsync(financeiro, CNPJUnidade, CNPJIntegrador, null);
	}

	public void ContasRecebidasConfirmacaoAsync(contasrecebidaatualizacao[] financeiro, string CNPJUnidade, string CNPJIntegrador, object userState)
	{
		if (ContasRecebidasConfirmacaoOperationCompleted == null)
		{
			ContasRecebidasConfirmacaoOperationCompleted = OnContasRecebidasConfirmacaoOperationCompleted;
		}
		InvokeAsync("ContasRecebidasConfirmacao", new object[3] { financeiro, CNPJUnidade, CNPJIntegrador }, ContasRecebidasConfirmacaoOperationCompleted, userState);
	}

	private void OnContasRecebidasConfirmacaoOperationCompleted(object arg)
	{
		if (this.ContasRecebidasConfirmacaoCompleted != null)
		{
			InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
			this.ContasRecebidasConfirmacaoCompleted(this, new ContasRecebidasConfirmacaoCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
		}
	}

	[SoapHeader("ValidationSoapHeaderValue")]
	[SoapDocumentMethod("http://pontualsistemas.net.br/Agendamentos", RequestNamespace = "http://pontualsistemas.net.br/", ResponseNamespace = "http://pontualsistemas.net.br/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public agendaatualizacao[] Agendamentos(agendaatualizacao[] agenda, string CNPJUnidade, string CNPJIntegrador)
	{
		object[] array = Invoke("Agendamentos", new object[3] { agenda, CNPJUnidade, CNPJIntegrador });
		return (agendaatualizacao[])array[0];
	}

	public void AgendamentosAsync(agendaatualizacao[] agenda, string CNPJUnidade, string CNPJIntegrador)
	{
		AgendamentosAsync(agenda, CNPJUnidade, CNPJIntegrador, null);
	}

	public void AgendamentosAsync(agendaatualizacao[] agenda, string CNPJUnidade, string CNPJIntegrador, object userState)
	{
		if (AgendamentosOperationCompleted == null)
		{
			AgendamentosOperationCompleted = OnAgendamentosOperationCompleted;
		}
		InvokeAsync("Agendamentos", new object[3] { agenda, CNPJUnidade, CNPJIntegrador }, AgendamentosOperationCompleted, userState);
	}

	private void OnAgendamentosOperationCompleted(object arg)
	{
		if (this.AgendamentosCompleted != null)
		{
			InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
			this.AgendamentosCompleted(this, new AgendamentosCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
		}
	}

	[SoapHeader("ValidationSoapHeaderValue")]
	[SoapDocumentMethod("http://pontualsistemas.net.br/Dentistas", RequestNamespace = "http://pontualsistemas.net.br/", ResponseNamespace = "http://pontualsistemas.net.br/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string Dentistas([XmlArray("dentistas")] dentistaDados[] dentistas1, string CNPJUnidade, string CNPJIntegrador)
	{
		object[] array = Invoke("Dentistas", new object[3] { dentistas1, CNPJUnidade, CNPJIntegrador });
		return (string)array[0];
	}

	public void DentistasAsync(dentistaDados[] dentistas1, string CNPJUnidade, string CNPJIntegrador)
	{
		DentistasAsync(dentistas1, CNPJUnidade, CNPJIntegrador, null);
	}

	public void DentistasAsync(dentistaDados[] dentistas1, string CNPJUnidade, string CNPJIntegrador, object userState)
	{
		if (DentistasOperationCompleted == null)
		{
			DentistasOperationCompleted = OnDentistasOperationCompleted;
		}
		InvokeAsync("Dentistas", new object[3] { dentistas1, CNPJUnidade, CNPJIntegrador }, DentistasOperationCompleted, userState);
	}

	private void OnDentistasOperationCompleted(object arg)
	{
		if (this.DentistasCompleted != null)
		{
			InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
			this.DentistasCompleted(this, new DentistasCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
		}
	}

	[SoapHeader("ValidationSoapHeaderValue")]
	[SoapDocumentMethod("http://pontualsistemas.net.br/DentistasV2", RequestNamespace = "http://pontualsistemas.net.br/", ResponseNamespace = "http://pontualsistemas.net.br/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string DentistasV2(dentistaDados[] dentistas, string CNPJUnidade, string CNPJIntegrador, [XmlElement(IsNullable = true)] DateTime? DataUltimoAgendamento)
	{
		object[] array = Invoke("DentistasV2", new object[4] { dentistas, CNPJUnidade, CNPJIntegrador, DataUltimoAgendamento });
		return (string)array[0];
	}

	public void DentistasV2Async(dentistaDados[] dentistas, string CNPJUnidade, string CNPJIntegrador, DateTime? DataUltimoAgendamento)
	{
		DentistasV2Async(dentistas, CNPJUnidade, CNPJIntegrador, DataUltimoAgendamento, null);
	}

	public void DentistasV2Async(dentistaDados[] dentistas, string CNPJUnidade, string CNPJIntegrador, DateTime? DataUltimoAgendamento, object userState)
	{
		if (DentistasV2OperationCompleted == null)
		{
			DentistasV2OperationCompleted = OnDentistasV2OperationCompleted;
		}
		InvokeAsync("DentistasV2", new object[4] { dentistas, CNPJUnidade, CNPJIntegrador, DataUltimoAgendamento }, DentistasV2OperationCompleted, userState);
	}

	private void OnDentistasV2OperationCompleted(object arg)
	{
		if (this.DentistasV2Completed != null)
		{
			InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
			this.DentistasV2Completed(this, new DentistasV2CompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
		}
	}

	[SoapHeader("ValidationSoapHeaderValue")]
	[SoapDocumentMethod("http://pontualsistemas.net.br/DentistasEspecialidades", RequestNamespace = "http://pontualsistemas.net.br/", ResponseNamespace = "http://pontualsistemas.net.br/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string DentistasEspecialidades([XmlArray("dentistasespecialidades")] dentistaespecialidadeDados[] dentistasespecialidades1, string CNPJUnidade, string CNPJIntegrador)
	{
		object[] array = Invoke("DentistasEspecialidades", new object[3] { dentistasespecialidades1, CNPJUnidade, CNPJIntegrador });
		return (string)array[0];
	}

	public void DentistasEspecialidadesAsync(dentistaespecialidadeDados[] dentistasespecialidades1, string CNPJUnidade, string CNPJIntegrador)
	{
		DentistasEspecialidadesAsync(dentistasespecialidades1, CNPJUnidade, CNPJIntegrador, null);
	}

	public void DentistasEspecialidadesAsync(dentistaespecialidadeDados[] dentistasespecialidades1, string CNPJUnidade, string CNPJIntegrador, object userState)
	{
		if (DentistasEspecialidadesOperationCompleted == null)
		{
			DentistasEspecialidadesOperationCompleted = OnDentistasEspecialidadesOperationCompleted;
		}
		InvokeAsync("DentistasEspecialidades", new object[3] { dentistasespecialidades1, CNPJUnidade, CNPJIntegrador }, DentistasEspecialidadesOperationCompleted, userState);
	}

	private void OnDentistasEspecialidadesOperationCompleted(object arg)
	{
		if (this.DentistasEspecialidadesCompleted != null)
		{
			InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
			this.DentistasEspecialidadesCompleted(this, new DentistasEspecialidadesCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
		}
	}

	[SoapHeader("ValidationSoapHeaderValue")]
	[SoapDocumentMethod("http://pontualsistemas.net.br/ProdutosAtualizacao", RequestNamespace = "http://pontualsistemas.net.br/", ResponseNamespace = "http://pontualsistemas.net.br/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public produtoatualizacao[] ProdutosAtualizacao(produtoatualizacao[] produtos, string CNPJUnidade, string CNPJIntegrador, bool Confirmando)
	{
		object[] array = Invoke("ProdutosAtualizacao", new object[4] { produtos, CNPJUnidade, CNPJIntegrador, Confirmando });
		return (produtoatualizacao[])array[0];
	}

	public void ProdutosAtualizacaoAsync(produtoatualizacao[] produtos, string CNPJUnidade, string CNPJIntegrador, bool Confirmando)
	{
		ProdutosAtualizacaoAsync(produtos, CNPJUnidade, CNPJIntegrador, Confirmando, null);
	}

	public void ProdutosAtualizacaoAsync(produtoatualizacao[] produtos, string CNPJUnidade, string CNPJIntegrador, bool Confirmando, object userState)
	{
		if (ProdutosAtualizacaoOperationCompleted == null)
		{
			ProdutosAtualizacaoOperationCompleted = OnProdutosAtualizacaoOperationCompleted;
		}
		InvokeAsync("ProdutosAtualizacao", new object[4] { produtos, CNPJUnidade, CNPJIntegrador, Confirmando }, ProdutosAtualizacaoOperationCompleted, userState);
	}

	private void OnProdutosAtualizacaoOperationCompleted(object arg)
	{
		if (this.ProdutosAtualizacaoCompleted != null)
		{
			InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
			this.ProdutosAtualizacaoCompleted(this, new ProdutosAtualizacaoCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
		}
	}

	[SoapHeader("ValidationSoapHeaderValue")]
	[SoapDocumentMethod("http://pontualsistemas.net.br/VerificaVersaoODCOld", RequestNamespace = "http://pontualsistemas.net.br/", ResponseNamespace = "http://pontualsistemas.net.br/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public RetAtualizacao VerificaVersaoODCOld(string Dados)
	{
		object[] array = Invoke("VerificaVersaoODCOld", new object[1] { Dados });
		return (RetAtualizacao)array[0];
	}

	public void VerificaVersaoODCOldAsync(string Dados)
	{
		VerificaVersaoODCOldAsync(Dados, null);
	}

	public void VerificaVersaoODCOldAsync(string Dados, object userState)
	{
		if (VerificaVersaoODCOldOperationCompleted == null)
		{
			VerificaVersaoODCOldOperationCompleted = OnVerificaVersaoODCOldOperationCompleted;
		}
		InvokeAsync("VerificaVersaoODCOld", new object[1] { Dados }, VerificaVersaoODCOldOperationCompleted, userState);
	}

	private void OnVerificaVersaoODCOldOperationCompleted(object arg)
	{
		if (this.VerificaVersaoODCOldCompleted != null)
		{
			InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
			this.VerificaVersaoODCOldCompleted(this, new VerificaVersaoODCOldCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
		}
	}

	[SoapHeader("ValidationSoapHeaderValue")]
	[SoapDocumentMethod("http://pontualsistemas.net.br/VerificaVersaoODC", RequestNamespace = "http://pontualsistemas.net.br/", ResponseNamespace = "http://pontualsistemas.net.br/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public RetAtualizacao VerificaVersaoODC(string Dados)
	{
		object[] array = Invoke("VerificaVersaoODC", new object[1] { Dados });
		return (RetAtualizacao)array[0];
	}

	public void VerificaVersaoODCAsync(string Dados)
	{
		VerificaVersaoODCAsync(Dados, null);
	}

	public void VerificaVersaoODCAsync(string Dados, object userState)
	{
		if (VerificaVersaoODCOperationCompleted == null)
		{
			VerificaVersaoODCOperationCompleted = OnVerificaVersaoODCOperationCompleted;
		}
		InvokeAsync("VerificaVersaoODC", new object[1] { Dados }, VerificaVersaoODCOperationCompleted, userState);
	}

	private void OnVerificaVersaoODCOperationCompleted(object arg)
	{
		if (this.VerificaVersaoODCCompleted != null)
		{
			InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
			this.VerificaVersaoODCCompleted(this, new VerificaVersaoODCCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
		}
	}

	[SoapHeader("ValidationSoapHeaderValue")]
	[SoapDocumentMethod("http://pontualsistemas.net.br/VersaoBD", RequestNamespace = "http://pontualsistemas.net.br/", ResponseNamespace = "http://pontualsistemas.net.br/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string VersaoBD(string Versao, string CNPJUnidade, string idFilial)
	{
		object[] array = Invoke("VersaoBD", new object[3] { Versao, CNPJUnidade, idFilial });
		return (string)array[0];
	}

	public void VersaoBDAsync(string Versao, string CNPJUnidade, string idFilial)
	{
		VersaoBDAsync(Versao, CNPJUnidade, idFilial, null);
	}

	public void VersaoBDAsync(string Versao, string CNPJUnidade, string idFilial, object userState)
	{
		if (VersaoBDOperationCompleted == null)
		{
			VersaoBDOperationCompleted = OnVersaoBDOperationCompleted;
		}
		InvokeAsync("VersaoBD", new object[3] { Versao, CNPJUnidade, idFilial }, VersaoBDOperationCompleted, userState);
	}

	private void OnVersaoBDOperationCompleted(object arg)
	{
		if (this.VersaoBDCompleted != null)
		{
			InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
			this.VersaoBDCompleted(this, new VersaoBDCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
		}
	}

	[SoapHeader("ValidationSoapHeaderValue")]
	[SoapDocumentMethod("http://pontualsistemas.net.br/ComandoBD", RequestNamespace = "http://pontualsistemas.net.br/", ResponseNamespace = "http://pontualsistemas.net.br/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string[] ComandoBD(string CNPJUnidade, string idFilial)
	{
		object[] array = Invoke("ComandoBD", new object[2] { CNPJUnidade, idFilial });
		return (string[])array[0];
	}

	public void ComandoBDAsync(string CNPJUnidade, string idFilial)
	{
		ComandoBDAsync(CNPJUnidade, idFilial, null);
	}

	public void ComandoBDAsync(string CNPJUnidade, string idFilial, object userState)
	{
		if (ComandoBDOperationCompleted == null)
		{
			ComandoBDOperationCompleted = OnComandoBDOperationCompleted;
		}
		InvokeAsync("ComandoBD", new object[2] { CNPJUnidade, idFilial }, ComandoBDOperationCompleted, userState);
	}

	private void OnComandoBDOperationCompleted(object arg)
	{
		if (this.ComandoBDCompleted != null)
		{
			InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
			this.ComandoBDCompleted(this, new ComandoBDCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
		}
	}

	[SoapHeader("ValidationSoapHeaderValue")]
	[SoapDocumentMethod("http://pontualsistemas.net.br/ConfirmaVersaoODC", RequestNamespace = "http://pontualsistemas.net.br/", ResponseNamespace = "http://pontualsistemas.net.br/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public bool ConfirmaVersaoODC(string idFilial, string versao_atual_unisoft, string versao_atual_integrador, string versao_atual_update, string versao_atual_servico)
	{
		object[] array = Invoke("ConfirmaVersaoODC", new object[5] { idFilial, versao_atual_unisoft, versao_atual_integrador, versao_atual_update, versao_atual_servico });
		return (bool)array[0];
	}

	public void ConfirmaVersaoODCAsync(string idFilial, string versao_atual_unisoft, string versao_atual_integrador, string versao_atual_update, string versao_atual_servico)
	{
		ConfirmaVersaoODCAsync(idFilial, versao_atual_unisoft, versao_atual_integrador, versao_atual_update, versao_atual_servico, null);
	}

	public void ConfirmaVersaoODCAsync(string idFilial, string versao_atual_unisoft, string versao_atual_integrador, string versao_atual_update, string versao_atual_servico, object userState)
	{
		if (ConfirmaVersaoODCOperationCompleted == null)
		{
			ConfirmaVersaoODCOperationCompleted = OnConfirmaVersaoODCOperationCompleted;
		}
		InvokeAsync("ConfirmaVersaoODC", new object[5] { idFilial, versao_atual_unisoft, versao_atual_integrador, versao_atual_update, versao_atual_servico }, ConfirmaVersaoODCOperationCompleted, userState);
	}

	private void OnConfirmaVersaoODCOperationCompleted(object arg)
	{
		if (this.ConfirmaVersaoODCCompleted != null)
		{
			InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
			this.ConfirmaVersaoODCCompleted(this, new ConfirmaVersaoODCCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
		}
	}

	[SoapHeader("ValidationSoapHeaderValue")]
	[SoapDocumentMethod("http://pontualsistemas.net.br/EnviarArquivos", RequestNamespace = "http://pontualsistemas.net.br/", ResponseNamespace = "http://pontualsistemas.net.br/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string EnviarArquivos(string prefix, string nome_arquivo, [XmlElement(DataType = "base64Binary")] byte[] conteudoBinarioDoArquivo, string idFilial, int Quantidade)
	{
		object[] array = Invoke("EnviarArquivos", new object[5] { prefix, nome_arquivo, conteudoBinarioDoArquivo, idFilial, Quantidade });
		return (string)array[0];
	}

	public void EnviarArquivosAsync(string prefix, string nome_arquivo, byte[] conteudoBinarioDoArquivo, string idFilial, int Quantidade)
	{
		EnviarArquivosAsync(prefix, nome_arquivo, conteudoBinarioDoArquivo, idFilial, Quantidade, null);
	}

	public void EnviarArquivosAsync(string prefix, string nome_arquivo, byte[] conteudoBinarioDoArquivo, string idFilial, int Quantidade, object userState)
	{
		if (EnviarArquivosOperationCompleted == null)
		{
			EnviarArquivosOperationCompleted = OnEnviarArquivosOperationCompleted;
		}
		InvokeAsync("EnviarArquivos", new object[5] { prefix, nome_arquivo, conteudoBinarioDoArquivo, idFilial, Quantidade }, EnviarArquivosOperationCompleted, userState);
	}

	private void OnEnviarArquivosOperationCompleted(object arg)
	{
		if (this.EnviarArquivosCompleted != null)
		{
			InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
			this.EnviarArquivosCompleted(this, new EnviarArquivosCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
		}
	}

	[SoapHeader("ValidationSoapHeaderValue")]
	[SoapDocumentMethod("http://pontualsistemas.net.br/FinalizaEnvioArquivo", RequestNamespace = "http://pontualsistemas.net.br/", ResponseNamespace = "http://pontualsistemas.net.br/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string FinalizaEnvioArquivo(string prefix)
	{
		object[] array = Invoke("FinalizaEnvioArquivo", new object[1] { prefix });
		return (string)array[0];
	}

	public void FinalizaEnvioArquivoAsync(string prefix)
	{
		FinalizaEnvioArquivoAsync(prefix, null);
	}

	public void FinalizaEnvioArquivoAsync(string prefix, object userState)
	{
		if (FinalizaEnvioArquivoOperationCompleted == null)
		{
			FinalizaEnvioArquivoOperationCompleted = OnFinalizaEnvioArquivoOperationCompleted;
		}
		InvokeAsync("FinalizaEnvioArquivo", new object[1] { prefix }, FinalizaEnvioArquivoOperationCompleted, userState);
	}

	private void OnFinalizaEnvioArquivoOperationCompleted(object arg)
	{
		if (this.FinalizaEnvioArquivoCompleted != null)
		{
			InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
			this.FinalizaEnvioArquivoCompleted(this, new FinalizaEnvioArquivoCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
		}
	}

	[SoapHeader("ValidationSoapHeaderValue")]
	[SoapDocumentMethod("http://pontualsistemas.net.br/EnviarNovaVersaoUnisof", RequestNamespace = "http://pontualsistemas.net.br/", ResponseNamespace = "http://pontualsistemas.net.br/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string EnviarNovaVersaoUnisof([XmlElement(DataType = "base64Binary")] byte[] arquivoVersao, string versao, string[] CNPJ)
	{
		object[] array = Invoke("EnviarNovaVersaoUnisof", new object[3] { arquivoVersao, versao, CNPJ });
		return (string)array[0];
	}

	public void EnviarNovaVersaoUnisofAsync(byte[] arquivoVersao, string versao, string[] CNPJ)
	{
		EnviarNovaVersaoUnisofAsync(arquivoVersao, versao, CNPJ, null);
	}

	public void EnviarNovaVersaoUnisofAsync(byte[] arquivoVersao, string versao, string[] CNPJ, object userState)
	{
		if (EnviarNovaVersaoUnisofOperationCompleted == null)
		{
			EnviarNovaVersaoUnisofOperationCompleted = OnEnviarNovaVersaoUnisofOperationCompleted;
		}
		InvokeAsync("EnviarNovaVersaoUnisof", new object[3] { arquivoVersao, versao, CNPJ }, EnviarNovaVersaoUnisofOperationCompleted, userState);
	}

	private void OnEnviarNovaVersaoUnisofOperationCompleted(object arg)
	{
		if (this.EnviarNovaVersaoUnisofCompleted != null)
		{
			InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
			this.EnviarNovaVersaoUnisofCompleted(this, new EnviarNovaVersaoUnisofCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
		}
	}

	[SoapHeader("ValidationSoapHeaderValue")]
	[SoapDocumentMethod("http://pontualsistemas.net.br/Atualizacao", RequestNamespace = "http://pontualsistemas.net.br/", ResponseNamespace = "http://pontualsistemas.net.br/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public retunidade[] Atualizacao(string data)
	{
		object[] array = Invoke("Atualizacao", new object[1] { data });
		return (retunidade[])array[0];
	}

	public void AtualizacaoAsync(string data)
	{
		AtualizacaoAsync(data, null);
	}

	public void AtualizacaoAsync(string data, object userState)
	{
		if (AtualizacaoOperationCompleted == null)
		{
			AtualizacaoOperationCompleted = OnAtualizacaoOperationCompleted;
		}
		InvokeAsync("Atualizacao", new object[1] { data }, AtualizacaoOperationCompleted, userState);
	}

	private void OnAtualizacaoOperationCompleted(object arg)
	{
		if (this.AtualizacaoCompleted != null)
		{
			InvokeCompletedEventArgs invokeCompletedEventArgs = (InvokeCompletedEventArgs)arg;
			this.AtualizacaoCompleted(this, new AtualizacaoCompletedEventArgs(invokeCompletedEventArgs.Results, invokeCompletedEventArgs.Error, invokeCompletedEventArgs.Cancelled, invokeCompletedEventArgs.UserState));
		}
	}

	public new void CancelAsync(object userState)
	{
		base.CancelAsync(userState);
	}

	private bool IsLocalFileSystemWebService(string url)
	{
		if (url == null || url == string.Empty)
		{
			return false;
		}
		Uri uri = new Uri(url);
		if (uri.Port >= 1024 && string.Compare(uri.Host, "localHost", StringComparison.OrdinalIgnoreCase) == 0)
		{
			return true;
		}
		return false;
	}
}
