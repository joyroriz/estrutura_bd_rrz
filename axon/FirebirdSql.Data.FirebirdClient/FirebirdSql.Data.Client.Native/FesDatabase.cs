using System;
using System.Collections;
using System.Text;
using FirebirdSql.Data.Client.Native.Handle;
using FirebirdSql.Data.Common;

namespace FirebirdSql.Data.Client.Native;

internal sealed class FesDatabase : IDatabase, IDisposable
{
	private WarningMessageCallback _warningMessage;

	private DatabaseHandle _handle;

	private int _transactionCount;

	private string _serverVersion;

	private Charset _charset;

	private short _packetSize;

	private short _dialect;

	private bool _disposed;

	private IntPtr[] _statusVector;

	private IFbClient _fbClient;

	public WarningMessageCallback WarningMessage
	{
		get
		{
			return _warningMessage;
		}
		set
		{
			_warningMessage = value;
		}
	}

	public int Handle => _handle.DangerousGetHandle().AsInt();

	public DatabaseHandle HandlePtr => _handle;

	public int TransactionCount
	{
		get
		{
			return _transactionCount;
		}
		set
		{
			_transactionCount = value;
		}
	}

	public string ServerVersion => _serverVersion;

	public Charset Charset
	{
		get
		{
			return _charset;
		}
		set
		{
			_charset = value;
		}
	}

	public short PacketSize
	{
		get
		{
			return _packetSize;
		}
		set
		{
			_packetSize = value;
		}
	}

	public short Dialect
	{
		get
		{
			return _dialect;
		}
		set
		{
			_dialect = value;
		}
	}

	public bool HasRemoteEventSupport => false;

	public IFbClient FbClient => _fbClient;

	public FesDatabase(string dllName, Charset charset)
	{
		_fbClient = FbClientFactory.GetFbClient(dllName);
		_handle = new DatabaseHandle();
		_charset = ((charset != null) ? charset : Charset.DefaultCharset);
		_dialect = 3;
		_packetSize = 8192;
		_statusVector = new IntPtr[20];
	}

	public void Dispose()
	{
		if (!_disposed)
		{
			_disposed = true;
			Detach();
			_warningMessage = null;
			_charset = null;
			_serverVersion = null;
			_statusVector = null;
			_transactionCount = 0;
			_dialect = 0;
			_handle.Dispose();
			_packetSize = 0;
		}
	}

	public void CreateDatabase(DatabaseParameterBuffer dpb, string dataSource, int port, string database)
	{
		byte[] databaseBuffer = Encoding.UTF8.GetBytes(database);
		ClearStatusVector();
		_fbClient.isc_create_database(_statusVector, (short)databaseBuffer.Length, databaseBuffer, ref _handle, dpb.Length, dpb.ToArray(), 0);
		ProcessStatusVector(_statusVector);
		Detach();
	}

	public void DropDatabase()
	{
		ClearStatusVector();
		_fbClient.isc_drop_database(_statusVector, ref _handle);
		_handle.Dispose();
		ProcessStatusVector(_statusVector);
	}

	public void CloseEventManager()
	{
		throw new NotSupportedException();
	}

	public RemoteEvent CreateEvent()
	{
		throw new NotSupportedException();
	}

	public void QueueEvents(RemoteEvent events)
	{
		throw new NotSupportedException();
	}

	public void CancelEvents(RemoteEvent events)
	{
		throw new NotSupportedException();
	}

	public void Attach(DatabaseParameterBuffer dpb, string dataSource, int port, string database)
	{
		byte[] databaseBuffer = Encoding.UTF8.GetBytes(database);
		ClearStatusVector();
		_fbClient.isc_attach_database(_statusVector, (short)databaseBuffer.Length, databaseBuffer, ref _handle, dpb.Length, dpb.ToArray());
		ProcessStatusVector(_statusVector);
		_serverVersion = GetServerVersion();
	}

	public void AttachWithTrustedAuth(DatabaseParameterBuffer dpb, string dataSource, int port, string database)
	{
		throw new NotSupportedException("Trusted Auth isn't supported on Embedded Firebird.");
	}

	public void Detach()
	{
		if (TransactionCount > 0)
		{
			throw IscException.ForErrorCodeIntParam(335544357, TransactionCount);
		}
		ClearStatusVector();
		_fbClient.isc_detach_database(_statusVector, ref _handle);
		ProcessStatusVector(_statusVector);
	}

	public TransactionBase BeginTransaction(TransactionParameterBuffer tpb)
	{
		FesTransaction fesTransaction = new FesTransaction(this);
		fesTransaction.BeginTransaction(tpb);
		return fesTransaction;
	}

	public void CancelOperation(int kind)
	{
		IntPtr[] localStatusVector = new IntPtr[20];
		_fbClient.fb_cancel_operation(localStatusVector, ref _handle, kind);
		ProcessStatusVector(localStatusVector);
	}

	public StatementBase CreateStatement()
	{
		return new FesStatement(this);
	}

	public StatementBase CreateStatement(TransactionBase transaction)
	{
		return new FesStatement(this, transaction as FesTransaction);
	}

	public string GetServerVersion()
	{
		byte[] items = new byte[2] { 103, 1 };
		return GetDatabaseInfo(items, 128)[0].ToString();
	}

	public ArrayList GetDatabaseInfo(byte[] items)
	{
		return GetDatabaseInfo(items, 8192);
	}

	public ArrayList GetDatabaseInfo(byte[] items, int bufferLength)
	{
		byte[] buffer = new byte[bufferLength];
		DatabaseInfo(items, buffer, buffer.Length);
		return IscHelper.ParseDatabaseInfo(buffer);
	}

	internal void ProcessStatusVector(IntPtr[] statusVector)
	{
		IscException ex = FesConnection.ParseStatusVector(statusVector, _charset);
		if (ex != null)
		{
			if (!ex.IsWarning)
			{
				throw ex;
			}
			_warningMessage?.Invoke(ex);
		}
	}

	private void ClearStatusVector()
	{
		Array.Clear(_statusVector, 0, _statusVector.Length);
	}

	private void DatabaseInfo(byte[] items, byte[] buffer, int bufferLength)
	{
		ClearStatusVector();
		_fbClient.isc_database_info(_statusVector, ref _handle, (short)items.Length, items, (short)bufferLength, buffer);
		ProcessStatusVector(_statusVector);
	}
}
