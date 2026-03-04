using System;
using System.IO;
using FirebirdSql.Data.Common;

namespace FirebirdSql.Data.Client.Managed.Version10;

internal sealed class GdsBlob : BlobBase
{
	private const int DataSegment = 0;

	private const int SeekMode = 0;

	private GdsDatabase _database;

	private int _blobHandle;

	public override IDatabase Database => _database;

	public override int Handle => _blobHandle;

	public GdsBlob(IDatabase db, TransactionBase transaction)
		: this(db, transaction, 0L)
	{
	}

	public GdsBlob(IDatabase db, TransactionBase transaction, long blobId)
		: base(db)
	{
		if (!(db is GdsDatabase))
		{
			throw new ArgumentException(string.Format("Specified argument is not of {0} type.", "GdsDatabase"));
		}
		if (!(transaction is GdsTransaction))
		{
			throw new ArgumentException(string.Format("Specified argument is not of {0} type.", "GdsTransaction"));
		}
		_database = (GdsDatabase)db;
		_transaction = transaction;
		_position = 0;
		_blobHandle = 0;
		_blobId = blobId;
	}

	protected override void Create()
	{
		try
		{
			CreateOrOpen(34, null);
			RblAddValue(8);
		}
		catch (IscException)
		{
			throw;
		}
	}

	protected override void Open()
	{
		try
		{
			CreateOrOpen(35, null);
		}
		catch (IscException)
		{
			throw;
		}
	}

	protected override byte[] GetSegment()
	{
		int requested = base.SegmentSize;
		try
		{
			_database.XdrStream.Write(36);
			_database.XdrStream.Write(_blobHandle);
			_database.XdrStream.Write((requested + 2 < 32767) ? (requested + 2) : 32767);
			_database.XdrStream.Write(0);
			_database.XdrStream.Flush();
			GenericResponse response = _database.ReadGenericResponse();
			RblRemoveValue(2);
			if (response.ObjectHandle == 1)
			{
				RblAddValue(2);
			}
			else if (response.ObjectHandle == 2)
			{
				RblAddValue(4);
			}
			byte[] buffer = response.Data;
			if (buffer.Length == 0)
			{
				return buffer;
			}
			int len = 0;
			int srcpos = 0;
			int destpos = 0;
			while (srcpos < buffer.Length)
			{
				len = IscHelper.VaxInteger(buffer, srcpos, 2);
				srcpos += 2;
				Buffer.BlockCopy(buffer, srcpos, buffer, destpos, len);
				srcpos += len;
				destpos += len;
			}
			byte[] result = new byte[destpos];
			Buffer.BlockCopy(buffer, 0, result, 0, destpos);
			return result;
		}
		catch (IOException ex)
		{
			throw IscException.ForErrorCode(335544726, ex);
		}
	}

	protected override void PutSegment(byte[] buffer)
	{
		try
		{
			_database.XdrStream.Write(44);
			_database.XdrStream.Write(_blobHandle);
			_database.XdrStream.WriteBlobBuffer(buffer);
			_database.XdrStream.Flush();
			_database.ReadResponse();
		}
		catch (IOException ex)
		{
			throw IscException.ForErrorCode(335544726, ex);
		}
	}

	protected override void Seek(int position)
	{
		try
		{
			_database.XdrStream.Write(61);
			_database.XdrStream.Write(_blobHandle);
			_database.XdrStream.Write(0);
			_database.XdrStream.Write(position);
			_database.XdrStream.Flush();
			GenericResponse response = (GenericResponse)_database.ReadResponse();
			_position = response.ObjectHandle;
		}
		catch (IOException ex)
		{
			throw IscException.ForErrorCode(335544721, ex);
		}
	}

	protected override void GetBlobInfo()
	{
		throw new NotSupportedException();
	}

	protected override void Close()
	{
		_database.ReleaseObject(39, _blobHandle);
	}

	protected override void Cancel()
	{
		_database.ReleaseObject(38, _blobHandle);
	}

	private void CreateOrOpen(int op, BlobParameterBuffer bpb)
	{
		try
		{
			_database.XdrStream.Write(op);
			if (bpb != null)
			{
				_database.XdrStream.WriteTyped(1, bpb.ToArray());
			}
			_database.XdrStream.Write(_transaction.Handle);
			_database.XdrStream.Write(_blobId);
			_database.XdrStream.Flush();
			GenericResponse response = _database.ReadGenericResponse();
			_blobId = response.BlobId;
			_blobHandle = response.ObjectHandle;
		}
		catch (IOException ex)
		{
			throw IscException.ForErrorCode(335544726, ex);
		}
	}
}
