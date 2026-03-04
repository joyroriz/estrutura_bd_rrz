using System;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Transactions;
using FirebirdSql.Data.Common;

namespace FirebirdSql.Data.FirebirdClient;

[DefaultEvent("InfoMessage")]
public sealed class FbConnection : DbConnection, ICloneable
{
	private FbConnectionInternal _innerConnection;

	private ConnectionState _state;

	private FbConnectionString _options;

	private bool _disposed;

	private string _connectionString;

	[Category("Data")]
	[SettingsBindable(true)]
	[RefreshProperties(RefreshProperties.All)]
	[DefaultValue("")]
	public override string ConnectionString
	{
		get
		{
			return _connectionString;
		}
		set
		{
			if (_state == ConnectionState.Closed)
			{
				if (value == null)
				{
					value = string.Empty;
				}
				_options.Load(value);
				_options.Validate();
				_connectionString = value;
			}
		}
	}

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public override int ConnectionTimeout => _options.ConnectionTimeout;

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public override string Database => _options.Database;

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public override string DataSource => _options.DataSource;

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public override string ServerVersion
	{
		get
		{
			if (_state == ConnectionState.Closed)
			{
				throw new InvalidOperationException("The connection is closed.");
			}
			if (_innerConnection != null)
			{
				return _innerConnection.Database.ServerVersion;
			}
			return string.Empty;
		}
	}

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public override ConnectionState State => _state;

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public int PacketSize => _options.PacketSize;

	internal FbConnectionInternal InnerConnection => _innerConnection;

	internal FbConnectionString ConnectionOptions => _options;

	internal bool IsClosed => _state == ConnectionState.Closed;

	protected override DbProviderFactory DbProviderFactory => FirebirdClientFactory.Instance;

	public override event StateChangeEventHandler StateChange;

	public event EventHandler<FbInfoMessageEventArgs> InfoMessage;

	public static void ClearAllPools()
	{
		FbConnectionPoolManager.Instance.ClearAllPools();
	}

	public static void ClearPool(FbConnection connection)
	{
		if (connection == null)
		{
			throw new ArgumentNullException("connection");
		}
		FbConnectionPoolManager.Instance.ClearPool(connection._options);
	}

	public static void CreateDatabase(string connectionString, bool overwrite)
	{
		CreateDatabaseImpl(connectionString, 4096, forcedWrites: true, overwrite);
	}

	public static void CreateDatabase(string connectionString, int pageSize = 4096, bool forcedWrites = true, bool overwrite = false)
	{
		CreateDatabaseImpl(connectionString, pageSize, forcedWrites, overwrite);
	}

	private static void CreateDatabaseImpl(string connectionString, int pageSize = 4096, bool forcedWrites = true, bool overwrite = false)
	{
		FbConnectionString options = new FbConnectionString(connectionString);
		options.Validate();
		try
		{
			DatabaseParameterBuffer dpb = new DatabaseParameterBuffer();
			dpb.Append(1);
			dpb.Append(58, new byte[4] { 120, 10, 0, 0 });
			dpb.Append(63, new byte[4] { options.Dialect, 0, 0, 0 });
			if (!string.IsNullOrEmpty(options.UserID))
			{
				dpb.Append(28, options.UserID);
			}
			if (options.Charset.Length > 0)
			{
				Charset charset = Charset.GetCharset(options.Charset);
				if (charset == null)
				{
					throw new ArgumentException("Character set is not valid.");
				}
				dpb.Append(68, charset.Name);
			}
			dpb.Append(24, (short)(forcedWrites ? 1 : 0));
			dpb.Append(54, overwrite ? 1 : 0);
			if (pageSize > 0)
			{
				dpb.Append(4, pageSize);
			}
			using FbConnectionInternal db = new FbConnectionInternal(options);
			db.CreateDatabase(dpb);
		}
		catch (IscException ex)
		{
			throw new FbException(ex.Message, ex);
		}
	}

	public static void DropDatabase(string connectionString)
	{
		FbConnectionString options = new FbConnectionString(connectionString);
		options.Validate();
		try
		{
			using FbConnectionInternal db = new FbConnectionInternal(options);
			db.DropDatabase();
		}
		catch (IscException ex)
		{
			throw new FbException(ex.Message, ex);
		}
	}

	public FbConnection()
		: this(null)
	{
	}

	public FbConnection(string connectionString)
	{
		_options = new FbConnectionString();
		_state = ConnectionState.Closed;
		_connectionString = string.Empty;
		if (!string.IsNullOrEmpty(connectionString))
		{
			ConnectionString = connectionString;
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && !_disposed)
		{
			_disposed = true;
			Close();
			_innerConnection = null;
			_options = null;
			_connectionString = null;
			base.Dispose(disposing);
		}
	}

	object ICloneable.Clone()
	{
		return new FbConnection(ConnectionString);
	}

	public new FbTransaction BeginTransaction()
	{
		return BeginTransaction(System.Data.IsolationLevel.ReadCommitted, null);
	}

	public new FbTransaction BeginTransaction(System.Data.IsolationLevel level)
	{
		return BeginTransaction(level, null);
	}

	public FbTransaction BeginTransaction(string transactionName)
	{
		return BeginTransaction(System.Data.IsolationLevel.ReadCommitted, transactionName);
	}

	public FbTransaction BeginTransaction(System.Data.IsolationLevel level, string transactionName)
	{
		CheckClosed();
		return _innerConnection.BeginTransaction(level, transactionName);
	}

	public FbTransaction BeginTransaction(FbTransactionOptions options)
	{
		return BeginTransaction(options, null);
	}

	public FbTransaction BeginTransaction(FbTransactionOptions options, string transactionName)
	{
		CheckClosed();
		return _innerConnection.BeginTransaction(options, transactionName);
	}

	public override void EnlistTransaction(Transaction transaction)
	{
		CheckClosed();
		_innerConnection.EnlistTransaction(transaction);
	}

	protected override DbCommand CreateDbCommand()
	{
		return new FbCommand(null, this);
	}

	protected override DbTransaction BeginDbTransaction(System.Data.IsolationLevel isolationLevel)
	{
		return BeginTransaction(isolationLevel);
	}

	public override DataTable GetSchema()
	{
		return GetSchema("MetaDataCollections");
	}

	public override DataTable GetSchema(string collectionName)
	{
		return GetSchema(collectionName, null);
	}

	public override DataTable GetSchema(string collectionName, string[] restrictions)
	{
		CheckClosed();
		return _innerConnection.GetSchema(collectionName, restrictions);
	}

	public new FbCommand CreateCommand()
	{
		return (FbCommand)CreateDbCommand();
	}

	public override void ChangeDatabase(string db)
	{
		CheckClosed();
		if (string.IsNullOrEmpty(db))
		{
			throw new InvalidOperationException("Database name is not valid.");
		}
		string cs = _connectionString;
		try
		{
			FbConnectionStringBuilder csb = new FbConnectionStringBuilder(_connectionString);
			Close();
			csb.Database = db;
			ConnectionString = csb.ToString();
			Open();
		}
		catch (IscException ex)
		{
			ConnectionString = cs;
			throw new FbException(ex.Message, ex);
		}
	}

	public override void Open()
	{
		if (string.IsNullOrEmpty(_connectionString))
		{
			throw new InvalidOperationException("Connection String is not initialized.");
		}
		if (!IsClosed && _state != ConnectionState.Connecting)
		{
			throw new InvalidOperationException("Connection already Open.");
		}
		if (_options.Enlist && Transaction.Current == null)
		{
			throw new InvalidOperationException("There is no active TransactionScope to enlist transactions.");
		}
		try
		{
			OnStateChange(_state, ConnectionState.Connecting);
			if (_options.Pooling)
			{
				_innerConnection = FbConnectionPoolManager.Instance.Get(_options, this);
			}
			else
			{
				_innerConnection = new FbConnectionInternal(_options);
				_innerConnection.SetOwningConnection(this);
				_innerConnection.Connect();
			}
			try
			{
				_innerConnection.EnlistTransaction(Transaction.Current);
			}
			catch
			{
				_innerConnection.DisposeTransaction();
				if (_options.Pooling)
				{
					FbConnectionPoolManager.Instance.Release(_innerConnection);
				}
				else
				{
					_innerConnection.Dispose();
					_innerConnection = null;
				}
				throw;
			}
			_innerConnection.Database.WarningMessage = OnWarningMessage;
			OnStateChange(_state, ConnectionState.Open);
		}
		catch (IscException ex)
		{
			OnStateChange(_state, ConnectionState.Closed);
			throw new FbException(ex.Message, ex);
		}
		catch
		{
			OnStateChange(_state, ConnectionState.Closed);
			throw;
		}
	}

	public override void Close()
	{
		if (IsClosed || _innerConnection == null)
		{
			return;
		}
		try
		{
			_innerConnection.CloseEventManager();
			if (_innerConnection.Database != null)
			{
				_innerConnection.Database.WarningMessage = null;
			}
			_innerConnection.DisposeTransaction();
			_innerConnection.ReleasePreparedCommands();
			if (_options.Pooling)
			{
				if (_innerConnection.CancelDisabled)
				{
					_innerConnection.EnableCancel();
				}
				FbConnectionPoolManager.Instance.Release(_innerConnection);
			}
			else
			{
				if (!_innerConnection.IsEnlisted)
				{
					_innerConnection.Dispose();
				}
				_innerConnection = null;
			}
		}
		catch
		{
		}
		finally
		{
			OnStateChange(_state, ConnectionState.Closed);
		}
	}

	private void CheckClosed()
	{
		if (IsClosed)
		{
			throw new InvalidOperationException("Operation requires an open and available connection.");
		}
	}

	private void OnWarningMessage(IscException warning)
	{
		this.InfoMessage?.Invoke(this, new FbInfoMessageEventArgs(warning));
	}

	private void OnStateChange(ConnectionState originalState, ConnectionState currentState)
	{
		_state = currentState;
		StateChange?.Invoke(this, new StateChangeEventArgs(originalState, currentState));
	}

	public void EnableCancel()
	{
		CheckClosed();
		_innerConnection.EnableCancel();
	}

	public void DisableCancel()
	{
		CheckClosed();
		_innerConnection.DisableCancel();
	}

	internal void CancelCommand()
	{
		CheckClosed();
		_innerConnection.CancelCommand();
	}
}
