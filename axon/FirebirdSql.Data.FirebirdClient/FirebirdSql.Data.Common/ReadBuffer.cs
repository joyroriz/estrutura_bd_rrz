using System;

namespace FirebirdSql.Data.Common;

internal class ReadBuffer
{
	private byte[] _buffer;

	private int _readPosition;

	private int _writePosition;

	private int _length;

	public int Length => _length;

	public ReadBuffer(int bufferSize)
	{
		_buffer = new byte[bufferSize];
		_readPosition = 0;
		_writePosition = 0;
		_length = 0;
	}

	public void AddRange(byte[] source, int count)
	{
		ResizeBufferIfNeeded(count);
		for (int i = 0; i < count; i++)
		{
			if (_writePosition == _buffer.Length)
			{
				_writePosition = 0;
			}
			_buffer[_writePosition] = source[i];
			_writePosition++;
		}
		_length += count;
	}

	public int ReadInto(ref byte[] destination, int offset, int count)
	{
		count = Math.Min(count, _length);
		for (int i = 0; i < count; i++)
		{
			if (_readPosition == _buffer.Length)
			{
				_readPosition = 0;
			}
			destination[offset + i] = _buffer[_readPosition];
			_readPosition++;
		}
		_length -= count;
		return count;
	}

	private void ResizeBufferIfNeeded(int count)
	{
		int requiredLength = _length + count;
		if (requiredLength > _buffer.Length)
		{
			int newLength = _buffer.Length * 2;
			while (requiredLength > newLength)
			{
				newLength *= 2;
			}
			byte[] newBuffer = new byte[newLength];
			Array.Copy(_buffer, newBuffer, _buffer.Length);
			_buffer = newBuffer;
		}
	}
}
