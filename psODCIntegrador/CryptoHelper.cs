using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace psODCIntegrador;

public class CryptoHelper
{
	protected byte[] key { get; set; }

	protected byte[] iV { get; set; }

	private RijndaelManaged rjndl { get; set; }

	public CryptoHelper(byte[] key, byte[] iV)
	{
		rjndl = new RijndaelManaged();
		rjndl.KeySize = 256;
		rjndl.BlockSize = 128;
		rjndl.Mode = CipherMode.CBC;
		rjndl.Key = key;
		rjndl.IV = iV;
	}

	public CryptoHelper(string key, string iV)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(key);
		byte[] bytes2 = Encoding.UTF8.GetBytes(iV);
		rjndl = new RijndaelManaged();
		rjndl.KeySize = 256;
		rjndl.BlockSize = 128;
		rjndl.Mode = CipherMode.CBC;
		rjndl.Key = bytes;
		rjndl.IV = bytes2;
	}

	public string EncryptRijndael(string message)
	{
		return EncryptRijndael(message, rjndl.Key, rjndl.IV);
	}

	public string EncryptRijndael(string message, byte[] aesKey, byte[] aesIV)
	{
		ICryptoTransform transform = rjndl.CreateEncryptor(aesKey, aesIV);
		MemoryStream memoryStream = new MemoryStream();
		using (CryptoStream stream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write))
		{
			using StreamWriter streamWriter = new StreamWriter(stream, Encoding.UTF8);
			streamWriter.Write(message);
		}
		return Convert.ToBase64String(memoryStream.ToArray());
	}

	public string DecryptRijndael(string message)
	{
		return DecryptRijndael(Convert.FromBase64String(message));
	}

	public string DecryptRijndael(byte[] message)
	{
		return DecryptRijndael(message, rjndl.Key, rjndl.IV);
	}

	private string DecryptRijndael(byte[] message, byte[] aesKey, byte[] aesIV)
	{
		ICryptoTransform transform = rjndl.CreateDecryptor(aesKey, aesIV);
		string result = null;
		using (MemoryStream stream = new MemoryStream(message))
		{
			using CryptoStream stream2 = new CryptoStream(stream, transform, CryptoStreamMode.Read);
			using StreamReader streamReader = new StreamReader(stream2, Encoding.UTF8);
			result = streamReader.ReadToEnd();
		}
		return result;
	}
}
