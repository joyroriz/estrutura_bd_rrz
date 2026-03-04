using System;
using System.Security.Cryptography;
using System.Text;

namespace AXONlib.Helpers;

public class Encryption
{
	private const string senha = "049238";

	public string Encrypt(string Message)
	{
		try
		{
			UTF8Encoding UTF8 = new UTF8Encoding();
			MD5CryptoServiceProvider HashProvider = new MD5CryptoServiceProvider();
			byte[] TDESKey = HashProvider.ComputeHash(UTF8.GetBytes("049238"));
			TripleDESCryptoServiceProvider TDESAlgorithm = new TripleDESCryptoServiceProvider();
			TDESAlgorithm.Key = TDESKey;
			TDESAlgorithm.Mode = CipherMode.ECB;
			TDESAlgorithm.Padding = PaddingMode.PKCS7;
			byte[] DataToEncrypt = UTF8.GetBytes(Message);
			byte[] Results;
			try
			{
				Results = TDESAlgorithm.CreateEncryptor().TransformFinalBlock(DataToEncrypt, 0, DataToEncrypt.Length);
			}
			finally
			{
				TDESAlgorithm.Clear();
				HashProvider.Clear();
			}
			return Convert.ToBase64String(Results);
		}
		catch (Exception)
		{
			return Message;
		}
	}

	public string Decrypt(string Message)
	{
		try
		{
			UTF8Encoding UTF8 = new UTF8Encoding();
			MD5CryptoServiceProvider HashProvider = new MD5CryptoServiceProvider();
			byte[] TDESKey = HashProvider.ComputeHash(UTF8.GetBytes("049238"));
			TripleDESCryptoServiceProvider TDESAlgorithm = new TripleDESCryptoServiceProvider();
			TDESAlgorithm.Key = TDESKey;
			TDESAlgorithm.Mode = CipherMode.ECB;
			TDESAlgorithm.Padding = PaddingMode.PKCS7;
			byte[] DataToDecrypt = Convert.FromBase64String(Message);
			byte[] Results;
			try
			{
				Results = TDESAlgorithm.CreateDecryptor().TransformFinalBlock(DataToDecrypt, 0, DataToDecrypt.Length);
			}
			finally
			{
				TDESAlgorithm.Clear();
				HashProvider.Clear();
			}
			return UTF8.GetString(Results);
		}
		catch (Exception)
		{
			return Message;
		}
	}
}
