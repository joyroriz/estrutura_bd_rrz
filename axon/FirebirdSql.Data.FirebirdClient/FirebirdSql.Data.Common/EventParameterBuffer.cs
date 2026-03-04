using System;
using System.Text;

namespace FirebirdSql.Data.Common;

internal sealed class EventParameterBuffer : ParameterBuffer
{
	public EventParameterBuffer()
		: base(BitConverter.IsLittleEndian)
	{
	}

	public void Append(string content, int actualCount)
	{
		Append(Encoding.UTF8.GetBytes(content), actualCount);
	}

	public void Append(byte[] content, int actualCount)
	{
		WriteByte(content.Length);
		Write(content);
		Write(actualCount);
	}
}
