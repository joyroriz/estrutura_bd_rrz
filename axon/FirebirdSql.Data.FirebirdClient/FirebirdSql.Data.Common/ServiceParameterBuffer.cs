using System;
using System.Text;

namespace FirebirdSql.Data.Common;

internal sealed class ServiceParameterBuffer : ParameterBuffer
{
	public ServiceParameterBuffer()
		: base(BitConverter.IsLittleEndian)
	{
	}

	public void Append(int type, byte value)
	{
		WriteByte(type);
		WriteByte(value);
	}

	public void Append(int type, int value)
	{
		WriteByte(type);
		Write(value);
	}

	public void Append(int type, string value)
	{
		Append(type, Encoding.UTF8.GetBytes(value));
	}

	public void Append(byte type, string value)
	{
		Append(type, Encoding.UTF8.GetBytes(value));
	}

	public void Append(int type, byte[] value)
	{
		WriteByte((byte)type);
		Write((short)value.Length);
		Write(value);
	}

	public void Append(byte type, byte[] value)
	{
		WriteByte(type);
		WriteByte((byte)value.Length);
		Write(value);
	}
}
