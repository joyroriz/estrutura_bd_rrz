using System;
using System.Runtime.Serialization;

namespace AXONlib.Helpers;

[Serializable]
public class HttpStatusCodeException : Exception
{
	public HttpStatusCodeException()
	{
	}

	public HttpStatusCodeException(string message)
		: base(message)
	{
	}

	public HttpStatusCodeException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected HttpStatusCodeException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
