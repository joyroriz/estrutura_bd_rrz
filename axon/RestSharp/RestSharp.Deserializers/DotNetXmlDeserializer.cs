using System.IO;
using System.Text;
using System.Xml.Serialization;

namespace RestSharp.Deserializers;

/// <summary>
/// Wrapper for System.Xml.Serialization.XmlSerializer.
/// </summary>
public class DotNetXmlDeserializer : IDeserializer
{
	public string DateFormat { get; set; }

	public string Namespace { get; set; }

	public string RootElement { get; set; }

	public T Deserialize<T>(IRestResponse response)
	{
		if (string.IsNullOrEmpty(response.Content))
		{
			return default(T);
		}
		using MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(response.Content));
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(T));
		return (T)xmlSerializer.Deserialize(stream);
	}
}
