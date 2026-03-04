using System;
using System.IO;
using FirebirdSql.Data.Client.Managed.Version10;
using FirebirdSql.Data.Common;

namespace FirebirdSql.Data.Client.Managed.Version11;

internal class GdsStatement : FirebirdSql.Data.Client.Managed.Version10.GdsStatement
{
	public GdsStatement(IDatabase db)
		: base(db)
	{
	}

	public GdsStatement(IDatabase db, TransactionBase transaction)
		: base(db, transaction)
	{
	}

	public override void Prepare(string commandText)
	{
		ClearAll();
		try
		{
			int numberOfResponses = 0;
			if (_state == StatementState.Deallocated)
			{
				SendAllocateToBuffer();
				numberOfResponses++;
			}
			SendPrepareToBuffer(commandText);
			numberOfResponses++;
			SendInfoSqlToBuffer(StatementBase.StatementTypeInfoItems, 8);
			numberOfResponses++;
			_database.XdrStream.Flush();
			try
			{
				GenericResponse allocateResponse = null;
				if (_state == StatementState.Deallocated)
				{
					numberOfResponses--;
					allocateResponse = _database.ReadGenericResponse();
				}
				numberOfResponses--;
				GenericResponse prepareResponse = _database.ReadGenericResponse();
				_ = prepareResponse.ObjectHandle;
				numberOfResponses--;
				GenericResponse statementTypeResponse = _database.ReadGenericResponse();
				if (allocateResponse != null)
				{
					ProcessAllocateResponce(allocateResponse);
				}
				ProcessPrepareResponse(prepareResponse);
				_statementType = ProcessStatementTypeInfoBuffer(ProcessInfoSqlResponse(statementTypeResponse));
			}
			finally
			{
				SafeFinishFetching(ref numberOfResponses);
			}
			_state = StatementState.Prepared;
		}
		catch (IOException ex)
		{
			if (_state == StatementState.Allocated)
			{
				_state = StatementState.Error;
			}
			throw IscException.ForErrorCode(335544726, ex);
		}
	}

	public override void Execute()
	{
		if (_state == StatementState.Deallocated)
		{
			throw new InvalidOperationException("Statement is not correctly created.");
		}
		Clear();
		try
		{
			RecordsAffected = -1;
			SendExecuteToBuffer();
			bool readRowsAffectedResponse = false;
			if (ReturnRecordsAffected && (StatementType == DbStatementType.Insert || StatementType == DbStatementType.Delete || StatementType == DbStatementType.Update || StatementType == DbStatementType.StoredProcedure || StatementType == DbStatementType.Select))
			{
				SendInfoSqlToBuffer(StatementBase.RowsAffectedInfoItems, 34);
				readRowsAffectedResponse = true;
			}
			_database.XdrStream.Flush();
			int numberOfResponses = ((StatementType == DbStatementType.StoredProcedure) ? 1 : 0) + 1 + (readRowsAffectedResponse ? 1 : 0);
			try
			{
				SqlResponse sqlStoredProcedureResponse = null;
				if (StatementType == DbStatementType.StoredProcedure)
				{
					numberOfResponses--;
					sqlStoredProcedureResponse = _database.ReadSqlResponse();
					ProcessStoredProcedureExecuteResponse(sqlStoredProcedureResponse);
				}
				numberOfResponses--;
				GenericResponse executeResponse = _database.ReadGenericResponse();
				GenericResponse rowsAffectedResponse = null;
				if (readRowsAffectedResponse)
				{
					numberOfResponses--;
					rowsAffectedResponse = _database.ReadGenericResponse();
				}
				ProcessExecuteResponse(executeResponse);
				if (readRowsAffectedResponse)
				{
					RecordsAffected = ProcessRecordsAffectedBuffer(ProcessInfoSqlResponse(rowsAffectedResponse));
				}
			}
			finally
			{
				SafeFinishFetching(ref numberOfResponses);
			}
			_state = StatementState.Executed;
		}
		catch (IOException ex)
		{
			_state = StatementState.Error;
			throw IscException.ForErrorCode(335544726, ex);
		}
	}

	protected void SafeFinishFetching(ref int numberOfResponses)
	{
		while (numberOfResponses > 0)
		{
			numberOfResponses--;
			try
			{
				_database.ReadResponse();
			}
			catch (IscException)
			{
			}
		}
	}

	protected override void Free(int option)
	{
		if (!FreeNotNeeded(option))
		{
			DoFreePacket(option);
			(Database as GdsDatabase).DeferredPackets.Enqueue(base.ProcessFreeResponse);
		}
	}
}
