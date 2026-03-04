using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FirebirdSql.Data.Common;

internal sealed class Charset
{
	internal const string Octets = "OCTETS";

	internal const string None = "NONE";

	private static readonly Dictionary<int, Charset> charsetsById;

	private static readonly Dictionary<string, Charset> charsetsByName;

	private int _id;

	private int _bytesPerCharacter;

	private string _name;

	private string _systemName;

	private Encoding _encoding;

	private bool _isNone;

	private bool _isOctets;

	public static Charset DefaultCharset => charsetsById.First().Value;

	public int Identifier => _id;

	public string Name => _name;

	public int BytesPerCharacter => _bytesPerCharacter;

	public bool IsOctetsCharset => _isOctets;

	public bool IsNoneCharset => _isNone;

	static Charset()
	{
		List<Charset> supportedCharsets = GetSupportedCharsets();
		charsetsById = supportedCharsets.ToDictionary((Charset x) => x.Identifier);
		charsetsByName = supportedCharsets.ToDictionary((Charset x) => x.Name, StringComparer.CurrentCultureIgnoreCase);
	}

	public static Charset GetCharset(int charsetId)
	{
		if (charsetsById.TryGetValue(charsetId, out var value))
		{
			return value;
		}
		return null;
	}

	public static Charset GetCharset(string charsetName)
	{
		if (charsetsByName.TryGetValue(charsetName, out var value))
		{
			return value;
		}
		return null;
	}

	private static List<Charset> GetSupportedCharsets()
	{
		List<Charset> obj = new List<Charset>
		{
			new Charset(0, "NONE", 1, "NONE"),
			new Charset(1, "OCTETS", 1, "OCTETS"),
			new Charset(2, "ASCII", 1, "ascii"),
			new Charset(3, "UNICODE_FSS", 3, "UTF-8"),
			new Charset(4, "UTF8", 4, "UTF-8")
		};
		TryAddCharset(obj, () => new Charset(5, "SJIS_0208", 2, "shift_jis"));
		TryAddCharset(obj, () => new Charset(6, "EUCJ_0208", 2, "euc-jp"));
		TryAddCharset(obj, () => new Charset(7, "ISO2022-JP", 2, "iso-2022-jp"));
		TryAddCharset(obj, () => new Charset(10, "DOS437", 1, "IBM437"));
		TryAddCharset(obj, () => new Charset(11, "DOS850", 1, "ibm850"));
		TryAddCharset(obj, () => new Charset(12, "DOS865", 1, "IBM865"));
		TryAddCharset(obj, () => new Charset(13, "DOS860", 1, "IBM860"));
		TryAddCharset(obj, () => new Charset(14, "DOS863", 1, "IBM863"));
		TryAddCharset(obj, () => new Charset(21, "ISO8859_1", 1, "iso-8859-1"));
		TryAddCharset(obj, () => new Charset(22, "ISO8859_2", 1, "iso-8859-2"));
		TryAddCharset(obj, () => new Charset(44, "KSC_5601", 2, "ks_c_5601-1987"));
		TryAddCharset(obj, () => new Charset(47, "DOS861", 1, "ibm861"));
		TryAddCharset(obj, () => new Charset(51, "WIN1250", 1, "windows-1250"));
		TryAddCharset(obj, () => new Charset(52, "WIN1251", 1, "windows-1251"));
		TryAddCharset(obj, () => new Charset(53, "WIN1252", 1, "windows-1252"));
		TryAddCharset(obj, () => new Charset(54, "WIN1253", 1, "windows-1253"));
		TryAddCharset(obj, () => new Charset(55, "WIN1254", 1, "windows-1254"));
		TryAddCharset(obj, () => new Charset(56, "BIG_5", 2, "big5"));
		TryAddCharset(obj, () => new Charset(57, "GB_2312", 2, "gb2312"));
		TryAddCharset(obj, () => new Charset(58, "WIN1255", 1, "windows-1255"));
		TryAddCharset(obj, () => new Charset(59, "WIN1256", 1, "windows-1256"));
		TryAddCharset(obj, () => new Charset(60, "WIN1257", 1, "windows-1257"));
		TryAddCharset(obj, () => new Charset(63, "KOI8R", 2, "koi8-r"));
		TryAddCharset(obj, () => new Charset(64, "KOI8U", 2, "koi8-u"));
		return obj;
	}

	private static void TryAddCharset(List<Charset> charsets, Func<Charset> charsetCreator)
	{
		try
		{
			charsets.Add(charsetCreator());
		}
		catch
		{
		}
	}

	public Charset(int id, string name, int bytesPerCharacter, string systemName)
	{
		_id = id;
		_name = name;
		_bytesPerCharacter = bytesPerCharacter;
		_systemName = systemName;
		_isNone = false;
		_isOctets = false;
		string systemName2 = _systemName;
		if (!(systemName2 == "NONE"))
		{
			if (systemName2 == "OCTETS")
			{
				_encoding = new BinaryEncoding();
				_isOctets = true;
			}
			else
			{
				_encoding = Encoding.GetEncoding(_systemName);
			}
		}
		else
		{
			_encoding = Encoding.GetEncoding(0);
			_isNone = true;
		}
	}

	public byte[] GetBytes(string s)
	{
		return _encoding.GetBytes(s);
	}

	public int GetBytes(string s, int charIndex, int charCount, byte[] bytes, int byteIndex)
	{
		return _encoding.GetBytes(s, charIndex, charCount, bytes, byteIndex);
	}

	public string GetString(byte[] buffer)
	{
		return GetString(buffer, 0, buffer.Length);
	}

	public string GetString(byte[] buffer, int index, int count)
	{
		return _encoding.GetString(buffer, index, count);
	}
}
