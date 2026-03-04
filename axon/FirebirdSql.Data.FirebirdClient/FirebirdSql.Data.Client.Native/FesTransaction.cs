using System;
using System.Runtime.InteropServices;
using FirebirdSql.Data.Client.Native.Handle;
using FirebirdSql.Data.Common;

namespace FirebirdSql.Data.Client.Native;

internal sealed class FesTransaction : TransactionBase
{
	private struct IscTeb
	{
		public IntPtr dbb_ptr;

		public int tpb_len;

		public IntPtr tpb_ptr;
	}

	private TransactionHandle _handle;

	private FesDatabase _db;

	private TransactionState _state;

	private bool _disposed;

	private IntPtr[] _statusVector;

	public override int Handle => _handle.DangerousGetHandle().AsInt();

	public TransactionHandle HandlePtr => _handle;

	public override TransactionState State => _state;

	public override event EventHandler Update;

	public FesTransaction(IDatabase db)
	{
		if (!(db is FesDatabase))
		{
			throw new ArgumentException(string.Format("Specified argument is not of {0} type.", "FesDatabase"));
		}
		_db = (FesDatabase)db;
		_handle = new TransactionHandle();
		_state = TransactionState.NoTransaction;
		_statusVector = new IntPtr[20];
	}

	public override void Dispose()
	{
		if (!_disposed)
		{
			_disposed = true;
			if (_state != 0)
			{
				Rollback();
			}
			_db = null;
			_handle.Dispose();
			_state = TransactionState.NoTransaction;
			_statusVector = null;
			base.Dispose();
		}
	}

	public override void BeginTransaction(TransactionParameterBuffer tpb)
	{
		if (_state != 0)
		{
			throw new InvalidOperationException();
		}
		IscTeb teb = default(IscTeb);
		IntPtr tebData = IntPtr.Zero;
		try
		{
			ClearStatusVector();
			teb.dbb_ptr = Marshal.AllocHGlobal(4);
			Marshal.WriteInt32(teb.dbb_ptr, _db.Handle);
			teb.tpb_len = tpb.Length;
			teb.tpb_ptr = Marshal.AllocHGlobal(tpb.Length);
			Marshal.Copy(tpb.ToArray(), 0, teb.tpb_ptr, tpb.Length);
			tebData = Marshal.AllocHGlobal(Marshal2.SizeOf<IscTeb>());
			Marshal.StructureToPtr((object)teb, tebData, fDeleteOld: true);
			_db.FbClient.isc_start_multiple(_statusVector, ref _handle, 1, tebData);
			_db.ProcessStatusVector(_statusVector);
			_state = TransactionState.Active;
			_db.TransactionCount++;
		}
		catch
		{
			throw;
		}
		finally
		{
			if (teb.dbb_ptr != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(teb.dbb_ptr);
			}
			if (teb.tpb_ptr != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(teb.tpb_ptr);
			}
			if (tebData != IntPtr.Zero)
			{
				Marshal2.DestroyStructure<IscTeb>(tebData);
				Marshal.FreeHGlobal(tebData);
			}
		}
	}

	public override void Commit()
	{
		EnsureActiveTransactionState();
		ClearStatusVector();
		_db.FbClient.isc_commit_transaction(_statusVector, ref _handle);
		_db.ProcessStatusVector(_statusVector);
		_db.TransactionCount--;
		Update?.Invoke(this, new EventArgs());
		_state = TransactionState.NoTransaction;
	}

	public override void Rollback()
	{
		EnsureActiveTransactionState();
		ClearStatusVector();
		_db.FbClient.isc_rollback_transaction(_statusVector, ref _handle);
		_db.ProcessStatusVector(_statusVector);
		_db.TransactionCount--;
		Update?.Invoke(this, new EventArgs());
		_state = TransactionState.NoTransaction;
	}

	public override void CommitRetaining()
	{
		EnsureActiveTransactionState();
		ClearStatusVector();
		_db.FbClient.isc_commit_retaining(_statusVector, ref _handle);
		_db.ProcessStatusVector(_statusVector);
		_state = TransactionState.Active;
	}

	public override void RollbackRetaining()
	{
		EnsureActiveTransactionState();
		ClearStatusVector();
		_db.FbClient.isc_rollback_retaining(_statusVector, ref _handle);
		_db.ProcessStatusVector(_statusVector);
		_state = TransactionState.Active;
	}

	public override void Prepare()
	{
	}

	public override void Prepare(byte[] buffer)
	{
	}

	private void ClearStatusVector()
	{
		Array.Clear(_statusVector, 0, _statusVector.Length);
	}
}
