using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;

namespace FirebirdSql.Data.Common;

[Serializable]
internal sealed class IscException : Exception
{
	private string _message;

	public List<IscError> Errors { get; private set; }

	public int ErrorCode { get; private set; }

	public string SQLSTATE { get; private set; }

	public override string Message => _message;

	public bool IsWarning => Errors.FirstOrDefault()?.IsWarning ?? false;

	private IscException(Exception innerException = null)
		: base(innerException?.Message, innerException)
	{
		Errors = new List<IscError>();
	}

	public static IscException ForBuilding()
	{
		return new IscException();
	}

	public static IscException ForErrorCode(int errorCode, Exception innerException = null)
	{
		IscException ex = new IscException(innerException);
		ex.Errors.Add(new IscError(1, errorCode));
		ex.BuildExceptionData();
		return ex;
	}

	public static IscException ForErrorCodes(IEnumerable<int> errorCodes, Exception innerException = null)
	{
		IscException result = new IscException(innerException);
		foreach (int errorCode in errorCodes)
		{
			result.Errors.Add(new IscError(1, errorCode));
		}
		result.BuildExceptionData();
		return result;
	}

	public static IscException ForSQLSTATE(string sqlState, Exception innerException = null)
	{
		IscException ex = new IscException(innerException);
		ex.Errors.Add(new IscError(19, sqlState));
		ex.BuildExceptionData();
		return ex;
	}

	public static IscException ForStrParam(string strParam, Exception innerException = null)
	{
		IscException ex = new IscException(innerException);
		ex.Errors.Add(new IscError(2, strParam));
		ex.BuildExceptionData();
		return ex;
	}

	public static IscException ForErrorCodeIntParam(int errorCode, int intParam, Exception innerException = null)
	{
		IscException ex = new IscException(innerException);
		ex.Errors.Add(new IscError(1, errorCode));
		ex.Errors.Add(new IscError(4, intParam));
		ex.BuildExceptionData();
		return ex;
	}

	public static IscException ForTypeErrorCodeStrParam(int type, int errorCode, string strParam, Exception innerException = null)
	{
		IscException ex = new IscException(innerException);
		ex.Errors.Add(new IscError(type, errorCode));
		ex.Errors.Add(new IscError(2, strParam));
		ex.BuildExceptionData();
		return ex;
	}

	public static IscException ForTypeErrorCodeIntParamStrParam(int type, int errorCode, int intParam, string strParam, Exception innerException = null)
	{
		IscException ex = new IscException(innerException);
		ex.Errors.Add(new IscError(type, errorCode));
		ex.Errors.Add(new IscError(4, intParam));
		ex.Errors.Add(new IscError(2, strParam));
		ex.BuildExceptionData();
		return ex;
	}

	private IscException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		Errors = (List<IscError>)info.GetValue("Errors", typeof(List<IscError>));
		ErrorCode = info.GetInt32("ErrorCode");
	}

	public void BuildExceptionData()
	{
		BuildErrorCode();
		BuildSqlState();
		BuildExceptionMessage();
	}

	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
		info.AddValue("Errors", Errors);
		info.AddValue("ErrorCode", ErrorCode);
	}

	public override string ToString()
	{
		return _message;
	}

	private void BuildErrorCode()
	{
		ErrorCode = ((Errors.Count != 0) ? Errors[0].ErrorCode : 0);
	}

	private void BuildSqlState()
	{
		IscError error = Errors.Find((IscError e) => e.Type == 19);
		if (error != null)
		{
			SQLSTATE = error.StrParam;
			return;
		}
		SQLSTATE = GetValueOrDefault(SqlStateMapping.Values, ErrorCode, (int _) => string.Empty);
	}

	private void BuildExceptionMessage()
	{
		StringBuilder builder = new StringBuilder();
		for (int i = 0; i < Errors.Count; i++)
		{
			if (Errors[i].Type != 1 && Errors[i].Type != 18)
			{
				continue;
			}
			int code = Errors[i].ErrorCode;
			string message = GetValueOrDefault(IscErrorMessages.Values, code, BuildDefaultErrorMessage);
			List<string> args = new List<string>();
			int index = i + 1;
			while (index < Errors.Count && Errors[index].IsArgument)
			{
				args.Add(Errors[index++].StrParam);
				i++;
			}
			try
			{
				switch (code)
				{
				case 335544517:
					ErrorCode = Convert.ToInt32(args[0], CultureInfo.InvariantCulture);
					break;
				case 335544842:
					AppendMessage(builder, message, args);
					break;
				default:
					AppendMessage(builder, message, args);
					break;
				case 335544848:
					break;
				}
			}
			catch
			{
				message = BuildDefaultErrorMessage(code);
				AppendMessage(builder, message, args);
			}
		}
		IscError mainError = new IscError(ErrorCode);
		mainError.Message = builder.ToString();
		Errors.Add(mainError);
		_message = builder.ToString();
	}

	private string BuildDefaultErrorMessage(int code)
	{
		return string.Format(CultureInfo.CurrentCulture, "No message for error code {0} found.", new object[1] { code });
	}

	private static string GetValueOrDefault(IDictionary<int, string> dictionary, int key, Func<int, string> defaultValueFactory)
	{
		if (!dictionary.TryGetValue(key, out var result))
		{
			return defaultValueFactory(key);
		}
		return result;
	}

	private static void AppendMessage(StringBuilder builder, string message, List<string> args)
	{
		if (builder.Length > 0)
		{
			builder.Append(Environment.NewLine);
		}
		builder.AppendFormat(CultureInfo.CurrentCulture, message, args.ToArray());
	}
}
