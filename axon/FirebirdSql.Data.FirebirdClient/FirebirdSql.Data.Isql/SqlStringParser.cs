using System;
using System.Collections.Generic;
using System.Text;

namespace FirebirdSql.Data.Isql;

internal class SqlStringParser
{
	private string _source;

	private int _sourceLength;

	private string[] _tokens;

	public string[] Tokens
	{
		get
		{
			return _tokens;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException();
			}
			foreach (string value2 in value)
			{
				if (value == null)
				{
					throw new ArgumentNullException();
				}
				if (string.IsNullOrEmpty(value2))
				{
					throw new ArgumentException();
				}
			}
			_tokens = value;
		}
	}

	public SqlStringParser(string targetString)
	{
		_tokens = new string[1] { " " };
		_source = targetString;
		_sourceLength = targetString.Length;
	}

	public IEnumerable<FbStatement> Parse()
	{
		int lastYield = 0;
		int index2 = 0;
		StringBuilder rawResult = new StringBuilder();
		while (index2 < _sourceLength)
		{
			if (GetChar(index2) == '\'')
			{
				rawResult.Append(GetChar(index2));
				index2++;
				rawResult.Append(ProcessLiteral(ref index2));
				rawResult.Append(GetChar(index2));
				index2++;
				continue;
			}
			if (GetChar(index2) == '-' && GetNextChar(index2) == '-')
			{
				index2++;
				ProcessSinglelineComment(ref index2);
				index2++;
				continue;
			}
			if (GetChar(index2) == '/' && GetNextChar(index2) == '*')
			{
				index2++;
				ProcessMultilineComment(ref index2);
				index2++;
				continue;
			}
			string[] tokens = Tokens;
			int num = 0;
			while (true)
			{
				if (num < tokens.Length)
				{
					string token = tokens[num];
					if (string.Compare(_source, index2, token, 0, token.Length, StringComparison.Ordinal) == 0)
					{
						index2 += token.Length;
						yield return new FbStatement(_source.Substring(lastYield, index2 - lastYield - token.Length), rawResult.ToString());
						lastYield = index2;
						rawResult.Clear();
						break;
					}
					num++;
					continue;
				}
				if (rawResult.Length != 0 || !char.IsWhiteSpace(GetChar(index2)))
				{
					rawResult.Append(GetChar(index2));
				}
				index2++;
				break;
			}
		}
		if (index2 >= _sourceLength)
		{
			string parsed = _source.Substring(lastYield);
			if (!(parsed.Trim() == string.Empty))
			{
				yield return new FbStatement(parsed, rawResult.ToString());
				_ = _sourceLength;
				rawResult.Clear();
			}
		}
		else
		{
			yield return new FbStatement(_source.Substring(lastYield, index2 - lastYield), rawResult.ToString());
			rawResult.Clear();
		}
	}

	private string ProcessLiteral(ref int index)
	{
		StringBuilder sb = new StringBuilder();
		while (index < _sourceLength)
		{
			if (GetChar(index) == '\'')
			{
				if (GetNextChar(index) != '\'')
				{
					break;
				}
				sb.Append(GetChar(index));
				index++;
			}
			sb.Append(GetChar(index));
			index++;
		}
		return sb.ToString();
	}

	private void ProcessMultilineComment(ref int index)
	{
		while (index < _sourceLength)
		{
			if (GetChar(index) == '*' && GetNextChar(index) == '/')
			{
				index++;
				break;
			}
			index++;
		}
	}

	private void ProcessSinglelineComment(ref int index)
	{
		while (index < _sourceLength && GetChar(index) != '\n')
		{
			if (GetChar(index) == '\r')
			{
				if (GetNextChar(index) == '\n')
				{
					index++;
				}
				break;
			}
			index++;
		}
	}

	private char GetChar(int index)
	{
		return _source[index];
	}

	private char? GetNextChar(int index)
	{
		if (index + 1 >= _sourceLength)
		{
			return null;
		}
		return _source[index + 1];
	}
}
