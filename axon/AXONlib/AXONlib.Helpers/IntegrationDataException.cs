using System;
using System.Runtime.Serialization;

namespace AXONlib.Helpers;

[Serializable]
public class IntegrationDataException : Exception
{
	public IntegrationDataException()
	{
	}

	public IntegrationDataException(string message)
		: base(message)
	{
	}

	public IntegrationDataException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected IntegrationDataException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
