using System;
using System.Text;

namespace FirebirdSql.Data.Common;

internal sealed class DatabaseParameterBuffer : ParameterBuffer
{
	public DatabaseParameterBuffer()
		: base(BitConverter.IsLittleEndian)
	{
	}

	public void Append(int type, byte value)
	{
		WriteByte(type);
		WriteByte(1);
		Write(value);
	}

	public void Append(int type, short value)
	{
		WriteByte(type);
		WriteByte(2);
		Write(value);
	}

	public void Append(int type, int value)
	{
		WriteByte(type);
		WriteByte((byte)4);
		Write(value);
	}

	public void Append(int type, string content)
	{
		Append(type, Encoding.UTF8.GetBytes(content));
	}

	public void Append(int type, byte[] buffer)
	{
		WriteByte(type);
		WriteByte(buffer.Length);
		Write(buffer);
	}
}
