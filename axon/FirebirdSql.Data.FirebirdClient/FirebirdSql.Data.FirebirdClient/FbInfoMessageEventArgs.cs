using System;
using FirebirdSql.Data.Common;

namespace FirebirdSql.Data.FirebirdClient;

public sealed class FbInfoMessageEventArgs : EventArgs
{
	private FbErrorCollection _errors;

	private string _message;

	public FbErrorCollection Errors => _errors;

	public string Message => _message;

	internal FbInfoMessageEventArgs(IscException ex)
	{
		_message = ex.Message;
		_errors = new FbErrorCollection();
		foreach (IscError error in ex.Errors)
		{
			_errors.Add(error.Message, error.ErrorCode);
		}
	}
}
