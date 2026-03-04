using System;

namespace FirebirdSql.Data.Common;

internal abstract class TransactionBase : IDisposable
{
	public abstract int Handle { get; }

	public abstract TransactionState State { get; }

	public abstract event EventHandler Update;

	protected void EnsureActiveTransactionState()
	{
		if (State != TransactionState.Active)
		{
			throw IscException.ForTypeErrorCodeIntParamStrParam(1, 335544468, Handle, "no valid");
		}
	}

	public abstract void BeginTransaction(TransactionParameterBuffer tpb);

	public abstract void Commit();

	public abstract void CommitRetaining();

	public abstract void Rollback();

	public abstract void RollbackRetaining();

	public abstract void Prepare();

	public abstract void Prepare(byte[] buffer);

	public virtual void Dispose()
	{
	}
}
