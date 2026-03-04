using System;
using System.IO;
using FirebirdSql.Data.Common;

namespace FirebirdSql.Data.Client.Managed.Version10;

internal sealed class GdsTransaction : TransactionBase
{
	private int _handle;

	private bool _disposed;

	private GdsDatabase _database;

	private TransactionState _state;

	public override int Handle => _handle;

	public override TransactionState State => _state;

	public override event EventHandler Update;

	public GdsTransaction(IDatabase db)
	{
		if (!(db is GdsDatabase))
		{
			throw new ArgumentException(string.Format("Specified argument is not of {0} type.", "GdsDatabase"));
		}
		_database = (GdsDatabase)db;
		_state = TransactionState.NoTransaction;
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
			_database = null;
			_handle = 0;
			_state = TransactionState.NoTransaction;
			base.Dispose();
		}
	}

	public override void BeginTransaction(TransactionParameterBuffer tpb)
	{
		if (_state != 0)
		{
			throw new InvalidOperationException();
		}
		try
		{
			_database.XdrStream.Write(29);
			_database.XdrStream.Write(_database.Handle);
			_database.XdrStream.WriteBuffer(tpb.ToArray());
			_database.XdrStream.Flush();
			GenericResponse response = _database.ReadGenericResponse();
			_database.TransactionCount++;
			_handle = response.ObjectHandle;
			_state = TransactionState.Active;
		}
		catch (IOException ex)
		{
			throw IscException.ForErrorCode(335544726, ex);
		}
	}

	public override void Commit()
	{
		EnsureActiveTransactionState();
		try
		{
			_database.XdrStream.Write(30);
			_database.XdrStream.Write(_handle);
			_database.XdrStream.Flush();
			_database.ReadResponse();
			_database.TransactionCount--;
			Update?.Invoke(this, new EventArgs());
			_state = TransactionState.NoTransaction;
		}
		catch (IOException ex)
		{
			throw IscException.ForErrorCode(335544726, ex);
		}
	}

	public override void Rollback()
	{
		EnsureActiveTransactionState();
		try
		{
			_database.XdrStream.Write(31);
			_database.XdrStream.Write(_handle);
			_database.XdrStream.Flush();
			_database.ReadResponse();
			_database.TransactionCount--;
			Update?.Invoke(this, new EventArgs());
			_state = TransactionState.NoTransaction;
		}
		catch (IOException ex)
		{
			throw IscException.ForErrorCode(335544726, ex);
		}
	}

	public override void CommitRetaining()
	{
		EnsureActiveTransactionState();
		try
		{
			_database.XdrStream.Write(50);
			_database.XdrStream.Write(_handle);
			_database.XdrStream.Flush();
			_database.ReadResponse();
			_state = TransactionState.Active;
		}
		catch (IOException ex)
		{
			throw IscException.ForErrorCode(335544726, ex);
		}
	}

	public override void RollbackRetaining()
	{
		EnsureActiveTransactionState();
		try
		{
			_database.XdrStream.Write(86);
			_database.XdrStream.Write(_handle);
			_database.XdrStream.Flush();
			_database.ReadResponse();
			_state = TransactionState.Active;
		}
		catch (IOException ex)
		{
			throw IscException.ForErrorCode(335544726, ex);
		}
	}

	public override void Prepare()
	{
		EnsureActiveTransactionState();
		try
		{
			_state = TransactionState.NoTransaction;
			_database.XdrStream.Write(32);
			_database.XdrStream.Write(_handle);
			_database.XdrStream.Flush();
			_database.ReadResponse();
			_state = TransactionState.Prepared;
		}
		catch (IOException ex)
		{
			throw IscException.ForErrorCode(335544726, ex);
		}
	}

	public override void Prepare(byte[] buffer)
	{
		EnsureActiveTransactionState();
		try
		{
			_state = TransactionState.NoTransaction;
			_database.XdrStream.Write(51);
			_database.XdrStream.Write(_handle);
			_database.XdrStream.WriteBuffer(buffer, buffer.Length);
			_database.XdrStream.Flush();
			_database.ReadResponse();
			_state = TransactionState.Prepared;
		}
		catch (IOException ex)
		{
			throw IscException.ForErrorCode(335544726, ex);
		}
	}
}
