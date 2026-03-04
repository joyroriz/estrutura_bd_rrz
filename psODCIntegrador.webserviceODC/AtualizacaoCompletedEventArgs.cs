using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace psODCIntegrador.webserviceODC;

[GeneratedCode("System.Web.Services", "4.8.4084.0")]
[DebuggerStepThrough]
[DesignerCategory("code")]
public class AtualizacaoCompletedEventArgs : AsyncCompletedEventArgs
{
	private object[] results;

	public retunidade[] Result
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (retunidade[])results[0];
		}
	}

	internal AtualizacaoCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
		: base(exception, cancelled, userState)
	{
		this.results = results;
	}
}
