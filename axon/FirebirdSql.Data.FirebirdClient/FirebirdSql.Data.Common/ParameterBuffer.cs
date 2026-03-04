using System;
using System.IO;
using System.Net;

namespace FirebirdSql.Data.Common;

internal abstract class ParameterBuffer
{
	private MemoryStream _stream;

	public short Length => (short)ToArray().Length;

	protected bool IsLittleEndian { get; }

	protected ParameterBuffer(bool isLittleEndian)
	{
		_stream = new MemoryStream();
		IsLittleEndian = isLittleEndian;
	}

	public virtual void Append(int type)
	{
		WriteByte(type);
	}

	public byte[] ToArray()
	{
		return _stream.ToArray();
	}

	protected void WriteByte(int value)
	{
		WriteByte((byte)value);
	}

	protected void WriteByte(byte value)
	{
		_stream.WriteByte(value);
	}

	protected void Write(byte value)
	{
		WriteByte(value);
	}

	protected void Write(short value)
	{
		if (!IsLittleEndian)
		{
			value = IPAddress.NetworkToHostOrder(value);
		}
		byte[] buffer = BitConverter.GetBytes(value);
		_stream.Write(buffer, 0, buffer.Length);
	}

	protected void Write(int value)
	{
		if (!IsLittleEndian)
		{
			value = IPAddress.NetworkToHostOrder(value);
		}
		byte[] buffer = BitConverter.GetBytes(value);
		_stream.Write(buffer, 0, buffer.Length);
	}

	protected void Write(byte[] buffer)
	{
		Write(buffer, 0, buffer.Length);
	}

	protected void Write(byte[] buffer, int offset, int count)
	{
		_stream.Write(buffer, offset, count);
	}
}
