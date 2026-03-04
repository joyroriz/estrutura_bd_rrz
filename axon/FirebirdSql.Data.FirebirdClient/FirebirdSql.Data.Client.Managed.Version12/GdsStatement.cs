using System;
using System.IO;
using FirebirdSql.Data.Client.Managed.Version11;
using FirebirdSql.Data.Common;

namespace FirebirdSql.Data.Client.Managed.Version12;

internal class GdsStatement : FirebirdSql.Data.Client.Managed.Version11.GdsStatement
{
	public GdsStatement(IDatabase db)
		: base(db)
	{
	}

	public GdsStatement(IDatabase db, TransactionBase transaction)
		: base(db, transaction)
	{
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
			_database.XdrStream.Flush();
			int numberOfResponses = ((StatementType == DbStatementType.StoredProcedure) ? 1 : 0) + 1;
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
				ProcessExecuteResponse(executeResponse);
			}
			finally
			{
				SafeFinishFetching(ref numberOfResponses);
			}
			if (ReturnRecordsAffected && (StatementType == DbStatementType.Insert || StatementType == DbStatementType.Delete || StatementType == DbStatementType.Update || StatementType == DbStatementType.StoredProcedure || StatementType == DbStatementType.Select))
			{
				SendInfoSqlToBuffer(StatementBase.RowsAffectedInfoItems, 34);
				_database.XdrStream.Flush();
				numberOfResponses = 1;
				try
				{
					numberOfResponses--;
					GenericResponse rowsAffectedResponse = _database.ReadGenericResponse();
					RecordsAffected = ProcessRecordsAffectedBuffer(ProcessInfoSqlResponse(rowsAffectedResponse));
				}
				finally
				{
					SafeFinishFetching(ref numberOfResponses);
				}
			}
			_state = StatementState.Executed;
		}
		catch (IOException ex)
		{
			_state = StatementState.Error;
			throw IscException.ForErrorCode(335544726, ex);
		}
	}
}
