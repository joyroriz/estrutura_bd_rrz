using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace psODCIntegrador.webserviceODC;

[GeneratedCode("System.Web.Services", "4.8.4084.0")]
[DebuggerStepThrough]
[DesignerCategory("code")]
public class ContasReceberCompletedEventArgs : AsyncCompletedEventArgs
{
	private object[] results;

	public contasrecebidaatualizacao[] Result
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (contasrecebidaatualizacao[])results[0];
		}
	}

	internal ContasReceberCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
		: base(exception, cancelled, userState)
	{
		this.results = results;
	}
}
