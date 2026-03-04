using System;
using System.IO;

namespace FirebirdSql.Data.Common;

internal abstract class BlobBase
{
	private int _rblFlags;

	private Charset _charset;

	private int _segmentSize;

	protected long _blobId;

	protected int _position;

	protected TransactionBase _transaction;

	public abstract int Handle { get; }

	public long Id => _blobId;

	public bool EOF => (_rblFlags & 4) != 0;

	protected int SegmentSize => _segmentSize;

	public abstract IDatabase Database { get; }

	protected BlobBase(IDatabase db)
	{
		_segmentSize = db.PacketSize;
		_charset = db.Charset;
	}

	public string ReadString()
	{
		byte[] buffer = Read();
		return _charset.GetString(buffer, 0, buffer.Length);
	}

	public byte[] Read()
	{
		using MemoryStream ms = new MemoryStream();
		try
		{
			Open();
			while (!EOF)
			{
				byte[] segment = GetSegment();
				ms.Write(segment, 0, segment.Length);
			}
			Close();
		}
		catch
		{
			Cancel();
			throw;
		}
		return ms.ToArray();
	}

	public void Write(string data)
	{
		Write(_charset.GetBytes(data));
	}

	public void Write(byte[] buffer)
	{
		Write(buffer, 0, buffer.Length);
	}

	public void Write(byte[] buffer, int index, int count)
	{
		try
		{
			Create();
			int length = count;
			int offset = index;
			int chunk = ((length >= _segmentSize) ? _segmentSize : length);
			byte[] tmpBuffer = new byte[chunk];
			while (length > 0)
			{
				if (chunk > length)
				{
					chunk = length;
					tmpBuffer = new byte[chunk];
				}
				Array.Copy(buffer, offset, tmpBuffer, 0, chunk);
				PutSegment(tmpBuffer);
				offset += chunk;
				length -= chunk;
			}
			Close();
		}
		catch
		{
			Cancel();
			throw;
		}
	}

	protected abstract void Create();

	protected abstract void Open();

	protected abstract byte[] GetSegment();

	protected abstract void PutSegment(byte[] buffer);

	protected abstract void Seek(int position);

	protected abstract void GetBlobInfo();

	protected abstract void Close();

	protected abstract void Cancel();

	protected void RblAddValue(int rblValue)
	{
		_rblFlags |= rblValue;
	}

	protected void RblRemoveValue(int rblValue)
	{
		_rblFlags &= ~rblValue;
	}
}
