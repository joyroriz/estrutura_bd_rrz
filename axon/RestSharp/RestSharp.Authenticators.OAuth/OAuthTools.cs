using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using RestSharp.Authenticators.OAuth.Extensions;

namespace RestSharp.Authenticators.OAuth;

[Serializable]
internal static class OAuthTools
{
	private const string ALPHA_NUMERIC = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz1234567890";

	private const string DIGIT = "1234567890";

	private const string LOWER = "abcdefghijklmnopqrstuvwxyz";

	private const string UNRESERVED = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz1234567890-._~";

	private const string UPPER = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

	private static readonly Random random;

	private static readonly object randomLock;

	private static readonly RandomNumberGenerator rng;

	/// <summary>
	/// All text parameters are UTF-8 encoded (per section 5.1).
	/// </summary>
	/// <seealso cref="!:http://www.hueniverse.com/hueniverse/2008/10/beginners-gui-1.html" /> 
	private static readonly Encoding encoding;

	/// <summary>
	/// The set of characters that are unreserved in RFC 2396 but are NOT unreserved in RFC 3986.
	/// </summary>
	/// <seealso cref="!:http://stackoverflow.com/questions/846487/how-to-get-uri-escapedatastring-to-comply-with-rfc-3986" />
	private static readonly string[] uriRfc3986CharsToEscape;

	private static readonly string[] uriRfc3968EscapedHex;

	static OAuthTools()
	{
		randomLock = new object();
		rng = RandomNumberGenerator.Create();
		encoding = Encoding.UTF8;
		uriRfc3986CharsToEscape = new string[5] { "!", "*", "'", "(", ")" };
		uriRfc3968EscapedHex = new string[5] { "%21", "%2A", "%27", "%28", "%29" };
		byte[] array = new byte[4];
		rng.GetNonZeroBytes(array);
		random = new Random(BitConverter.ToInt32(array, 0));
	}

	/// <summary>
	/// Generates a random 16-byte lowercase alphanumeric string. 
	/// </summary>
	/// <seealso cref="!:http://oauth.net/core/1.0#nonce" />
	/// <returns></returns>
	public static string GetNonce()
	{
		char[] array = new char[16];
		lock (randomLock)
		{
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = "abcdefghijklmnopqrstuvwxyz1234567890"[random.Next(0, "abcdefghijklmnopqrstuvwxyz1234567890".Length)];
			}
		}
		return new string(array);
	}

	/// <summary>
	/// Generates a timestamp based on the current elapsed seconds since '01/01/1970 0000 GMT"
	/// </summary>
	/// <seealso cref="!:http://oauth.net/core/1.0#nonce" />
	/// <returns></returns>
	public static string GetTimestamp()
	{
		return GetTimestamp(DateTime.UtcNow);
	}

	/// <summary>
	/// Generates a timestamp based on the elapsed seconds of a given time since '01/01/1970 0000 GMT"
	/// </summary>
	/// <seealso cref="!:http://oauth.net/core/1.0#nonce" />
	/// <param name="dateTime">A specified point in time.</param>
	/// <returns></returns>
	public static string GetTimestamp(DateTime dateTime)
	{
		return dateTime.ToUnixTime().ToString();
	}

	/// <summary>
	/// URL encodes a string based on section 5.1 of the OAuth spec.
	/// Namely, percent encoding with [RFC3986], avoiding unreserved characters,
	/// upper-casing hexadecimal characters, and UTF-8 encoding for text value pairs.
	/// </summary>
	/// <param name="value">The value to escape.</param>
	/// <returns>The escaped value.</returns>
	/// <remarks>
	/// The <see cref="M:System.Uri.EscapeDataString(System.String)" /> method is <i>supposed</i> to take on
	/// RFC 3986 behavior if certain elements are present in a .config file.  Even if this
	/// actually worked (which in my experiments it <i>doesn't</i>), we can't rely on every
	/// host actually having this configuration element present.
	/// </remarks>
	/// <seealso cref="!:http://oauth.net/core/1.0#encoding_parameters" />
	/// <seealso cref="!:http://stackoverflow.com/questions/846487/how-to-get-uri-escapedatastring-to-comply-with-rfc-3986" />
	public static string UrlEncodeRelaxed(string value)
	{
		StringBuilder stringBuilder = new StringBuilder(Uri.EscapeDataString(value));
		for (int i = 0; i < uriRfc3986CharsToEscape.Length; i++)
		{
			string oldValue = uriRfc3986CharsToEscape[i];
			stringBuilder.Replace(oldValue, uriRfc3968EscapedHex[i]);
		}
		return stringBuilder.ToString();
	}

	/// <summary>
	/// URL encodes a string based on section 5.1 of the OAuth spec.
	/// Namely, percent encoding with [RFC3986], avoiding unreserved characters,
	/// upper-casing hexadecimal characters, and UTF-8 encoding for text value pairs.
	/// </summary>
	/// <param name="value"></param>
	/// <seealso cref="!:http://oauth.net/core/1.0#encoding_parameters" />
	public static string UrlEncodeStrict(string value)
	{
		string result = "";
		value.ForEach(delegate(char c)
		{
			result += ("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz1234567890-._~".Contains(c) ? c.ToString() : c.ToString().PercentEncode());
		});
		return result;
	}

	/// <summary>
	/// Sorts a collection of key-value pairs by name, and then value if equal,
	/// concatenating them into a single string. This string should be encoded
	/// prior to, or after normalization is run.
	/// </summary>
	/// <seealso cref="!:http://oauth.net/core/1.0#rfc.section.9.1.1" />
	/// <param name="parameters"></param>
	/// <returns></returns>
	public static string NormalizeRequestParameters(WebParameterCollection parameters)
	{
		WebParameterCollection collection = SortParametersExcludingSignature(parameters);
		return collection.Concatenate("=", "&");
	}

	/// <summary>
	/// Sorts a <see cref="T:RestSharp.Authenticators.OAuth.WebParameterCollection" /> by name, and then value if equal.
	/// </summary>
	/// <param name="parameters">A collection of parameters to sort</param>
	/// <returns>A sorted parameter collection</returns>
	public static WebParameterCollection SortParametersExcludingSignature(WebParameterCollection parameters)
	{
		WebParameterCollection webParameterCollection = new WebParameterCollection(parameters);
		IEnumerable<WebPair> parametersToRemove = webParameterCollection.Where((WebPair n) => n.Name.EqualsIgnoreCase("oauth_signature"));
		webParameterCollection.RemoveAll(parametersToRemove);
		webParameterCollection.ForEach(delegate(WebPair p)
		{
			p.Name = UrlEncodeStrict(p.Name);
			p.Value = UrlEncodeStrict(p.Value);
		});
		webParameterCollection.Sort((WebPair x, WebPair y) => (string.CompareOrdinal(x.Name, y.Name) == 0) ? string.CompareOrdinal(x.Value, y.Value) : string.CompareOrdinal(x.Name, y.Name));
		return webParameterCollection;
	}

	/// <summary>
	/// Creates a request URL suitable for making OAuth requests.
	/// Resulting URLs must exclude port 80 or port 443 when accompanied by HTTP and HTTPS, respectively.
	/// Resulting URLs must be lower case.
	/// </summary>
	/// <seealso cref="!:http://oauth.net/core/1.0#rfc.section.9.1.2" />
	/// <param name="url">The original request URL</param>
	/// <returns></returns>
	public static string ConstructRequestUrl(Uri url)
	{
		if (url == null)
		{
			throw new ArgumentNullException("url");
		}
		StringBuilder stringBuilder = new StringBuilder();
		string value = "{0}://{1}".FormatWith(url.Scheme, url.Host);
		string text = ":{0}".FormatWith(url.Port);
		bool flag = url.Scheme == "http" && url.Port == 80;
		bool flag2 = url.Scheme == "https" && url.Port == 443;
		stringBuilder.Append(value);
		stringBuilder.Append((!flag && !flag2) ? text : "");
		stringBuilder.Append(url.AbsolutePath);
		return stringBuilder.ToString();
	}

	/// <summary>
	/// Creates a request elements concatentation value to send with a request. 
	/// This is also known as the signature base.
	/// </summary>
	/// <seealso cref="!:http://oauth.net/core/1.0#rfc.section.9.1.3" />
	/// <seealso cref="!:http://oauth.net/core/1.0#sig_base_example" />
	/// <param name="method">The request's HTTP method type</param>
	/// <param name="url">The request URL</param>
	/// <param name="parameters">The request's parameters</param>
	/// <returns>A signature base string</returns>
	public static string ConcatenateRequestElements(string method, string url, WebParameterCollection parameters)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string value = method.ToUpper().Then("&");
		string value2 = UrlEncodeRelaxed(ConstructRequestUrl(url.AsUri())).Then("&");
		string value3 = UrlEncodeRelaxed(NormalizeRequestParameters(parameters));
		stringBuilder.Append(value);
		stringBuilder.Append(value2);
		stringBuilder.Append(value3);
		return stringBuilder.ToString();
	}

	/// <summary>
	/// Creates a signature value given a signature base and the consumer secret.
	/// This method is used when the token secret is currently unknown.
	/// </summary>
	/// <seealso cref="!:http://oauth.net/core/1.0#rfc.section.9.2" />
	/// <param name="signatureMethod">The hashing method</param>
	/// <param name="signatureBase">The signature base</param>
	/// <param name="consumerSecret">The consumer key</param>
	/// <returns></returns>
	public static string GetSignature(OAuthSignatureMethod signatureMethod, string signatureBase, string consumerSecret)
	{
		return GetSignature(signatureMethod, OAuthSignatureTreatment.Escaped, signatureBase, consumerSecret, null);
	}

	/// <summary>
	/// Creates a signature value given a signature base and the consumer secret.
	/// This method is used when the token secret is currently unknown.
	/// </summary>
	/// <seealso cref="!:http://oauth.net/core/1.0#rfc.section.9.2" />
	/// <param name="signatureMethod">The hashing method</param>
	/// <param name="signatureTreatment">The treatment to use on a signature value</param>
	/// <param name="signatureBase">The signature base</param>
	/// <param name="consumerSecret">The consumer key</param>
	/// <returns></returns>
	public static string GetSignature(OAuthSignatureMethod signatureMethod, OAuthSignatureTreatment signatureTreatment, string signatureBase, string consumerSecret)
	{
		return GetSignature(signatureMethod, signatureTreatment, signatureBase, consumerSecret, null);
	}

	/// <summary>
	/// Creates a signature value given a signature base and the consumer secret and a known token secret.
	/// </summary>
	/// <seealso cref="!:http://oauth.net/core/1.0#rfc.section.9.2" />
	/// <param name="signatureMethod">The hashing method</param>
	/// <param name="signatureBase">The signature base</param>
	/// <param name="consumerSecret">The consumer secret</param>
	/// <param name="tokenSecret">The token secret</param>
	/// <returns></returns>
	public static string GetSignature(OAuthSignatureMethod signatureMethod, string signatureBase, string consumerSecret, string tokenSecret)
	{
		return GetSignature(signatureMethod, OAuthSignatureTreatment.Escaped, consumerSecret, tokenSecret);
	}

	/// <summary>
	/// Creates a signature value given a signature base and the consumer secret and a known token secret.
	/// </summary>
	/// <seealso cref="!:http://oauth.net/core/1.0#rfc.section.9.2" />
	/// <param name="signatureMethod">The hashing method</param>
	/// <param name="signatureTreatment">The treatment to use on a signature value</param>
	/// <param name="signatureBase">The signature base</param>
	/// <param name="consumerSecret">The consumer secret</param>
	/// <param name="tokenSecret">The token secret</param>
	/// <returns></returns>
	public static string GetSignature(OAuthSignatureMethod signatureMethod, OAuthSignatureTreatment signatureTreatment, string signatureBase, string consumerSecret, string tokenSecret)
	{
		if (tokenSecret.IsNullOrBlank())
		{
			tokenSecret = string.Empty;
		}
		consumerSecret = UrlEncodeRelaxed(consumerSecret);
		tokenSecret = UrlEncodeRelaxed(tokenSecret);
		string text;
		switch (signatureMethod)
		{
		case OAuthSignatureMethod.HmacSha1:
		{
			HMACSHA1 hMACSHA = new HMACSHA1();
			string s = "{0}&{1}".FormatWith(consumerSecret, tokenSecret);
			hMACSHA.Key = encoding.GetBytes(s);
			text = signatureBase.HashWith(hMACSHA);
			break;
		}
		case OAuthSignatureMethod.PlainText:
			text = "{0}&{1}".FormatWith(consumerSecret, tokenSecret);
			break;
		default:
			throw new NotImplementedException("Only HMAC-SHA1 is currently supported.");
		}
		return (signatureTreatment == OAuthSignatureTreatment.Escaped) ? UrlEncodeRelaxed(text) : text;
	}
}
