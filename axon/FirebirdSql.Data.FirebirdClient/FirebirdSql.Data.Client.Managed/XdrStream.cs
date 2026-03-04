using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using FirebirdSql.Data.Common;
using Ionic.Zlib;

namespace FirebirdSql.Data.Client.Managed;

internal class XdrStream : Stream
{
	private const int PreferredBufferSize = 32768;

	private static byte[] fill;

	private static byte[] pad;

	private Stream _innerStream;

	private Charset _charset;

	private bool _compression;

	private bool _ownsStream;

	private long _position;

	private List<byte> _outputBuffer;

	private ReadBuffer _inputBuffer;

	private ZlibCodec _deflate;

	private ZlibCodec _inflate;

	private byte[] _compressionBuffer;

	private int _operation;

	internal static byte[] Fill
	{
		get
		{
			if (fill == null)
			{
				fill = new byte[32767];
				for (int i = 0; i < fill.Length; i++)
				{
					fill[i] = 32;
				}
			}
			return fill;
		}
	}

	private static byte[] Pad => pad ?? (pad = new byte[4]);

	public override bool CanWrite => _innerStream.CanWrite;

	public override bool CanRead => _innerStream.CanRead;

	public override bool CanSeek => _innerStream.CanSeek;

	public override long Position
	{
		get
		{
			return _position;
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public override long Length => _innerStream.Length;

	private bool ValidOperationAvailable => _operation >= 0;

	public XdrStream()
		: this(Charset.DefaultCharset)
	{
	}

	public XdrStream(Charset charset)
		: this(new MemoryStream(), charset, compression: false, ownsStream: true)
	{
	}

	public XdrStream(byte[] buffer, Charset charset)
		: this(new MemoryStream(buffer), charset, compression: false, ownsStream: true)
	{
	}

	public XdrStream(Stream innerStream, Charset charset, bool compression, bool ownsStream)
	{
		_innerStream = innerStream;
		_charset = charset;
		_compression = compression;
		_ownsStream = ownsStream;
		_position = 0L;
		_outputBuffer = new List<byte>(32768);
		_inputBuffer = new ReadBuffer(32768);
		if (_compression)
		{
			_deflate = new ZlibCodec(CompressionMode.Compress);
			_inflate = new ZlibCodec(CompressionMode.Decompress);
			_compressionBuffer = new byte[1048576];
		}
		ResetOperation();
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			if (_ownsStream)
			{
				_innerStream?.Dispose();
			}
			_innerStream = null;
			_charset = null;
		}
	}

	public override void Flush()
	{
		CheckDisposed();
		byte[] buffer = _outputBuffer.ToArray();
		_outputBuffer.Clear();
		int count = buffer.Length;
		if (_compression)
		{
			_deflate.OutputBuffer = _compressionBuffer;
			_deflate.AvailableBytesOut = _compressionBuffer.Length;
			_deflate.NextOut = 0;
			_deflate.InputBuffer = buffer;
			_deflate.AvailableBytesIn = buffer.Length;
			_deflate.NextIn = 0;
			int rc = _deflate.Deflate(FlushType.Sync);
			if (rc != 0)
			{
				throw new IOException($"Error '{rc}' while compressing the data.");
			}
			if (_deflate.AvailableBytesIn != 0)
			{
				throw new IOException("Compression buffer too small.");
			}
			buffer = _compressionBuffer;
			count = _deflate.NextOut;
		}
		_innerStream.Write(buffer, 0, count);
		_innerStream.Flush();
	}

	public override void SetLength(long length)
	{
		CheckDisposed();
		throw new NotSupportedException();
	}

	public override long Seek(long offset, SeekOrigin loc)
	{
		CheckDisposed();
		throw new NotSupportedException();
	}

	public override int ReadByte()
	{
		CheckDisposed();
		EnsureReadable();
		throw new NotSupportedException();
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		CheckDisposed();
		EnsureReadable();
		if (_inputBuffer.Length < count)
		{
			byte[] readBuffer = new byte[32768];
			int read = _innerStream.Read(readBuffer, 0, readBuffer.Length);
			if (read != 0)
			{
				if (_compression)
				{
					_inflate.OutputBuffer = _compressionBuffer;
					_inflate.AvailableBytesOut = _compressionBuffer.Length;
					_inflate.NextOut = 0;
					_inflate.InputBuffer = readBuffer;
					_inflate.AvailableBytesIn = read;
					_inflate.NextIn = 0;
					int rc = _inflate.Inflate(FlushType.None);
					if (rc != 0)
					{
						throw new IOException($"Error '{rc}' while decompressing the data.");
					}
					if (_inflate.AvailableBytesIn != 0)
					{
						throw new IOException("Decompression buffer too small.");
					}
					readBuffer = _compressionBuffer;
					read = _inflate.NextOut;
				}
				_inputBuffer.AddRange(readBuffer, read);
			}
		}
		int dataLength = _inputBuffer.ReadInto(ref buffer, offset, count);
		_position += dataLength;
		return dataLength;
	}

	public override void WriteByte(byte value)
	{
		CheckDisposed();
		EnsureWritable();
		_outputBuffer.Add(value);
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		CheckDisposed();
		EnsureWritable();
		_outputBuffer.Capacity = Math.Max(_outputBuffer.Capacity, _outputBuffer.Count + count);
		for (int i = offset; i < count; i++)
		{
			_outputBuffer.Add(buffer[i]);
		}
	}

	public byte[] ToArray()
	{
		CheckDisposed();
		MemoryStream obj = (_innerStream as MemoryStream) ?? throw new InvalidOperationException();
		Flush();
		return obj.ToArray();
	}

	public int ReadOperation()
	{
		int result = (ValidOperationAvailable ? _operation : ReadNextOperation());
		ResetOperation();
		return result;
	}

	public int ReadNextOperation()
	{
		do
		{
			_operation = ReadInt32();
		}
		while (_operation == 71);
		return _operation;
	}

	public void SetOperation(int operation)
	{
		_operation = operation;
	}

	private void ResetOperation()
	{
		_operation = -1;
	}

	public byte[] ReadBytes(int count)
	{
		byte[] buffer = new byte[count];
		if (count > 0)
		{
			int toRead = count;
			int currentlyRead = -1;
			while (toRead > 0 && currentlyRead != 0)
			{
				toRead -= (currentlyRead = Read(buffer, count - toRead, toRead));
			}
			if (toRead == count)
			{
				throw new IOException();
			}
		}
		return buffer;
	}

	public byte[] ReadOpaque(int length)
	{
		byte[] result = ReadBytes(length);
		int padLength = (4 - length) & 3;
		if (padLength > 0)
		{
			Read(Pad, 0, padLength);
		}
		return result;
	}

	public byte[] ReadBuffer()
	{
		return ReadOpaque((ushort)ReadInt32());
	}

	public string ReadString()
	{
		return ReadString(_charset);
	}

	public string ReadString(int length)
	{
		return ReadString(_charset, length);
	}

	public string ReadString(Charset charset)
	{
		return ReadString(charset, ReadInt32());
	}

	public string ReadString(Charset charset, int length)
	{
		byte[] buffer = ReadOpaque(length);
		return charset.GetString(buffer, 0, buffer.Length);
	}

	public short ReadInt16()
	{
		return Convert.ToInt16(ReadInt32());
	}

	public int ReadInt32()
	{
		return IPAddress.HostToNetworkOrder(BitConverter.ToInt32(ReadBytes(4), 0));
	}

	public long ReadInt64()
	{
		return IPAddress.HostToNetworkOrder(BitConverter.ToInt64(ReadBytes(8), 0));
	}

	public Guid ReadGuid(int length)
	{
		return new Guid(ReadOpaque(length));
	}

	public float ReadSingle()
	{
		return BitConverter.ToSingle(BitConverter.GetBytes(ReadInt32()), 0);
	}

	public double ReadDouble()
	{
		return BitConverter.ToDouble(BitConverter.GetBytes(ReadInt64()), 0);
	}

	public DateTime ReadDateTime()
	{
		DateTime date = ReadDate();
		TimeSpan time = ReadTime();
		return date.Add(time);
	}

	public DateTime ReadDate()
	{
		return TypeDecoder.DecodeDate(ReadInt32());
	}

	public TimeSpan ReadTime()
	{
		return TypeDecoder.DecodeTime(ReadInt32());
	}

	public decimal ReadDecimal(int type, int scale)
	{
		decimal value = default(decimal);
		switch (type & -2)
		{
		case 500:
			return TypeDecoder.DecodeDecimal(ReadInt16(), scale, type);
		case 496:
			return TypeDecoder.DecodeDecimal(ReadInt32(), scale, type);
		case 550:
		case 580:
			return TypeDecoder.DecodeDecimal(ReadInt64(), scale, type);
		case 480:
		case 530:
			return Convert.ToDecimal(ReadDouble());
		default:
			return value;
		}
	}

	public bool ReadBoolean()
	{
		return TypeDecoder.DecodeBoolean(ReadOpaque(1));
	}

	public IscException ReadStatusVector()
	{
		IscException exception = null;
		bool eof = false;
		while (!eof)
		{
			int arg = ReadInt32();
			switch (arg)
			{
			case 0:
				exception?.BuildExceptionData();
				eof = true;
				continue;
			case 2:
			case 5:
				exception.Errors.Add(new IscError(arg, ReadString()));
				continue;
			case 4:
				exception.Errors.Add(new IscError(arg, ReadInt32()));
				continue;
			case 19:
				exception.Errors.Add(new IscError(arg, ReadString()));
				continue;
			}
			int er = ReadInt32();
			if (er != 0)
			{
				if (exception == null)
				{
					exception = IscException.ForBuilding();
				}
				exception.Errors.Add(new IscError(arg, er));
			}
		}
		return exception;
	}

	public void WriteOpaque(byte[] buffer)
	{
		WriteOpaque(buffer, buffer.Length);
	}

	public void WriteOpaque(byte[] buffer, int length)
	{
		if (buffer != null && length > 0)
		{
			Write(buffer, 0, buffer.Length);
			Write(Fill, 0, length - buffer.Length);
			Write(Pad, 0, (4 - length) & 3);
		}
	}

	public void WriteBuffer(byte[] buffer)
	{
		WriteBuffer(buffer, (buffer != null) ? buffer.Length : 0);
	}

	public void WriteBuffer(byte[] buffer, int length)
	{
		Write(length);
		if (buffer != null && length > 0)
		{
			Write(buffer, 0, length);
			Write(Pad, 0, (4 - length) & 3);
		}
	}

	public void WriteBlobBuffer(byte[] buffer)
	{
		int length = buffer.Length;
		if (length > 32767)
		{
			throw new IOException();
		}
		Write(length + 2);
		Write(length + 2);
		WriteByte((byte)((uint)length & 0xFFu));
		WriteByte((byte)((uint)(length >> 8) & 0xFFu));
		Write(buffer, 0, length);
		Write(Pad, 0, (4 - length + 2) & 3);
	}

	public void WriteTyped(int type, byte[] buffer)
	{
		int length;
		if (buffer == null)
		{
			Write(1);
			WriteByte((byte)type);
			length = 1;
		}
		else
		{
			length = buffer.Length + 1;
			Write(length);
			WriteByte((byte)type);
			Write(buffer, 0, buffer.Length);
		}
		Write(Pad, 0, (4 - length) & 3);
	}

	public void Write(string value)
	{
		byte[] buffer = _charset.GetBytes(value);
		WriteBuffer(buffer, buffer.Length);
	}

	public void Write(short value)
	{
		Write((int)value);
	}

	public void Write(int value)
	{
		Write(BitConverter.GetBytes(IPAddress.NetworkToHostOrder(value)), 0, 4);
	}

	public void Write(long value)
	{
		Write(BitConverter.GetBytes(IPAddress.NetworkToHostOrder(value)), 0, 8);
	}

	public void Write(float value)
	{
		byte[] buffer = BitConverter.GetBytes(value);
		Write(BitConverter.ToInt32(buffer, 0));
	}

	public void Write(double value)
	{
		byte[] buffer = BitConverter.GetBytes(value);
		Write(BitConverter.ToInt64(buffer, 0));
	}

	public void Write(decimal value, int type, int scale)
	{
		object numeric = TypeEncoder.EncodeDecimal(value, scale, type);
		switch (type & -2)
		{
		case 500:
			Write((short)numeric);
			break;
		case 496:
			Write((int)numeric);
			break;
		case 550:
		case 580:
			Write((long)numeric);
			break;
		case 480:
		case 530:
			Write((double)value);
			break;
		}
	}

	public void Write(bool value)
	{
		WriteOpaque(TypeEncoder.EncodeBoolean(value));
	}

	public void Write(DateTime value)
	{
		WriteDate(value);
		WriteTime(TypeHelper.DateTimeToTimeSpan(value));
	}

	public void WriteDate(DateTime value)
	{
		Write(TypeEncoder.EncodeDate(Convert.ToDateTime(value)));
	}

	public void WriteTime(TimeSpan value)
	{
		Write(TypeEncoder.EncodeTime(value));
	}

	private void CheckDisposed()
	{
		if (_innerStream == null)
		{
			throw new ObjectDisposedException(string.Format("The {0} is closed.", "XdrStream"));
		}
	}

	private void EnsureWritable()
	{
		if (!CanWrite)
		{
			throw new InvalidOperationException("Write operations are not allowed by this stream.");
		}
	}

	private void EnsureReadable()
	{
		if (!CanRead)
		{
			throw new InvalidOperationException("Read operations are not allowed by this stream.");
		}
	}
}
