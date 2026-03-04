using System;
using FirebirdSql.Data.FirebirdClient;

namespace FirebirdSql.Data.Isql;

public class CommandExecutingEventArgs : EventArgs
{
	public FbCommand SqlCommand { get; private set; }

	public SqlStatementType StatementType { get; private set; }

	public CommandExecutingEventArgs(FbCommand sqlCommand, SqlStatementType statementType)
	{
		SqlCommand = sqlCommand;
		StatementType = statementType;
	}
}
