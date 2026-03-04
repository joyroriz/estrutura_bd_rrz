using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using RestSharp.Extensions.MonoHttp;

namespace RestSharp.Extensions;

public static class StringExtensions
{
	public static string UrlDecode(this string input)
	{
		return HttpUtility.UrlDecode(input);
	}

	/// <summary>
	/// Uses Uri.EscapeDataString() based on recommendations on MSDN
	/// http://blogs.msdn.com/b/yangxind/archive/2006/11/09/don-t-use-net-system-uri-unescapedatastring-in-url-decoding.aspx
	/// </summary>
	public static string UrlEncode(this string input)
	{
		if (input == null)
		{
			throw new ArgumentNullException("input");
		}
		if (input.Length <= 32766)
		{
			return Uri.EscapeDataString(input);
		}
		StringBuilder stringBuilder = new StringBuilder(input.Length * 2);
		string text;
		for (int i = 0; i < input.Length; i += text.Length)
		{
			int length = Math.Min(input.Length - i, 32766);
			text = input.Substring(i, length);
			stringBuilder.Append(Uri.EscapeDataString(text));
		}
		return stringBuilder.ToString();
	}

	public static string HtmlDecode(this string input)
	{
		return HttpUtility.HtmlDecode(input);
	}

	public static string HtmlEncode(this string input)
	{
		return HttpUtility.HtmlEncode(input);
	}

	public static string HtmlAttributeEncode(this string input)
	{
		return HttpUtility.HtmlAttributeEncode(input);
	}

	/// <summary>
	/// Check that a string is not null or empty
	/// </summary>
	/// <param name="input">String to check</param>
	/// <returns>bool</returns>
	public static bool HasValue(this string input)
	{
		return !string.IsNullOrEmpty(input);
	}

	/// <summary>
	/// Remove underscores from a string
	/// </summary>
	/// <param name="input">String to process</param>
	/// <returns>string</returns>
	public static string RemoveUnderscoresAndDashes(this string input)
	{
		return input.Replace("_", "").Replace("-", "");
	}

	/// <summary>
	/// Parses most common JSON date formats
	/// </summary>
	/// <param name="input">JSON value to parse</param>
	/// <param name="culture"></param>
	/// <returns>DateTime</returns>
	public static DateTime ParseJsonDate(this string input, CultureInfo culture)
	{
		input = input.Replace("\n", "");
		input = input.Replace("\r", "");
		input = input.RemoveSurroundingQuotes();
		if (long.TryParse(input, out var result))
		{
			return new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddSeconds(result);
		}
		if (input.Contains("/Date("))
		{
			return ExtractDate(input, "\\\\?/Date\\((-?\\d+)(-|\\+)?([0-9]{4})?\\)\\\\?/", culture);
		}
		if (input.Contains("new Date("))
		{
			input = input.Replace(" ", "");
			return ExtractDate(input, "newDate\\((-?\\d+)*\\)", culture);
		}
		return ParseFormattedDate(input, culture);
	}

	/// <summary>
	/// Remove leading and trailing " from a string
	/// </summary>
	/// <param name="input">String to parse</param>
	/// <returns>String</returns>
	public static string RemoveSurroundingQuotes(this string input)
	{
		if (input.StartsWith("\"") && input.EndsWith("\""))
		{
			input = input.Substring(1, input.Length - 2);
		}
		return input;
	}

	private static DateTime ParseFormattedDate(string input, CultureInfo culture)
	{
		string[] formats = new string[8] { "u", "s", "yyyy'-'MM'-'dd'T'HH':'mm':'ss'Z'", "yyyy-MM-ddTHH:mm:ssZ", "yyyy-MM-dd HH:mm:ssZ", "yyyy-MM-ddTHH:mm:ss", "yyyy-MM-ddTHH:mm:sszzzzzz", "M/d/yyyy h:mm:ss tt" };
		if (DateTime.TryParseExact(input, formats, culture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var result))
		{
			return result;
		}
		if (DateTime.TryParse(input, culture, DateTimeStyles.None, out result))
		{
			return result;
		}
		return default(DateTime);
	}

	private static DateTime ExtractDate(string input, string pattern, CultureInfo culture)
	{
		DateTime result = DateTime.MinValue;
		Regex regex = new Regex(pattern);
		if (regex.IsMatch(input))
		{
			MatchCollection matchCollection = regex.Matches(input);
			Match match = matchCollection[0];
			long num = Convert.ToInt64(match.Groups[1].Value);
			result = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddMilliseconds(num);
			if (match.Groups.Count > 2 && !string.IsNullOrEmpty(match.Groups[3].Value))
			{
				DateTime dateTime = DateTime.ParseExact(match.Groups[3].Value, "HHmm", culture);
				result = ((match.Groups[2].Value == "+") ? result.Add(dateTime.TimeOfDay) : result.Subtract(dateTime.TimeOfDay));
			}
		}
		return result;
	}

	/// <summary>
	/// Checks a string to see if it matches a regex
	/// </summary>
	/// <param name="input">String to check</param>
	/// <param name="pattern">Pattern to match</param>
	/// <returns>bool</returns>
	public static bool Matches(this string input, string pattern)
	{
		return Regex.IsMatch(input, pattern);
	}

	/// <summary>
	/// Converts a string to pascal case
	/// </summary>
	/// <param name="lowercaseAndUnderscoredWord">String to convert</param>
	/// <param name="culture"></param>
	/// <returns>string</returns>
	public static string ToPascalCase(this string lowercaseAndUnderscoredWord, CultureInfo culture)
	{
		return lowercaseAndUnderscoredWord.ToPascalCase(removeUnderscores: true, culture);
	}

	/// <summary>
	/// Converts a string to pascal case with the option to remove underscores
	/// </summary>
	/// <param name="text">String to convert</param>
	/// <param name="removeUnderscores">Option to remove underscores</param>
	/// <param name="culture"></param>
	/// <returns></returns>
	public static string ToPascalCase(this string text, bool removeUnderscores, CultureInfo culture)
	{
		if (string.IsNullOrEmpty(text))
		{
			return text;
		}
		text = text.Replace("_", " ");
		string separator = (removeUnderscores ? string.Empty : "_");
		string[] array = text.Split(' ');
		if (array.Length > 1 || array[0].IsUpperCase())
		{
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].Length > 0)
				{
					string text2 = array[i];
					string text3 = text2.Substring(1);
					if (text3.IsUpperCase())
					{
						text3 = text3.ToLower(culture);
					}
					char c = char.ToUpper(text2[0], culture);
					array[i] = c + text3;
				}
			}
			return string.Join(separator, array);
		}
		return array[0].Substring(0, 1).ToUpper(culture) + array[0].Substring(1);
	}

	/// <summary>
	/// Converts a string to camel case
	/// </summary>
	/// <param name="lowercaseAndUnderscoredWord">String to convert</param>
	/// <param name="culture"></param>
	/// <returns>String</returns>
	public static string ToCamelCase(this string lowercaseAndUnderscoredWord, CultureInfo culture)
	{
		return lowercaseAndUnderscoredWord.ToPascalCase(culture).MakeInitialLowerCase();
	}

	/// <summary>
	/// Convert the first letter of a string to lower case
	/// </summary>
	/// <param name="word">String to convert</param>
	/// <returns>string</returns>
	public static string MakeInitialLowerCase(this string word)
	{
		return word.Substring(0, 1).ToLower() + word.Substring(1);
	}

	/// <summary>
	/// Checks to see if a string is all uppper case
	/// </summary>
	/// <param name="inputString">String to check</param>
	/// <returns>bool</returns>
	public static bool IsUpperCase(this string inputString)
	{
		return Regex.IsMatch(inputString, "^[A-Z]+$");
	}

	/// <summary>
	/// Add underscores to a pascal-cased string
	/// </summary>
	/// <param name="pascalCasedWord">String to convert</param>
	/// <returns>string</returns>
	public static string AddUnderscores(this string pascalCasedWord)
	{
		return Regex.Replace(Regex.Replace(Regex.Replace(pascalCasedWord, "([A-Z]+)([A-Z][a-z])", "$1_$2"), "([a-z\\d])([A-Z])", "$1_$2"), "[-\\s]", "_");
	}

	/// <summary>
	/// Add dashes to a pascal-cased string
	/// </summary>
	/// <param name="pascalCasedWord">String to convert</param>
	/// <returns>string</returns>
	public static string AddDashes(this string pascalCasedWord)
	{
		return Regex.Replace(Regex.Replace(Regex.Replace(pascalCasedWord, "([A-Z]+)([A-Z][a-z])", "$1-$2"), "([a-z\\d])([A-Z])", "$1-$2"), "[\\s]", "-");
	}

	/// <summary>
	/// Add an undescore prefix to a pascasl-cased string
	/// </summary>
	/// <param name="pascalCasedWord"></param>
	/// <returns></returns>
	public static string AddUnderscorePrefix(this string pascalCasedWord)
	{
		return $"_{pascalCasedWord}";
	}

	/// <summary>
	/// Add spaces to a pascal-cased string
	/// </summary>
	/// <param name="pascalCasedWord">String to convert</param>
	/// <returns>string</returns>
	public static string AddSpaces(this string pascalCasedWord)
	{
		return Regex.Replace(Regex.Replace(Regex.Replace(pascalCasedWord, "([A-Z]+)([A-Z][a-z])", "$1 $2"), "([a-z\\d])([A-Z])", "$1 $2"), "[-\\s]", " ");
	}

	/// <summary>
	/// Return possible variants of a name for name matching.
	/// </summary>
	/// <param name="name">String to convert</param>
	/// <param name="culture">The culture to use for conversion</param>
	/// <returns>IEnumerable&lt;string&gt;</returns>
	public static IEnumerable<string> GetNameVariants(this string name, CultureInfo culture)
	{
		if (!string.IsNullOrEmpty(name))
		{
			yield return name;
			yield return name.ToCamelCase(culture);
			yield return name.ToLower(culture);
			yield return name.AddUnderscores();
			yield return name.AddUnderscores().ToLower(culture);
			yield return name.AddDashes();
			yield return name.AddDashes().ToLower(culture);
			yield return name.AddUnderscorePrefix();
			yield return name.ToCamelCase(culture).AddUnderscorePrefix();
			yield return name.AddSpaces();
			yield return name.AddSpaces().ToLower(culture);
		}
	}
}
