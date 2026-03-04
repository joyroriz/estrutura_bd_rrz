using System;

namespace FirebirdSql.Data.Common;

internal abstract class StatementBase : IDisposable
{
	protected static readonly byte[] DescribePlanInfoItems = new byte[1] { 22 };

	protected static readonly byte[] RowsAffectedInfoItems = new byte[1] { 23 };

	protected static readonly byte[] DescribeInfoAndBindInfoItems = new byte[22]
	{
		4, 7, 9, 11, 12, 14, 13, 16, 17, 19,
		8, 5, 7, 9, 11, 12, 14, 13, 16, 17,
		19, 8
	};

	protected static readonly byte[] StatementTypeInfoItems = new byte[1] { 21 };

	protected EventHandler TransactionUpdate;

	public abstract IDatabase Database { get; }

	public abstract TransactionBase Transaction { get; set; }

	public abstract Descriptor Parameters { get; set; }

	public abstract Descriptor Fields { get; }

	public abstract int RecordsAffected { get; protected set; }

	public abstract bool IsPrepared { get; }

	public abstract DbStatementType StatementType { get; protected set; }

	public abstract StatementState State { get; protected set; }

	public abstract int FetchSize { get; set; }

	public abstract bool ReturnRecordsAffected { get; set; }

	public virtual void Dispose()
	{
	}

	public string GetExecutionPlan()
	{
		int count = 0;
		int bufferSize = 8192;
		byte[] buffer = GetSqlInfo(DescribePlanInfoItems, bufferSize);
		if (buffer[0] == 1)
		{
			return string.Empty;
		}
		while (buffer[0] == 2 && count < 4)
		{
			bufferSize *= 2;
			buffer = GetSqlInfo(DescribePlanInfoItems, bufferSize);
			count++;
		}
		if (count > 3)
		{
			return null;
		}
		int len = buffer[1];
		len += buffer[2] << 8;
		if (len > 0)
		{
			return Database.Charset.GetString(buffer, 4, --len);
		}
		return string.Empty;
	}

	public virtual void Close()
	{
		if ((State != StatementState.Executed && State != StatementState.Error) || (StatementType != DbStatementType.Select && StatementType != DbStatementType.SelectForUpdate && StatementType != DbStatementType.StoredProcedure))
		{
			return;
		}
		if (State == StatementState.Allocated || State == StatementState.Prepared || State == StatementState.Executed)
		{
			try
			{
				Free(1);
			}
			catch
			{
			}
		}
		ClearArrayHandles();
		State = StatementState.Closed;
	}

	public virtual void Release()
	{
		if (Transaction != null && TransactionUpdate != null)
		{
			Transaction.Update -= TransactionUpdate;
			TransactionUpdate = null;
		}
		Free(2);
		ClearArrayHandles();
		State = StatementState.Deallocated;
		StatementType = DbStatementType.None;
	}

	public abstract void Describe();

	public abstract void DescribeParameters();

	public abstract void Prepare(string commandText);

	public abstract void Execute();

	public abstract DbValue[] Fetch();

	public abstract DbValue[] GetOutputParameters();

	public abstract BlobBase CreateBlob();

	public abstract BlobBase CreateBlob(long handle);

	public abstract ArrayBase CreateArray(ArrayDesc descriptor);

	public abstract ArrayBase CreateArray(string tableName, string fieldName);

	public abstract ArrayBase CreateArray(long handle, string tableName, string fieldName);

	protected abstract void TransactionUpdated(object sender, EventArgs e);

	protected abstract byte[] GetSqlInfo(byte[] items, int bufferLength);

	protected abstract void Free(int option);

	protected byte[] GetSqlInfo(byte[] items)
	{
		return GetSqlInfo(items, 8192);
	}

	protected int GetRecordsAffected()
	{
		byte[] buffer = GetSqlInfo(RowsAffectedInfoItems, 34);
		return ProcessRecordsAffectedBuffer(buffer);
	}

	protected int ProcessRecordsAffectedBuffer(byte[] buffer)
	{
		int insertCount = 0;
		int updateCount = 0;
		int deleteCount = 0;
		int pos = 0;
		int length = 0;
		int type = 0;
		while ((type = buffer[pos++]) != 1)
		{
			length = IscHelper.VaxInteger(buffer, pos, 2);
			pos += 2;
			if (type == 23)
			{
				int t;
				while ((t = buffer[pos++]) != 1)
				{
					int i = IscHelper.VaxInteger(buffer, pos, 2);
					pos += 2;
					switch (t)
					{
					case 14:
						insertCount = IscHelper.VaxInteger(buffer, pos, i);
						break;
					case 15:
						updateCount = IscHelper.VaxInteger(buffer, pos, i);
						break;
					case 16:
						deleteCount = IscHelper.VaxInteger(buffer, pos, i);
						break;
					case 13:
						IscHelper.VaxInteger(buffer, pos, i);
						break;
					}
					pos += i;
				}
			}
			else
			{
				pos += length;
			}
		}
		return insertCount + updateCount + deleteCount;
	}

	protected DbStatementType GetStatementType()
	{
		byte[] buffer = GetSqlInfo(StatementTypeInfoItems, 8);
		return ProcessStatementTypeInfoBuffer(buffer);
	}

	protected DbStatementType ProcessStatementTypeInfoBuffer(byte[] buffer)
	{
		DbStatementType stmtType = DbStatementType.None;
		int pos = 0;
		int length = 0;
		int type = 0;
		while ((type = buffer[pos++]) != 1)
		{
			length = IscHelper.VaxInteger(buffer, pos, 2);
			pos += 2;
			if (type == 21)
			{
				stmtType = (DbStatementType)IscHelper.VaxInteger(buffer, pos, length);
				pos += length;
			}
			else
			{
				pos += length;
			}
		}
		return stmtType;
	}

	protected void ClearArrayHandles()
	{
		if (Fields == null || Fields.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < Fields.Count; i++)
		{
			if (Fields[i].IsArray())
			{
				Fields[i].ArrayHandle = null;
			}
		}
	}
}
