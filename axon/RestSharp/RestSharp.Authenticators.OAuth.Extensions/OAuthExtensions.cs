using System;
using System.Security.Cryptography;
using System.Text;

namespace RestSharp.Authenticators.OAuth.Extensions;

internal static class OAuthExtensions
{
	public static string ToRequestValue(this OAuthSignatureMethod signatureMethod)
	{
		string text = signatureMethod.ToString().ToUpper();
		int num = text.IndexOf("SHA1");
		if (num <= -1)
		{
			return text;
		}
		return text.Insert(num, "-");
	}

	public static OAuthSignatureMethod FromRequestValue(this string signatureMethod)
	{
		return signatureMethod switch
		{
			"HMAC-SHA1" => OAuthSignatureMethod.HmacSha1, 
			"RSA-SHA1" => OAuthSignatureMethod.RsaSha1, 
			_ => OAuthSignatureMethod.PlainText, 
		};
	}

	public static string HashWith(this string input, HashAlgorithm algorithm)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(input);
		byte[] inArray = algorithm.ComputeHash(bytes);
		return Convert.ToBase64String(inArray);
	}
}
