using System;
using System.IO;

namespace RestSharp;

/// <summary>
/// Container for files to be uploaded with requests
/// </summary>
public class FileParameter
{
	/// <summary>
	/// The length of data to be sent
	/// </summary>
	public long ContentLength { get; set; }

	/// <summary>
	/// Provides raw data for file
	/// </summary>
	public Action<Stream> Writer { get; set; }

	/// <summary>
	/// Name of the file to use when uploading
	/// </summary>
	public string FileName { get; set; }

	/// <summary>
	/// MIME content type of file
	/// </summary>
	public string ContentType { get; set; }

	/// <summary>
	/// Name of the parameter
	/// </summary>
	public string Name { get; set; }

	/// <summary>
	///  Creates a file parameter from an array of bytes.
	/// </summary>
	/// <param name="name">The parameter name to use in the request.</param>
	/// <param name="data">The data to use as the file's contents.</param>
	/// <param name="filename">The filename to use in the request.</param>
	/// <param name="contentType">The content type to use in the request.</param>
	/// <returns>The <see cref="T:RestSharp.FileParameter" /></returns>
	public static FileParameter Create(string name, byte[] data, string filename, string contentType)
	{
		long longLength = data.LongLength;
		FileParameter fileParameter = new FileParameter();
		fileParameter.Writer = delegate(Stream s)
		{
			s.Write(data, 0, data.Length);
		};
		fileParameter.FileName = filename;
		fileParameter.ContentType = contentType;
		fileParameter.ContentLength = longLength;
		fileParameter.Name = name;
		return fileParameter;
	}

	/// <summary>
	///  Creates a file parameter from an array of bytes.
	/// </summary>
	/// <param name="name">The parameter name to use in the request.</param>
	/// <param name="data">The data to use as the file's contents.</param>
	/// <param name="filename">The filename to use in the request.</param>
	/// <returns>The <see cref="T:RestSharp.FileParameter" /> using the default content type.</returns>
	public static FileParameter Create(string name, byte[] data, string filename)
	{
		return Create(name, data, filename, null);
	}
}
