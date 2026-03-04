using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace RestSharp.Extensions.MonoHttp;

internal class HttpEncoder
{
	private static readonly char[] hexChars;

	private static readonly object entitiesLock;

	private static SortedDictionary<string, char> entities;

	private static readonly HttpEncoder defaultEncoder;

	private static readonly HttpEncoder currentEncoder;

	private static IDictionary<string, char> Entities
	{
		get
		{
			lock (entitiesLock)
			{
				if (entities == null)
				{
					InitEntities();
				}
				return entities;
			}
		}
	}

	public static HttpEncoder Current => currentEncoder;

	public static HttpEncoder Default => defaultEncoder;

	static HttpEncoder()
	{
		hexChars = "0123456789abcdef".ToCharArray();
		entitiesLock = new object();
		defaultEncoder = new HttpEncoder();
		currentEncoder = defaultEncoder;
	}

	internal static void HeaderNameValueEncode(string headerName, string headerValue, out string encodedHeaderName, out string encodedHeaderValue)
	{
		encodedHeaderName = (string.IsNullOrEmpty(headerName) ? headerName : EncodeHeaderString(headerName));
		encodedHeaderValue = (string.IsNullOrEmpty(headerValue) ? headerValue : EncodeHeaderString(headerValue));
	}

	private static void StringBuilderAppend(string s, ref StringBuilder sb)
	{
		if (sb == null)
		{
			sb = new StringBuilder(s);
		}
		else
		{
			sb.Append(s);
		}
	}

	private static string EncodeHeaderString(string input)
	{
		StringBuilder sb = null;
		foreach (char c in input)
		{
			if ((c < ' ' && c != '\t') || c == '\u007f')
			{
				StringBuilderAppend($"%{(int)c:x2}", ref sb);
			}
		}
		if (sb == null)
		{
			return input;
		}
		return sb.ToString();
	}

	internal static string UrlPathEncode(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return value;
		}
		MemoryStream memoryStream = new MemoryStream();
		int length = value.Length;
		for (int i = 0; i < length; i++)
		{
			UrlPathEncodeChar(value[i], memoryStream);
		}
		byte[] array = memoryStream.ToArray();
		return Encoding.ASCII.GetString(array, 0, array.Length);
	}

	internal static byte[] UrlEncodeToBytes(byte[] bytes, int offset, int count)
	{
		if (bytes == null)
		{
			throw new ArgumentNullException("bytes");
		}
		int num = bytes.Length;
		if (num == 0)
		{
			return new byte[0];
		}
		if (offset < 0 || offset >= num)
		{
			throw new ArgumentOutOfRangeException("offset");
		}
		if (count < 0 || count > num - offset)
		{
			throw new ArgumentOutOfRangeException("count");
		}
		MemoryStream memoryStream = new MemoryStream(count);
		int num2 = offset + count;
		for (int i = offset; i < num2; i++)
		{
			UrlEncodeChar((char)bytes[i], memoryStream, isUnicode: false);
		}
		return memoryStream.ToArray();
	}

	internal static string HtmlEncode(string s)
	{
		if (s == null)
		{
			return null;
		}
		if (s.Length == 0)
		{
			return string.Empty;
		}
		bool flag = false;
		foreach (char c in s)
		{
			if (c == '&' || c == '"' || c == '<' || c == '>' || c > '\u009f')
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return s;
		}
		StringBuilder stringBuilder = new StringBuilder();
		int length = s.Length;
		for (int j = 0; j < length; j++)
		{
			switch (s[j])
			{
			case '&':
				stringBuilder.Append("&amp;");
				continue;
			case '>':
				stringBuilder.Append("&gt;");
				continue;
			case '<':
				stringBuilder.Append("&lt;");
				continue;
			case '"':
				stringBuilder.Append("&quot;");
				continue;
			case '＜':
				stringBuilder.Append("&#65308;");
				continue;
			case '＞':
				stringBuilder.Append("&#65310;");
				continue;
			}
			char c2 = s[j];
			if (c2 > '\u009f' && c2 < 'Ā')
			{
				stringBuilder.Append("&#");
				int num = c2;
				stringBuilder.Append(num.ToString(Helpers.InvariantCulture));
				stringBuilder.Append(";");
			}
			else
			{
				stringBuilder.Append(c2);
			}
		}
		return stringBuilder.ToString();
	}

	internal static string HtmlAttributeEncode(string s)
	{
		if (s == null)
		{
			return null;
		}
		if (s.Length == 0)
		{
			return string.Empty;
		}
		bool flag = false;
		foreach (char c in s)
		{
			if (c == '&' || c == '"' || c == '<')
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return s;
		}
		StringBuilder stringBuilder = new StringBuilder();
		int length = s.Length;
		for (int j = 0; j < length; j++)
		{
			switch (s[j])
			{
			case '&':
				stringBuilder.Append("&amp;");
				break;
			case '"':
				stringBuilder.Append("&quot;");
				break;
			case '<':
				stringBuilder.Append("&lt;");
				break;
			default:
				stringBuilder.Append(s[j]);
				break;
			}
		}
		return stringBuilder.ToString();
	}

	internal static string HtmlDecode(string s)
	{
		if (s == null)
		{
			return null;
		}
		if (s.Length == 0)
		{
			return string.Empty;
		}
		if (s.IndexOf('&') == -1)
		{
			return s;
		}
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		int length = s.Length;
		int num = 0;
		int num2 = 0;
		bool flag = false;
		bool flag2 = false;
		for (int i = 0; i < length; i++)
		{
			char c = s[i];
			if (num == 0)
			{
				if (c == '&')
				{
					stringBuilder.Append(c);
					num = 1;
				}
				else
				{
					stringBuilder2.Append(c);
				}
				continue;
			}
			if (c == '&')
			{
				num = 1;
				if (flag2)
				{
					stringBuilder.Append(num2.ToString(Helpers.InvariantCulture));
					flag2 = false;
				}
				stringBuilder2.Append(stringBuilder);
				stringBuilder.Length = 0;
				stringBuilder.Append('&');
				continue;
			}
			switch (num)
			{
			case 1:
				if (c == ';')
				{
					num = 0;
					stringBuilder2.Append(stringBuilder);
					stringBuilder2.Append(c);
					stringBuilder.Length = 0;
				}
				else
				{
					num2 = 0;
					flag = false;
					num = ((c != '#') ? 2 : 3);
					stringBuilder.Append(c);
				}
				break;
			case 2:
				stringBuilder.Append(c);
				if (c == ';')
				{
					string text = stringBuilder.ToString();
					if (text.Length > 1 && Entities.ContainsKey(text.Substring(1, text.Length - 2)))
					{
						text = Entities[text.Substring(1, text.Length - 2)].ToString();
					}
					stringBuilder2.Append(text);
					num = 0;
					stringBuilder.Length = 0;
				}
				break;
			case 3:
				if (c == ';')
				{
					if (num2 > 65535)
					{
						stringBuilder2.Append("&#");
						stringBuilder2.Append(num2.ToString(Helpers.InvariantCulture));
						stringBuilder2.Append(";");
					}
					else
					{
						stringBuilder2.Append((char)num2);
					}
					num = 0;
					stringBuilder.Length = 0;
					flag2 = false;
				}
				else if (flag && Uri.IsHexDigit(c))
				{
					num2 = num2 * 16 + Uri.FromHex(c);
					flag2 = true;
				}
				else if (char.IsDigit(c))
				{
					num2 = num2 * 10 + (c - 48);
					flag2 = true;
				}
				else if (num2 == 0 && (c == 'x' || c == 'X'))
				{
					flag = true;
				}
				else
				{
					num = 2;
					if (flag2)
					{
						stringBuilder.Append(num2.ToString(Helpers.InvariantCulture));
						flag2 = false;
					}
					stringBuilder.Append(c);
				}
				break;
			}
		}
		if (stringBuilder.Length > 0)
		{
			stringBuilder2.Append(stringBuilder);
		}
		else if (flag2)
		{
			stringBuilder2.Append(num2.ToString(Helpers.InvariantCulture));
		}
		return stringBuilder2.ToString();
	}

	internal static bool NotEncoded(char c)
	{
		if (c != '!' && c != '(' && c != ')' && c != '*' && c != '-' && c != '.')
		{
			return c == '_';
		}
		return true;
	}

	internal static void UrlEncodeChar(char c, Stream result, bool isUnicode)
	{
		if (c > 'ÿ')
		{
			result.WriteByte(37);
			result.WriteByte(117);
			int num = (int)c >> 12;
			result.WriteByte((byte)hexChars[num]);
			num = ((int)c >> 8) & 0xF;
			result.WriteByte((byte)hexChars[num]);
			num = ((int)c >> 4) & 0xF;
			result.WriteByte((byte)hexChars[num]);
			num = c & 0xF;
			result.WriteByte((byte)hexChars[num]);
		}
		else if (c > ' ' && NotEncoded(c))
		{
			result.WriteByte((byte)c);
		}
		else if (c == ' ')
		{
			result.WriteByte(43);
		}
		else if (c < '0' || (c < 'A' && c > '9') || (c > 'Z' && c < 'a') || c > 'z')
		{
			if (isUnicode && c > '\u007f')
			{
				result.WriteByte(37);
				result.WriteByte(117);
				result.WriteByte(48);
				result.WriteByte(48);
			}
			else
			{
				result.WriteByte(37);
			}
			int num2 = (int)c >> 4;
			result.WriteByte((byte)hexChars[num2]);
			num2 = c & 0xF;
			result.WriteByte((byte)hexChars[num2]);
		}
		else
		{
			result.WriteByte((byte)c);
		}
	}

	internal static void UrlPathEncodeChar(char c, Stream result)
	{
		if (c < '!' || c > '~')
		{
			byte[] bytes = Encoding.UTF8.GetBytes(c.ToString());
			for (int i = 0; i < bytes.Length; i++)
			{
				result.WriteByte(37);
				int num = bytes[i] >> 4;
				result.WriteByte((byte)hexChars[num]);
				num = bytes[i] & 0xF;
				result.WriteByte((byte)hexChars[num]);
			}
		}
		else if (c == ' ')
		{
			result.WriteByte(37);
			result.WriteByte(50);
			result.WriteByte(48);
		}
		else
		{
			result.WriteByte((byte)c);
		}
	}

	private static void InitEntities()
	{
		SortedDictionary<string, char> sortedDictionary = new SortedDictionary<string, char>(StringComparer.Ordinal);
		sortedDictionary.Add("nbsp", '\u00a0');
		sortedDictionary.Add("iexcl", '¡');
		sortedDictionary.Add("cent", '¢');
		sortedDictionary.Add("pound", '£');
		sortedDictionary.Add("curren", '¤');
		sortedDictionary.Add("yen", '¥');
		sortedDictionary.Add("brvbar", '¦');
		sortedDictionary.Add("sect", '§');
		sortedDictionary.Add("uml", '\u00a8');
		sortedDictionary.Add("copy", '©');
		sortedDictionary.Add("ordf", 'ª');
		sortedDictionary.Add("laquo", '«');
		sortedDictionary.Add("not", '¬');
		sortedDictionary.Add("shy", '­');
		sortedDictionary.Add("reg", '®');
		sortedDictionary.Add("macr", '\u00af');
		sortedDictionary.Add("deg", '°');
		sortedDictionary.Add("plusmn", '±');
		sortedDictionary.Add("sup2", '²');
		sortedDictionary.Add("sup3", '³');
		sortedDictionary.Add("acute", '\u00b4');
		sortedDictionary.Add("micro", 'µ');
		sortedDictionary.Add("para", '¶');
		sortedDictionary.Add("middot", '·');
		sortedDictionary.Add("cedil", '\u00b8');
		sortedDictionary.Add("sup1", '¹');
		sortedDictionary.Add("ordm", 'º');
		sortedDictionary.Add("raquo", '»');
		sortedDictionary.Add("frac14", '¼');
		sortedDictionary.Add("frac12", '½');
		sortedDictionary.Add("frac34", '¾');
		sortedDictionary.Add("iquest", '¿');
		sortedDictionary.Add("Agrave", 'À');
		sortedDictionary.Add("Aacute", 'Á');
		sortedDictionary.Add("Acirc", 'Â');
		sortedDictionary.Add("Atilde", 'Ã');
		sortedDictionary.Add("Auml", 'Ä');
		sortedDictionary.Add("Aring", 'Å');
		sortedDictionary.Add("AElig", 'Æ');
		sortedDictionary.Add("Ccedil", 'Ç');
		sortedDictionary.Add("Egrave", 'È');
		sortedDictionary.Add("Eacute", 'É');
		sortedDictionary.Add("Ecirc", 'Ê');
		sortedDictionary.Add("Euml", 'Ë');
		sortedDictionary.Add("Igrave", 'Ì');
		sortedDictionary.Add("Iacute", 'Í');
		sortedDictionary.Add("Icirc", 'Î');
		sortedDictionary.Add("Iuml", 'Ï');
		sortedDictionary.Add("ETH", 'Ð');
		sortedDictionary.Add("Ntilde", 'Ñ');
		sortedDictionary.Add("Ograve", 'Ò');
		sortedDictionary.Add("Oacute", 'Ó');
		sortedDictionary.Add("Ocirc", 'Ô');
		sortedDictionary.Add("Otilde", 'Õ');
		sortedDictionary.Add("Ouml", 'Ö');
		sortedDictionary.Add("times", '×');
		sortedDictionary.Add("Oslash", 'Ø');
		sortedDictionary.Add("Ugrave", 'Ù');
		sortedDictionary.Add("Uacute", 'Ú');
		sortedDictionary.Add("Ucirc", 'Û');
		sortedDictionary.Add("Uuml", 'Ü');
		sortedDictionary.Add("Yacute", 'Ý');
		sortedDictionary.Add("THORN", 'Þ');
		sortedDictionary.Add("szlig", 'ß');
		sortedDictionary.Add("agrave", 'à');
		sortedDictionary.Add("aacute", 'á');
		sortedDictionary.Add("acirc", 'â');
		sortedDictionary.Add("atilde", 'ã');
		sortedDictionary.Add("auml", 'ä');
		sortedDictionary.Add("aring", 'å');
		sortedDictionary.Add("aelig", 'æ');
		sortedDictionary.Add("ccedil", 'ç');
		sortedDictionary.Add("egrave", 'è');
		sortedDictionary.Add("eacute", 'é');
		sortedDictionary.Add("ecirc", 'ê');
		sortedDictionary.Add("euml", 'ë');
		sortedDictionary.Add("igrave", 'ì');
		sortedDictionary.Add("iacute", 'í');
		sortedDictionary.Add("icirc", 'î');
		sortedDictionary.Add("iuml", 'ï');
		sortedDictionary.Add("eth", 'ð');
		sortedDictionary.Add("ntilde", 'ñ');
		sortedDictionary.Add("ograve", 'ò');
		sortedDictionary.Add("oacute", 'ó');
		sortedDictionary.Add("ocirc", 'ô');
		sortedDictionary.Add("otilde", 'õ');
		sortedDictionary.Add("ouml", 'ö');
		sortedDictionary.Add("divide", '÷');
		sortedDictionary.Add("oslash", 'ø');
		sortedDictionary.Add("ugrave", 'ù');
		sortedDictionary.Add("uacute", 'ú');
		sortedDictionary.Add("ucirc", 'û');
		sortedDictionary.Add("uuml", 'ü');
		sortedDictionary.Add("yacute", 'ý');
		sortedDictionary.Add("thorn", 'þ');
		sortedDictionary.Add("yuml", 'ÿ');
		sortedDictionary.Add("fnof", 'ƒ');
		sortedDictionary.Add("Alpha", 'Α');
		sortedDictionary.Add("Beta", 'Β');
		sortedDictionary.Add("Gamma", 'Γ');
		sortedDictionary.Add("Delta", 'Δ');
		sortedDictionary.Add("Epsilon", 'Ε');
		sortedDictionary.Add("Zeta", 'Ζ');
		sortedDictionary.Add("Eta", 'Η');
		sortedDictionary.Add("Theta", 'Θ');
		sortedDictionary.Add("Iota", 'Ι');
		sortedDictionary.Add("Kappa", 'Κ');
		sortedDictionary.Add("Lambda", 'Λ');
		sortedDictionary.Add("Mu", 'Μ');
		sortedDictionary.Add("Nu", 'Ν');
		sortedDictionary.Add("Xi", 'Ξ');
		sortedDictionary.Add("Omicron", 'Ο');
		sortedDictionary.Add("Pi", 'Π');
		sortedDictionary.Add("Rho", 'Ρ');
		sortedDictionary.Add("Sigma", 'Σ');
		sortedDictionary.Add("Tau", 'Τ');
		sortedDictionary.Add("Upsilon", 'Υ');
		sortedDictionary.Add("Phi", 'Φ');
		sortedDictionary.Add("Chi", 'Χ');
		sortedDictionary.Add("Psi", 'Ψ');
		sortedDictionary.Add("Omega", 'Ω');
		sortedDictionary.Add("alpha", 'α');
		sortedDictionary.Add("beta", 'β');
		sortedDictionary.Add("gamma", 'γ');
		sortedDictionary.Add("delta", 'δ');
		sortedDictionary.Add("epsilon", 'ε');
		sortedDictionary.Add("zeta", 'ζ');
		sortedDictionary.Add("eta", 'η');
		sortedDictionary.Add("theta", 'θ');
		sortedDictionary.Add("iota", 'ι');
		sortedDictionary.Add("kappa", 'κ');
		sortedDictionary.Add("lambda", 'λ');
		sortedDictionary.Add("mu", 'μ');
		sortedDictionary.Add("nu", 'ν');
		sortedDictionary.Add("xi", 'ξ');
		sortedDictionary.Add("omicron", 'ο');
		sortedDictionary.Add("pi", 'π');
		sortedDictionary.Add("rho", 'ρ');
		sortedDictionary.Add("sigmaf", 'ς');
		sortedDictionary.Add("sigma", 'σ');
		sortedDictionary.Add("tau", 'τ');
		sortedDictionary.Add("upsilon", 'υ');
		sortedDictionary.Add("phi", 'φ');
		sortedDictionary.Add("chi", 'χ');
		sortedDictionary.Add("psi", 'ψ');
		sortedDictionary.Add("omega", 'ω');
		sortedDictionary.Add("thetasym", 'ϑ');
		sortedDictionary.Add("upsih", 'ϒ');
		sortedDictionary.Add("piv", 'ϖ');
		sortedDictionary.Add("bull", '•');
		sortedDictionary.Add("hellip", '…');
		sortedDictionary.Add("prime", '′');
		sortedDictionary.Add("Prime", '″');
		sortedDictionary.Add("oline", '‾');
		sortedDictionary.Add("frasl", '⁄');
		sortedDictionary.Add("weierp", '℘');
		sortedDictionary.Add("image", 'ℑ');
		sortedDictionary.Add("real", 'ℜ');
		sortedDictionary.Add("trade", '™');
		sortedDictionary.Add("alefsym", 'ℵ');
		sortedDictionary.Add("larr", '←');
		sortedDictionary.Add("uarr", '↑');
		sortedDictionary.Add("rarr", '→');
		sortedDictionary.Add("darr", '↓');
		sortedDictionary.Add("harr", '↔');
		sortedDictionary.Add("crarr", '↵');
		sortedDictionary.Add("lArr", '⇐');
		sortedDictionary.Add("uArr", '⇑');
		sortedDictionary.Add("rArr", '⇒');
		sortedDictionary.Add("dArr", '⇓');
		sortedDictionary.Add("hArr", '⇔');
		sortedDictionary.Add("forall", '∀');
		sortedDictionary.Add("part", '∂');
		sortedDictionary.Add("exist", '∃');
		sortedDictionary.Add("empty", '∅');
		sortedDictionary.Add("nabla", '∇');
		sortedDictionary.Add("isin", '∈');
		sortedDictionary.Add("notin", '∉');
		sortedDictionary.Add("ni", '∋');
		sortedDictionary.Add("prod", '∏');
		sortedDictionary.Add("sum", '∑');
		sortedDictionary.Add("minus", '−');
		sortedDictionary.Add("lowast", '∗');
		sortedDictionary.Add("radic", '√');
		sortedDictionary.Add("prop", '∝');
		sortedDictionary.Add("infin", '∞');
		sortedDictionary.Add("ang", '∠');
		sortedDictionary.Add("and", '∧');
		sortedDictionary.Add("or", '∨');
		sortedDictionary.Add("cap", '∩');
		sortedDictionary.Add("cup", '∪');
		sortedDictionary.Add("int", '∫');
		sortedDictionary.Add("there4", '∴');
		sortedDictionary.Add("sim", '∼');
		sortedDictionary.Add("cong", '≅');
		sortedDictionary.Add("asymp", '≈');
		sortedDictionary.Add("ne", '≠');
		sortedDictionary.Add("equiv", '≡');
		sortedDictionary.Add("le", '≤');
		sortedDictionary.Add("ge", '≥');
		sortedDictionary.Add("sub", '⊂');
		sortedDictionary.Add("sup", '⊃');
		sortedDictionary.Add("nsub", '⊄');
		sortedDictionary.Add("sube", '⊆');
		sortedDictionary.Add("supe", '⊇');
		sortedDictionary.Add("oplus", '⊕');
		sortedDictionary.Add("otimes", '⊗');
		sortedDictionary.Add("perp", '⊥');
		sortedDictionary.Add("sdot", '⋅');
		sortedDictionary.Add("lceil", '⌈');
		sortedDictionary.Add("rceil", '⌉');
		sortedDictionary.Add("lfloor", '⌊');
		sortedDictionary.Add("rfloor", '⌋');
		sortedDictionary.Add("lang", '〈');
		sortedDictionary.Add("rang", '〉');
		sortedDictionary.Add("loz", '◊');
		sortedDictionary.Add("spades", '♠');
		sortedDictionary.Add("clubs", '♣');
		sortedDictionary.Add("hearts", '♥');
		sortedDictionary.Add("diams", '♦');
		sortedDictionary.Add("quot", '"');
		sortedDictionary.Add("amp", '&');
		sortedDictionary.Add("lt", '<');
		sortedDictionary.Add("gt", '>');
		sortedDictionary.Add("OElig", 'Œ');
		sortedDictionary.Add("oelig", 'œ');
		sortedDictionary.Add("Scaron", 'Š');
		sortedDictionary.Add("scaron", 'š');
		sortedDictionary.Add("Yuml", 'Ÿ');
		sortedDictionary.Add("circ", 'ˆ');
		sortedDictionary.Add("tilde", '\u02dc');
		sortedDictionary.Add("ensp", '\u2002');
		sortedDictionary.Add("emsp", '\u2003');
		sortedDictionary.Add("thinsp", '\u2009');
		sortedDictionary.Add("zwnj", '\u200c');
		sortedDictionary.Add("zwj", '\u200d');
		sortedDictionary.Add("lrm", '\u200e');
		sortedDictionary.Add("rlm", '\u200f');
		sortedDictionary.Add("ndash", '–');
		sortedDictionary.Add("mdash", '—');
		sortedDictionary.Add("lsquo", '‘');
		sortedDictionary.Add("rsquo", '’');
		sortedDictionary.Add("sbquo", '‚');
		sortedDictionary.Add("ldquo", '“');
		sortedDictionary.Add("rdquo", '”');
		sortedDictionary.Add("bdquo", '„');
		sortedDictionary.Add("dagger", '†');
		sortedDictionary.Add("Dagger", '‡');
		sortedDictionary.Add("permil", '‰');
		sortedDictionary.Add("lsaquo", '‹');
		sortedDictionary.Add("rsaquo", '›');
		sortedDictionary.Add("euro", '€');
		entities = sortedDictionary;
	}
}
