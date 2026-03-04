using System;
using System.Transactions;

namespace FirebirdSql.Data.FirebirdClient;

internal sealed class FbEnlistmentNotification : IEnlistmentNotification
{
	private FbConnectionInternal _connection;

	private FbTransaction _transaction;

	private Transaction _systemTransaction;

	public bool IsCompleted => _transaction == null;

	public Transaction SystemTransaction => _systemTransaction;

	public event EventHandler Completed;

	public FbEnlistmentNotification(FbConnectionInternal connection, Transaction systemTransaction)
	{
		_connection = connection;
		_transaction = connection.BeginTransaction(systemTransaction.IsolationLevel);
		_systemTransaction = systemTransaction;
		_systemTransaction.EnlistVolatile(this, EnlistmentOptions.None);
	}

	public void Commit(Enlistment enlistment)
	{
		if (_transaction != null && !_transaction.IsCompleted)
		{
			_transaction.Commit();
			_transaction = null;
			this.Completed?.Invoke(this, new EventArgs());
			if (_connection != null && !_connection.Options.Pooling && (_connection.OwningConnection == null || _connection.OwningConnection.IsClosed))
			{
				_connection.Disconnect();
			}
			_connection = null;
			_systemTransaction = null;
			enlistment.Done();
		}
	}

	public void InDoubt(Enlistment enlistment)
	{
		throw new NotSupportedException("In Doubt transactions are not supported");
	}

	public void Prepare(PreparingEnlistment preparingEnlistment)
	{
		preparingEnlistment.Prepared();
	}

	public void Rollback(Enlistment enlistment)
	{
		if (_transaction != null && !_transaction.IsCompleted)
		{
			_transaction.Rollback();
			_transaction = null;
			this.Completed?.Invoke(this, new EventArgs());
			if (_connection != null && !_connection.Options.Pooling && (_connection.OwningConnection == null || _connection.OwningConnection.IsClosed))
			{
				_connection.Disconnect();
			}
			_connection = null;
			_systemTransaction = null;
			enlistment.Done();
		}
	}
}
