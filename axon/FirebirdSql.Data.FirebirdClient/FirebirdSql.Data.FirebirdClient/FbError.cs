using System;

namespace FirebirdSql.Data.FirebirdClient;

[Serializable]
public sealed class FbError
{
	private byte _classError;

	private int _lineNumber;

	private string _message;

	private int _number;

	public byte Class => _classError;

	public int LineNumber => _lineNumber;

	public string Message => _message;

	public int Number => _number;

	internal FbError(string message, int number)
		: this(0, 0, message, number)
	{
	}

	internal FbError(byte classError, string message, int number)
		: this(classError, 0, message, number)
	{
	}

	internal FbError(byte classError, int line, string message, int number)
	{
		_classError = classError;
		_lineNumber = line;
		_number = number;
		_message = message;
	}
}
