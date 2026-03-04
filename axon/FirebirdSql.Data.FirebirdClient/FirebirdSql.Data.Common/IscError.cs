using System;
using System.Globalization;

namespace FirebirdSql.Data.Common;

[Serializable]
internal sealed class IscError
{
	private string _strParam;

	public string Message { get; set; }

	public int ErrorCode { get; }

	public int Type { get; }

	public string StrParam
	{
		get
		{
			switch (Type)
			{
			case 2:
			case 3:
			case 5:
			case 19:
				return _strParam;
			case 4:
				return ErrorCode.ToString(CultureInfo.InvariantCulture);
			default:
				return string.Empty;
			}
		}
	}

	public bool IsArgument
	{
		get
		{
			int type = Type;
			if ((uint)(type - 2) <= 3u)
			{
				return true;
			}
			return false;
		}
	}

	public bool IsWarning => Type == 18;

	internal IscError(int errorCode)
	{
		ErrorCode = errorCode;
	}

	internal IscError(int type, string strParam)
	{
		Type = type;
		_strParam = strParam;
	}

	internal IscError(int type, int errorCode)
	{
		Type = type;
		ErrorCode = errorCode;
	}
}
