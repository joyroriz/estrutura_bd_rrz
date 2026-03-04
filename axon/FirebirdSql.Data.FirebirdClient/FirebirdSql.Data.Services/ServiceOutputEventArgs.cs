using System;

namespace FirebirdSql.Data.Services;

public sealed class ServiceOutputEventArgs : EventArgs
{
	public string Message { get; }

	public ServiceOutputEventArgs(string message)
	{
		Message = message;
	}
}
