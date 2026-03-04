using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using FirebirdSql.Data.Common;

namespace FirebirdSql.Data.FirebirdClient;

public sealed class FbTransaction : DbTransaction
{
	private FbConnection _connection;

	private TransactionBase _transaction;

	private bool _disposed;

	private bool _isCompleted;

	public new FbConnection Connection
	{
		get
		{
			if (_isCompleted)
			{
				return null;
			}
			return _connection;
		}
	}

	public override IsolationLevel IsolationLevel { get; }

	internal TransactionBase Transaction => _transaction;

	internal bool IsCompleted => _isCompleted;

	protected override DbConnection DbConnection => _connection;

	internal FbTransaction(FbConnection connection)
		: this(connection, IsolationLevel.ReadCommitted)
	{
	}

	internal FbTransaction(FbConnection connection, IsolationLevel il)
	{
		_connection = connection;
		IsolationLevel = il;
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && !_disposed)
		{
			_disposed = true;
			if (_transaction != null && !_isCompleted)
			{
				_transaction.Dispose();
			}
			_connection = null;
			_transaction = null;
			_isCompleted = true;
			base.Dispose(disposing);
		}
	}

	public override void Commit()
	{
		EnsureCompleted();
		try
		{
			_transaction.Commit();
			CompleteTransaction();
		}
		catch (IscException ex)
		{
			throw new FbException(ex.Message, ex);
		}
	}

	public override void Rollback()
	{
		EnsureCompleted();
		try
		{
			_transaction.Rollback();
			CompleteTransaction();
		}
		catch (IscException ex)
		{
			throw new FbException(ex.Message, ex);
		}
	}

	public void Save(string savePointName)
	{
		EnsureSavePointName(savePointName);
		EnsureCompleted();
		try
		{
			using FbCommand command = new FbCommand($"SAVEPOINT {savePointName}", _connection, this);
			command.ExecuteNonQuery();
		}
		catch (IscException ex)
		{
			throw new FbException(ex.Message, ex);
		}
	}

	public void Commit(string savePointName)
	{
		EnsureSavePointName(savePointName);
		EnsureCompleted();
		try
		{
			using FbCommand command = new FbCommand($"RELEASE SAVEPOINT {savePointName}", _connection, this);
			command.ExecuteNonQuery();
		}
		catch (IscException ex)
		{
			throw new FbException(ex.Message, ex);
		}
	}

	public void Rollback(string savePointName)
	{
		EnsureSavePointName(savePointName);
		EnsureCompleted();
		try
		{
			using FbCommand command = new FbCommand($"ROLLBACK WORK TO SAVEPOINT {savePointName}", _connection, this);
			command.ExecuteNonQuery();
		}
		catch (IscException ex)
		{
			throw new FbException(ex.Message, ex);
		}
	}

	public void CommitRetaining()
	{
		EnsureCompleted();
		try
		{
			_transaction.CommitRetaining();
		}
		catch (IscException ex)
		{
			throw new FbException(ex.Message, ex);
		}
	}

	public void RollbackRetaining()
	{
		EnsureCompleted();
		try
		{
			_transaction.RollbackRetaining();
		}
		catch (IscException ex)
		{
			throw new FbException(ex.Message, ex);
		}
	}

	internal void BeginTransaction()
	{
		try
		{
			_transaction = _connection.InnerConnection.Database.BeginTransaction(BuildTpb());
		}
		catch (IscException ex)
		{
			throw new FbException(ex.Message, ex);
		}
	}

	internal void BeginTransaction(FbTransactionOptions options)
	{
		try
		{
			_transaction = _connection.InnerConnection.Database.BeginTransaction(BuildTpb(options));
		}
		catch (IscException ex)
		{
			throw new FbException(ex.Message, ex);
		}
	}

	private void CompleteTransaction()
	{
		_connection?.InnerConnection?.TransactionCompleted();
		_connection = null;
		_transaction.Dispose();
		_transaction = null;
		_isCompleted = true;
	}

	private TransactionParameterBuffer BuildTpb()
	{
		FbTransactionOptions options = new FbTransactionOptions();
		options.WaitTimeout = null;
		options.TransactionBehavior = FbTransactionBehavior.Write;
		options.TransactionBehavior |= FbTransactionBehavior.NoWait;
		switch (IsolationLevel)
		{
		case IsolationLevel.Serializable:
			options.TransactionBehavior |= FbTransactionBehavior.Consistency;
			break;
		case IsolationLevel.RepeatableRead:
		case IsolationLevel.Snapshot:
			options.TransactionBehavior |= FbTransactionBehavior.Concurrency;
			break;
		default:
			options.TransactionBehavior |= FbTransactionBehavior.ReadCommitted;
			options.TransactionBehavior |= FbTransactionBehavior.RecVersion;
			break;
		}
		return BuildTpb(options);
	}

	private void EnsureCompleted()
	{
		if (_isCompleted)
		{
			throw new InvalidOperationException("This transaction has completed and it is no longer usable.");
		}
	}

	private static TransactionParameterBuffer BuildTpb(FbTransactionOptions options)
	{
		TransactionParameterBuffer tpb = new TransactionParameterBuffer();
		tpb.Append(3);
		if ((options.TransactionBehavior & FbTransactionBehavior.Consistency) == FbTransactionBehavior.Consistency)
		{
			tpb.Append(1);
		}
		if ((options.TransactionBehavior & FbTransactionBehavior.Concurrency) == FbTransactionBehavior.Concurrency)
		{
			tpb.Append(2);
		}
		if ((options.TransactionBehavior & FbTransactionBehavior.Wait) == FbTransactionBehavior.Wait)
		{
			tpb.Append(6);
			if (options.WaitTimeoutTPBValue.HasValue)
			{
				tpb.Append(21, options.WaitTimeoutTPBValue.Value);
			}
		}
		if ((options.TransactionBehavior & FbTransactionBehavior.NoWait) == FbTransactionBehavior.NoWait)
		{
			tpb.Append(7);
		}
		if ((options.TransactionBehavior & FbTransactionBehavior.Read) == FbTransactionBehavior.Read)
		{
			tpb.Append(8);
		}
		if ((options.TransactionBehavior & FbTransactionBehavior.Write) == FbTransactionBehavior.Write)
		{
			tpb.Append(9);
		}
		foreach (KeyValuePair<string, FbTransactionBehavior> table in options.LockTables)
		{
			int lockType;
			if ((table.Value & FbTransactionBehavior.LockRead) == FbTransactionBehavior.LockRead)
			{
				lockType = 10;
			}
			else
			{
				if ((table.Value & FbTransactionBehavior.LockWrite) != FbTransactionBehavior.LockWrite)
				{
					throw new ArgumentException("Must specify either LockRead or LockWrite.");
				}
				lockType = 11;
			}
			tpb.Append(lockType, table.Key);
			int? lockBehavior = null;
			if ((table.Value & FbTransactionBehavior.Exclusive) == FbTransactionBehavior.Exclusive)
			{
				lockBehavior = 5;
			}
			else if ((table.Value & FbTransactionBehavior.Protected) == FbTransactionBehavior.Protected)
			{
				lockBehavior = 4;
			}
			else if ((table.Value & FbTransactionBehavior.Shared) == FbTransactionBehavior.Shared)
			{
				lockBehavior = 3;
			}
			if (lockBehavior.HasValue)
			{
				tpb.Append(lockBehavior.Value);
			}
		}
		if ((options.TransactionBehavior & FbTransactionBehavior.ReadCommitted) == FbTransactionBehavior.ReadCommitted)
		{
			tpb.Append(15);
		}
		if ((options.TransactionBehavior & FbTransactionBehavior.Autocommit) == FbTransactionBehavior.Autocommit)
		{
			tpb.Append(16);
		}
		if ((options.TransactionBehavior & FbTransactionBehavior.RecVersion) == FbTransactionBehavior.RecVersion)
		{
			tpb.Append(17);
		}
		if ((options.TransactionBehavior & FbTransactionBehavior.NoRecVersion) == FbTransactionBehavior.NoRecVersion)
		{
			tpb.Append(18);
		}
		if ((options.TransactionBehavior & FbTransactionBehavior.RestartRequests) == FbTransactionBehavior.RestartRequests)
		{
			tpb.Append(19);
		}
		if ((options.TransactionBehavior & FbTransactionBehavior.NoAutoUndo) == FbTransactionBehavior.NoAutoUndo)
		{
			tpb.Append(20);
		}
		return tpb;
	}

	private static void EnsureSavePointName(string savePointName)
	{
		if (string.IsNullOrWhiteSpace(savePointName))
		{
			throw new ArgumentException("No transaction name was be specified.");
		}
	}
}
