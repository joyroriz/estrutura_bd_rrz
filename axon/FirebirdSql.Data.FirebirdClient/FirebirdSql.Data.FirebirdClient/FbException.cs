using System;
using System.ComponentModel;
using System.Data.Common;
using System.Runtime.Serialization;
using FirebirdSql.Data.Common;

namespace FirebirdSql.Data.FirebirdClient;

[Serializable]
public sealed class FbException : DbException
{
	private FbErrorCollection _errors;

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	public FbErrorCollection Errors => _errors ?? (_errors = new FbErrorCollection());

	public override int ErrorCode => (base.InnerException as IscException)?.ErrorCode ?? 0;

	public string SQLSTATE => (base.InnerException as IscException)?.SQLSTATE;

	internal FbException()
	{
	}

	internal FbException(string message)
		: base(message)
	{
	}

	internal FbException(string message, Exception innerException)
		: base(message, innerException)
	{
		if (innerException is IscException)
		{
			ProcessIscExceptionErrors((IscException)innerException);
		}
	}

	internal FbException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		_errors = (FbErrorCollection)info.GetValue("errors", typeof(FbErrorCollection));
	}

	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
		info.AddValue("errors", _errors);
	}

	internal void ProcessIscExceptionErrors(IscException innerException)
	{
		foreach (IscError error in innerException.Errors)
		{
			Errors.Add(error.Message, error.ErrorCode);
		}
	}
}
