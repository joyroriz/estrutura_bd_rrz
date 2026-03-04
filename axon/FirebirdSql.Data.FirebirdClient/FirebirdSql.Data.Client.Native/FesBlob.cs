using System;
using System.IO;
using FirebirdSql.Data.Client.Native.Handle;
using FirebirdSql.Data.Common;

namespace FirebirdSql.Data.Client.Native;

internal sealed class FesBlob : BlobBase
{
	private FesDatabase _db;

	private IntPtr[] _statusVector;

	private BlobHandle _blobHandle;

	public override IDatabase Database => _db;

	public override int Handle => _blobHandle.DangerousGetHandle().AsInt();

	public FesBlob(IDatabase db, TransactionBase transaction)
		: this(db, transaction, 0L)
	{
	}

	public FesBlob(IDatabase db, TransactionBase transaction, long blobId)
		: base(db)
	{
		if (!(db is FesDatabase))
		{
			throw new ArgumentException(string.Format("Specified argument is not of {0} type.", "FesDatabase"));
		}
		if (!(transaction is FesTransaction))
		{
			throw new ArgumentException(string.Format("Specified argument is not of {0} type.", "FesTransaction"));
		}
		_db = (FesDatabase)db;
		_transaction = (FesTransaction)transaction;
		_position = 0;
		_blobHandle = new BlobHandle();
		_blobId = blobId;
		_statusVector = new IntPtr[20];
	}

	protected override void Create()
	{
		ClearStatusVector();
		DatabaseHandle dbHandle = _db.HandlePtr;
		TransactionHandle trHandle = ((FesTransaction)_transaction).HandlePtr;
		_db.FbClient.isc_create_blob2(_statusVector, ref dbHandle, ref trHandle, ref _blobHandle, ref _blobId, 0, new byte[0]);
		_db.ProcessStatusVector(_statusVector);
		RblAddValue(8);
	}

	protected override void Open()
	{
		ClearStatusVector();
		DatabaseHandle dbHandle = _db.HandlePtr;
		TransactionHandle trHandle = ((FesTransaction)_transaction).HandlePtr;
		_db.FbClient.isc_open_blob2(_statusVector, ref dbHandle, ref trHandle, ref _blobHandle, ref _blobId, 0, new byte[0]);
		_db.ProcessStatusVector(_statusVector);
	}

	protected override byte[] GetSegment()
	{
		short requested = (short)base.SegmentSize;
		short segmentLength = 0;
		ClearStatusVector();
		using MemoryStream segment = new MemoryStream();
		byte[] tmp = new byte[requested];
		IntPtr status = _db.FbClient.isc_get_segment(_statusVector, ref _blobHandle, ref segmentLength, requested, tmp);
		if (segmentLength > 0)
		{
			segment.Write(tmp, 0, (segmentLength > requested) ? requested : segmentLength);
		}
		RblRemoveValue(2);
		if (_statusVector[1] == new IntPtr(335544367))
		{
			segment.SetLength(0L);
			RblAddValue(4);
		}
		else if (status == IntPtr.Zero || _statusVector[1] == new IntPtr(335544366))
		{
			RblAddValue(2);
		}
		else
		{
			_db.ProcessStatusVector(_statusVector);
		}
		return segment.ToArray();
	}

	protected override void PutSegment(byte[] buffer)
	{
		ClearStatusVector();
		_db.FbClient.isc_put_segment(_statusVector, ref _blobHandle, (short)buffer.Length, buffer);
		_db.ProcessStatusVector(_statusVector);
	}

	protected override void Seek(int position)
	{
		throw new NotSupportedException();
	}

	protected override void GetBlobInfo()
	{
		throw new NotSupportedException();
	}

	protected override void Close()
	{
		ClearStatusVector();
		_db.FbClient.isc_close_blob(_statusVector, ref _blobHandle);
		_db.ProcessStatusVector(_statusVector);
	}

	protected override void Cancel()
	{
		ClearStatusVector();
		_db.FbClient.isc_cancel_blob(_statusVector, ref _blobHandle);
		_db.ProcessStatusVector(_statusVector);
	}

	private void ClearStatusVector()
	{
		Array.Clear(_statusVector, 0, _statusVector.Length);
	}
}
