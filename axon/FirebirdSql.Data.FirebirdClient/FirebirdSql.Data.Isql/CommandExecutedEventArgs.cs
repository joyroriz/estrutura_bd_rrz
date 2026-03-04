using System;
using FirebirdSql.Data.FirebirdClient;

namespace FirebirdSql.Data.Isql;

public class CommandExecutedEventArgs : EventArgs
{
	public FbDataReader DataReader { get; private set; }

	public string CommandText { get; private set; }

	public SqlStatementType StatementType { get; private set; }

	public int RowsAffected { get; private set; }

	public CommandExecutedEventArgs(FbDataReader dataReader, string commandText, SqlStatementType statementType, int rowsAffected)
	{
		DataReader = dataReader;
		CommandText = commandText;
		StatementType = statementType;
		RowsAffected = rowsAffected;
	}
}
