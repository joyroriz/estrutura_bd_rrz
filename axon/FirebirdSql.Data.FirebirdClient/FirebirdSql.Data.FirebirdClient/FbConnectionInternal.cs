using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Transactions;
using FirebirdSql.Data.Common;
using FirebirdSql.Data.Schema;

namespace FirebirdSql.Data.FirebirdClient;

internal class FbConnectionInternal : IDisposable
{
	private IDatabase _db;

	private FbTransaction _activeTransaction;

	private List<WeakReference> _preparedCommands;

	private FbConnectionString _options;

	private FbConnection _owningConnection;

	private bool _disposed;

	private FbEnlistmentNotification _enlistmentNotification;

	public IDatabase Database => _db;

	public bool HasActiveTransaction
	{
		get
		{
			if (_activeTransaction != null)
			{
				return !_activeTransaction.IsCompleted;
			}
			return false;
		}
	}

	public FbTransaction ActiveTransaction => _activeTransaction;

	public FbConnection OwningConnection => _owningConnection;

	public bool IsEnlisted
	{
		get
		{
			if (_enlistmentNotification != null)
			{
				return !_enlistmentNotification.IsCompleted;
			}
			return false;
		}
	}

	public FbConnectionString Options => _options;

	public bool CancelDisabled { get; set; }

	public FbConnectionInternal(FbConnectionString options)
	{
		_preparedCommands = new List<WeakReference>();
		_options = options;
	}

	public void Dispose()
	{
		if (!_disposed)
		{
			_disposed = true;
			Disconnect();
		}
	}

	public void CreateDatabase(DatabaseParameterBuffer dpb)
	{
		ClientFactory.CreateDatabase(_options).CreateDatabase(dpb, _options.DataSource, _options.Port, _options.Database);
	}

	public void DropDatabase()
	{
		IDatabase db = ClientFactory.CreateDatabase(_options);
		db.Attach(BuildDpb(db, _options), _options.DataSource, _options.Port, _options.Database);
		db.DropDatabase();
	}

	public void Connect()
	{
		if (Charset.GetCharset(_options.Charset) == null)
		{
			throw new FbException("Invalid character set specified");
		}
		try
		{
			_db = ClientFactory.CreateDatabase(_options);
			_db.Charset = Charset.GetCharset(_options.Charset);
			_db.Dialect = _options.Dialect;
			_db.PacketSize = _options.PacketSize;
			DatabaseParameterBuffer dpb = BuildDpb(_db, _options);
			if (string.IsNullOrEmpty(_options.UserID) && string.IsNullOrEmpty(_options.Password))
			{
				_db.AttachWithTrustedAuth(dpb, _options.DataSource, _options.Port, _options.Database);
			}
			else
			{
				_db.Attach(dpb, _options.DataSource, _options.Port, _options.Database);
			}
		}
		catch (IscException ex)
		{
			throw new FbException(ex.Message, ex);
		}
	}

	public void Disconnect()
	{
		if (_db == null)
		{
			return;
		}
		try
		{
			_db.Dispose();
		}
		catch
		{
		}
		finally
		{
			_db = null;
			_owningConnection = null;
			_options = null;
		}
	}

	public FbTransaction BeginTransaction(System.Data.IsolationLevel level, string transactionName)
	{
		if (HasActiveTransaction)
		{
			throw new InvalidOperationException("A transaction is currently active. Parallel transactions are not supported.");
		}
		try
		{
			_activeTransaction = new FbTransaction(_owningConnection, level);
			_activeTransaction.BeginTransaction();
			if (transactionName != null)
			{
				_activeTransaction.Save(transactionName);
			}
		}
		catch (IscException ex)
		{
			throw new FbException(ex.Message, ex);
		}
		return _activeTransaction;
	}

	public FbTransaction BeginTransaction(FbTransactionOptions options, string transactionName)
	{
		if (HasActiveTransaction)
		{
			throw new InvalidOperationException("A transaction is currently active. Parallel transactions are not supported.");
		}
		try
		{
			_activeTransaction = new FbTransaction(_owningConnection, System.Data.IsolationLevel.Unspecified);
			_activeTransaction.BeginTransaction(options);
			if (transactionName != null)
			{
				_activeTransaction.Save(transactionName);
			}
		}
		catch (IscException ex)
		{
			throw new FbException(ex.Message, ex);
		}
		return _activeTransaction;
	}

	public void DisposeTransaction()
	{
		if (_activeTransaction != null && !IsEnlisted)
		{
			_activeTransaction.Dispose();
			_activeTransaction = null;
		}
	}

	public void TransactionCompleted()
	{
		for (int i = 0; i < _preparedCommands.Count; i++)
		{
			if (_preparedCommands[i].TryGetTarget<FbCommand>(out var command) && command.Transaction != null)
			{
				command.DisposeReader();
				command.Transaction = null;
			}
		}
	}

	public void EnlistTransaction(Transaction transaction)
	{
		if (_owningConnection != null && _options.Enlist && (_enlistmentNotification == null || !(_enlistmentNotification.SystemTransaction == transaction)))
		{
			if (HasActiveTransaction)
			{
				throw new ArgumentException("Unable to enlist in transaction, a local transaction already exists");
			}
			if (_enlistmentNotification != null)
			{
				throw new ArgumentException("Already enlisted in a transaction");
			}
			_enlistmentNotification = new FbEnlistmentNotification(this, transaction);
			_enlistmentNotification.Completed += EnlistmentCompleted;
		}
	}

	private void EnlistmentCompleted(object sender, EventArgs e)
	{
		_enlistmentNotification = null;
	}

	public FbTransaction BeginTransaction(System.Transactions.IsolationLevel isolationLevel)
	{
		return isolationLevel switch
		{
			System.Transactions.IsolationLevel.Chaos => BeginTransaction(System.Data.IsolationLevel.Chaos, null), 
			System.Transactions.IsolationLevel.ReadUncommitted => BeginTransaction(System.Data.IsolationLevel.ReadUncommitted, null), 
			System.Transactions.IsolationLevel.RepeatableRead => BeginTransaction(System.Data.IsolationLevel.RepeatableRead, null), 
			System.Transactions.IsolationLevel.Serializable => BeginTransaction(System.Data.IsolationLevel.Serializable, null), 
			System.Transactions.IsolationLevel.Snapshot => BeginTransaction(System.Data.IsolationLevel.Snapshot, null), 
			System.Transactions.IsolationLevel.Unspecified => BeginTransaction(System.Data.IsolationLevel.Unspecified, null), 
			_ => BeginTransaction(System.Data.IsolationLevel.ReadCommitted, null), 
		};
	}

	public DataTable GetSchema(string collectionName, string[] restrictions)
	{
		return FbSchemaFactory.GetSchema(_owningConnection, collectionName, restrictions);
	}

	public void AddPreparedCommand(FbCommand command)
	{
		int position = _preparedCommands.Count;
		for (int i = 0; i < _preparedCommands.Count; i++)
		{
			if (!_preparedCommands[i].TryGetTarget<FbCommand>(out var current))
			{
				position = i;
				break;
			}
			if (current == command)
			{
				return;
			}
		}
		_preparedCommands.Insert(position, new WeakReference(command));
	}

	public void RemovePreparedCommand(FbCommand command)
	{
		for (int i = _preparedCommands.Count - 1; i >= 0; i--)
		{
			if (_preparedCommands[i].TryGetTarget<FbCommand>(out var current) && current == command)
			{
				_preparedCommands.RemoveAt(i);
				break;
			}
		}
	}

	public void ReleasePreparedCommands()
	{
		for (int i = 0; i < _preparedCommands.Count; i++)
		{
			if (!_preparedCommands[i].TryGetTarget<FbCommand>(out var current))
			{
				continue;
			}
			try
			{
				current.Release();
			}
			catch (IOException)
			{
			}
			catch (IscException ex)
			{
				if (ex.ErrorCode != 335544726 && ex.ErrorCode != 335544727 && ex.ErrorCode != 335544721)
				{
					throw;
				}
			}
		}
		_preparedCommands.Clear();
	}

	public void CloseEventManager()
	{
		if (_db != null && _db.HasRemoteEventSupport)
		{
			_db.CloseEventManager();
		}
	}

	public bool Verify()
	{
		byte[] items = new byte[1] { 1 };
		try
		{
			_db.GetDatabaseInfo(items, 16);
			return true;
		}
		catch
		{
			return false;
		}
	}

	private DatabaseParameterBuffer BuildDpb(IDatabase db, FbConnectionString options)
	{
		DatabaseParameterBuffer dpb = new DatabaseParameterBuffer();
		dpb.Append(1);
		dpb.Append(58, new byte[4] { 120, 10, 0, 0 });
		dpb.Append(63, new byte[4] { options.Dialect, 0, 0, 0 });
		dpb.Append(48, options.Charset);
		if (options.DbCachePages > 0)
		{
			dpb.Append(5, options.DbCachePages);
		}
		if (!string.IsNullOrEmpty(options.UserID))
		{
			dpb.Append(28, options.UserID);
		}
		if (!string.IsNullOrEmpty(options.Role))
		{
			dpb.Append(60, options.Role);
		}
		dpb.Append(57, options.ConnectionTimeout);
		dpb.Append(71, GetProcessId());
		dpb.Append(74, GetProcessName());
		dpb.Append(80, "5.8.1.0");
		if (options.NoDatabaseTriggers)
		{
			dpb.Append(72, 1);
		}
		if (options.NoGarbageCollect)
		{
			dpb.Append(16, (byte)0);
		}
		return dpb;
	}

	private string GetProcessName()
	{
		return GetHostingPath() ?? GetRealProcessName();
	}

	private string GetHostingPath()
	{
		Assembly assembly;
		try
		{
			assembly = Assembly.Load($"System.Web, Version={Environment.Version.Major}.{Environment.Version.Minor}.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a");
		}
		catch (FileNotFoundException)
		{
			return null;
		}
		catch (FileLoadException)
		{
			return null;
		}
		catch (BadImageFormatException)
		{
			return null;
		}
		return (string)assembly.GetType("System.Web.Hosting.HostingEnvironment").GetProperty("ApplicationPhysicalPath").GetValue(null, null);
	}

	private string GetRealProcessName()
	{
		return Assembly.GetEntryAssembly()?.Location ?? Process.GetCurrentProcess().MainModule.FileName;
	}

	private int GetProcessId()
	{
		Assembly entryAssembly = Assembly.GetEntryAssembly();
		if ((object)entryAssembly != null && !entryAssembly.IsFullyTrusted)
		{
			return -1;
		}
		return Process.GetCurrentProcess().Id;
	}

	public void EnableCancel()
	{
		_db.CancelOperation(2);
		CancelDisabled = false;
	}

	public void DisableCancel()
	{
		_db.CancelOperation(1);
		CancelDisabled = true;
	}

	public void CancelCommand()
	{
		_db.CancelOperation(3);
	}

	public FbConnectionInternal SetOwningConnection(FbConnection owningConnection)
	{
		_owningConnection = owningConnection;
		return this;
	}
}
