using System.IO;
using System.Text;

namespace RestSharp.Extensions;

/// <summary>
/// Extension method overload!
/// </summary>
public static class MiscExtensions
{
	/// <summary>
	/// Save a byte array to a file
	/// </summary>
	/// <param name="input">Bytes to save</param>
	/// <param name="path">Full path to save file to</param>
	public static void SaveAs(this byte[] input, string path)
	{
		File.WriteAllBytes(path, input);
	}

	/// <summary>
	/// Read a stream into a byte array
	/// </summary>
	/// <param name="input">Stream to read</param>
	/// <returns>byte[]</returns>
	public static byte[] ReadAsBytes(this Stream input)
	{
		byte[] array = new byte[16384];
		using MemoryStream memoryStream = new MemoryStream();
		int count;
		while ((count = input.Read(array, 0, array.Length)) > 0)
		{
			memoryStream.Write(array, 0, count);
		}
		return memoryStream.ToArray();
	}

	/// <summary>
	/// Copies bytes from one stream to another
	/// </summary>
	/// <param name="input">The input stream.</param>
	/// <param name="output">The output stream.</param>
	public static void CopyTo(this Stream input, Stream output)
	{
		byte[] array = new byte[32768];
		while (true)
		{
			int num = input.Read(array, 0, array.Length);
			if (num <= 0)
			{
				break;
			}
			output.Write(array, 0, num);
		}
	}

	/// <summary>
	/// Converts a byte array to a string, using its byte order mark to convert it to the right encoding.
	/// http://www.shrinkrays.net/code-snippets/csharp/an-extension-method-for-converting-a-byte-array-to-a-string.aspx
	/// </summary>
	/// <param name="buffer">An array of bytes to convert</param>
	/// <returns>The byte as a string.</returns>
	public static string AsString(this byte[] buffer)
	{
		if (buffer == null)
		{
			return "";
		}
		Encoding uTF = Encoding.UTF8;
		return uTF.GetString(buffer, 0, buffer.Length);
	}
}
