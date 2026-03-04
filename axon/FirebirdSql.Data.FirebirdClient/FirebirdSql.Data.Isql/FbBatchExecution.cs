using System;
using System.Collections.Generic;
using System.Data;
using FirebirdSql.Data.FirebirdClient;

namespace FirebirdSql.Data.Isql;

public class FbBatchExecution
{
	private FbStatementCollection _statements;

	private FbConnection _sqlConnection;

	private FbTransaction _sqlTransaction;

	private FbConnectionStringBuilder _connectionString;

	private FbCommand _sqlCommand;

	private bool _requiresNewConnection;

	private bool _shouldClose;

	public FbStatementCollection Statements => _statements;

	public event EventHandler<CommandExecutingEventArgs> CommandExecuting;

	public event EventHandler<CommandExecutedEventArgs> CommandExecuted;

	public FbBatchExecution(FbConnection sqlConnection = null)
	{
		_statements = new FbStatementCollection();
		if (sqlConnection == null)
		{
			_sqlConnection = new FbConnection();
			_connectionString = new FbConnectionStringBuilder();
		}
		else
		{
			_sqlConnection = sqlConnection;
			_connectionString = new FbConnectionStringBuilder(sqlConnection.ConnectionString);
		}
	}

	public void AppendSqlStatements(FbScript isqlScript)
	{
		_statements.AddRange(isqlScript.Results);
	}

	public void Execute(bool autoCommit = true)
	{
		FbStatementCollection statements = _statements;
		if (statements == null || statements.Count == 0)
		{
			throw new InvalidOperationException("There are no commands for execution.");
		}
		_shouldClose = false;
		foreach (FbStatement statement in Statements)
		{
			if (statement.StatementType != SqlStatementType.Connect && statement.StatementType != SqlStatementType.CreateDatabase && statement.StatementType != SqlStatementType.Disconnect && statement.StatementType != SqlStatementType.DropDatabase && statement.StatementType != SqlStatementType.SetAutoDDL && statement.StatementType != SqlStatementType.SetDatabase && statement.StatementType != SqlStatementType.SetNames && statement.StatementType != SqlStatementType.SetSQLDialect)
			{
				ProvideCommand();
				_sqlCommand.CommandText = statement.Text;
				if (_sqlTransaction == null && statement.StatementType != SqlStatementType.Commit && statement.StatementType != SqlStatementType.Rollback)
				{
					_sqlTransaction = _sqlConnection.BeginTransaction();
				}
				_sqlCommand.Transaction = _sqlTransaction;
			}
			try
			{
				switch (statement.StatementType)
				{
				case SqlStatementType.AlterCharacterSet:
				case SqlStatementType.AlterDatabase:
				case SqlStatementType.AlterDomain:
				case SqlStatementType.AlterException:
				case SqlStatementType.AlterIndex:
				case SqlStatementType.AlterProcedure:
				case SqlStatementType.AlterRole:
				case SqlStatementType.AlterSequence:
				case SqlStatementType.AlterTable:
				case SqlStatementType.AlterTrigger:
				case SqlStatementType.AlterView:
				case SqlStatementType.CommentOn:
				case SqlStatementType.CreateCollation:
				case SqlStatementType.CreateDomain:
				case SqlStatementType.CreateException:
				case SqlStatementType.CreateGenerator:
				case SqlStatementType.CreateIndex:
				case SqlStatementType.CreateProcedure:
				case SqlStatementType.CreateRole:
				case SqlStatementType.CreateSequence:
				case SqlStatementType.CreateShadow:
				case SqlStatementType.CreateTable:
				case SqlStatementType.CreateTrigger:
				case SqlStatementType.CreateView:
				case SqlStatementType.DeclareCursor:
				case SqlStatementType.DeclareExternalFunction:
				case SqlStatementType.DeclareFilter:
				case SqlStatementType.DeclareStatement:
				case SqlStatementType.DeclareTable:
				case SqlStatementType.Delete:
				case SqlStatementType.DropCollation:
				case SqlStatementType.DropDomain:
				case SqlStatementType.DropException:
				case SqlStatementType.DropExternalFunction:
				case SqlStatementType.DropFilter:
				case SqlStatementType.DropGenerator:
				case SqlStatementType.DropIndex:
				case SqlStatementType.DropProcedure:
				case SqlStatementType.DropSequence:
				case SqlStatementType.DropRole:
				case SqlStatementType.DropShadow:
				case SqlStatementType.DropTable:
				case SqlStatementType.DropTrigger:
				case SqlStatementType.DropView:
				case SqlStatementType.EventInit:
				case SqlStatementType.EventWait:
				case SqlStatementType.Execute:
				case SqlStatementType.ExecuteImmediate:
				case SqlStatementType.ExecuteProcedure:
				case SqlStatementType.Grant:
				case SqlStatementType.Insert:
				case SqlStatementType.InsertCursor:
				case SqlStatementType.Open:
				case SqlStatementType.Prepare:
				case SqlStatementType.RecreateProcedure:
				case SqlStatementType.RecreateTable:
				case SqlStatementType.RecreateTrigger:
				case SqlStatementType.RecreateView:
				case SqlStatementType.Revoke:
				case SqlStatementType.SetGenerator:
				case SqlStatementType.Update:
				case SqlStatementType.Whenever:
				{
					OnCommandExecuting(_sqlCommand, statement.StatementType);
					int rowsAffected = ExecuteCommand(autoCommit);
					_requiresNewConnection = false;
					OnCommandExecuted(null, statement.Text, statement.StatementType, rowsAffected);
					break;
				}
				case SqlStatementType.ExecuteBlock:
				case SqlStatementType.Select:
				{
					ProvideCommand().CommandText = statement.Text;
					OnCommandExecuting(_sqlCommand, statement.StatementType);
					using (FbDataReader dataReader = _sqlCommand.ExecuteReader())
					{
						_requiresNewConnection = false;
						OnCommandExecuted(dataReader, statement.Text, statement.StatementType, -1);
					}
					break;
				}
				case SqlStatementType.Commit:
					OnCommandExecuting(null, statement.StatementType);
					CommitTransaction();
					OnCommandExecuted(null, statement.Text, statement.StatementType, -1);
					break;
				case SqlStatementType.Rollback:
					OnCommandExecuting(null, statement.StatementType);
					RollbackTransaction();
					OnCommandExecuted(null, statement.Text, statement.StatementType, -1);
					break;
				case SqlStatementType.CreateDatabase:
					OnCommandExecuting(null, statement.StatementType);
					CreateDatabase(statement.CleanText);
					_requiresNewConnection = false;
					OnCommandExecuted(null, statement.Text, statement.StatementType, -1);
					break;
				case SqlStatementType.DropDatabase:
					OnCommandExecuting(null, statement.StatementType);
					FbConnection.DropDatabase(_connectionString.ToString());
					_requiresNewConnection = true;
					OnCommandExecuted(null, statement.Text, statement.StatementType, -1);
					break;
				case SqlStatementType.Connect:
					OnCommandExecuting(null, statement.StatementType);
					ConnectToDatabase(statement.CleanText);
					_requiresNewConnection = false;
					OnCommandExecuted(null, statement.Text, statement.StatementType, -1);
					break;
				case SqlStatementType.Disconnect:
					OnCommandExecuting(null, statement.StatementType);
					_sqlConnection.Close();
					FbConnection.ClearPool(_sqlConnection);
					_requiresNewConnection = false;
					OnCommandExecuted(null, statement.Text, statement.StatementType, -1);
					break;
				case SqlStatementType.SetAutoDDL:
					OnCommandExecuting(null, statement.StatementType);
					SetAutoDdl(statement.CleanText, ref autoCommit);
					_requiresNewConnection = false;
					OnCommandExecuted(null, statement.Text, statement.StatementType, -1);
					break;
				case SqlStatementType.SetNames:
					OnCommandExecuting(null, statement.StatementType);
					SetNames(statement.CleanText);
					_requiresNewConnection = true;
					OnCommandExecuted(null, statement.Text, statement.StatementType, -1);
					break;
				case SqlStatementType.SetSQLDialect:
					OnCommandExecuting(null, statement.StatementType);
					SetSqlDialect(statement.CleanText);
					_requiresNewConnection = true;
					OnCommandExecuted(null, statement.Text, statement.StatementType, -1);
					break;
				case SqlStatementType.SetDatabase:
				case SqlStatementType.SetStatistics:
				case SqlStatementType.SetTransaction:
				case SqlStatementType.ShowSQLDialect:
					throw new NotImplementedException();
				case SqlStatementType.Close:
				case SqlStatementType.Describe:
				case SqlStatementType.EndDeclareSection:
				case SqlStatementType.Fetch:
					break;
				}
			}
			catch (Exception ex)
			{
				RollbackTransaction();
				CloseConnection();
				throw new FbException(string.Format("An exception was thrown when executing command: {1}.{0}Batch execution aborted.{0}The returned message was: {2}.", Environment.NewLine, statement.Text, ex.Message), ex);
			}
		}
		CommitTransaction();
		CloseConnection();
	}

	protected void ConnectToDatabase(string connectDbStatement)
	{
		SqlStringParser parser = new SqlStringParser(connectDbStatement);
		parser.Tokens = new string[4] { " ", "\r\n", "\n", "\r" };
		using (IEnumerator<FbStatement> enumerator = parser.Parse().GetEnumerator())
		{
			enumerator.MoveNext();
			if (enumerator.Current.Text.ToUpperInvariant() != "CONNECT")
			{
				throw new ArgumentException("Malformed isql CONNECT statement. Expected keyword CONNECT but something else was found.");
			}
			enumerator.MoveNext();
			_connectionString.Database = enumerator.Current.Text.Replace("'", string.Empty);
			while (enumerator.MoveNext())
			{
				switch (enumerator.Current.Text.ToUpperInvariant())
				{
				case "USER":
					enumerator.MoveNext();
					_connectionString.UserID = enumerator.Current.Text.Replace("'", string.Empty);
					break;
				case "PASSWORD":
					enumerator.MoveNext();
					_connectionString.Password = enumerator.Current.Text.Replace("'", string.Empty);
					break;
				case "CACHE":
					enumerator.MoveNext();
					break;
				case "ROLE":
					enumerator.MoveNext();
					_connectionString.Role = enumerator.Current.Text.Replace("'", string.Empty);
					break;
				default:
					throw new ArgumentException("Unexpected token '" + enumerator.Current.Text + "' on isql CONNECT statement.");
				}
			}
		}
		_requiresNewConnection = true;
		ProvideConnection();
	}

	protected void CreateDatabase(string createDatabaseStatement)
	{
		int pageSize = 0;
		SqlStringParser parser = new SqlStringParser(createDatabaseStatement);
		parser.Tokens = new string[4] { " ", "\r\n", "\n", "\r" };
		using (IEnumerator<FbStatement> enumerator = parser.Parse().GetEnumerator())
		{
			enumerator.MoveNext();
			if (enumerator.Current.Text.ToUpperInvariant() != "CREATE")
			{
				throw new ArgumentException("Malformed isql CREATE statement. Expected keyword CREATE but something else was found.");
			}
			enumerator.MoveNext();
			enumerator.MoveNext();
			_connectionString.Database = enumerator.Current.Text.Replace("'", string.Empty);
			while (enumerator.MoveNext())
			{
				switch (enumerator.Current.Text.ToUpperInvariant())
				{
				case "USER":
					enumerator.MoveNext();
					_connectionString.UserID = enumerator.Current.Text.Replace("'", string.Empty);
					break;
				case "PASSWORD":
					enumerator.MoveNext();
					_connectionString.Password = enumerator.Current.Text.Replace("'", string.Empty);
					break;
				case "PAGE_SIZE":
					enumerator.MoveNext();
					if (enumerator.Current.Text == "=")
					{
						enumerator.MoveNext();
					}
					int.TryParse(enumerator.Current.Text, out pageSize);
					break;
				case "DEFAULT":
					enumerator.MoveNext();
					if (enumerator.Current.Text.ToUpperInvariant() != "CHARACTER")
					{
						throw new ArgumentException("Expected the keyword CHARACTER but something else was found.");
					}
					enumerator.MoveNext();
					if (enumerator.Current.Text.ToUpperInvariant() != "SET")
					{
						throw new ArgumentException("Expected the keyword SET but something else was found.");
					}
					enumerator.MoveNext();
					_connectionString.Charset = enumerator.Current.Text;
					break;
				}
			}
		}
		FbConnection.CreateDatabase(_connectionString.ToString(), pageSize);
		_requiresNewConnection = true;
		ProvideConnection();
	}

	protected void SetAutoDdl(string setAutoDdlStatement, ref bool autoCommit)
	{
		SqlStringParser parser = new SqlStringParser(setAutoDdlStatement);
		parser.Tokens = new string[4] { " ", "\r\n", "\n", "\r" };
		using IEnumerator<FbStatement> enumerator = parser.Parse().GetEnumerator();
		enumerator.MoveNext();
		if (enumerator.Current.Text.ToUpperInvariant() != "SET")
		{
			throw new ArgumentException("Malformed isql SET statement. Expected keyword SET but something else was found.");
		}
		enumerator.MoveNext();
		if (enumerator.MoveNext())
		{
			string onOff = enumerator.Current.Text.ToUpperInvariant();
			if (onOff == "ON")
			{
				autoCommit = true;
				return;
			}
			if (!(onOff == "OFF"))
			{
				throw new ArgumentException("Expected the ON or OFF but something else was found.");
			}
			autoCommit = false;
		}
		else
		{
			autoCommit = !autoCommit;
		}
	}

	protected void SetNames(string setNamesStatement)
	{
		SqlStringParser parser = new SqlStringParser(setNamesStatement);
		parser.Tokens = new string[4] { " ", "\r\n", "\n", "\r" };
		using IEnumerator<FbStatement> enumerator = parser.Parse().GetEnumerator();
		enumerator.MoveNext();
		if (enumerator.Current.Text.ToUpperInvariant() != "SET")
		{
			throw new ArgumentException("Malformed isql SET statement. Expected keyword SET but something else was found.");
		}
		enumerator.MoveNext();
		enumerator.MoveNext();
		_connectionString.Charset = enumerator.Current.Text;
	}

	protected void SetSqlDialect(string setSqlDialectStatement)
	{
		SqlStringParser parser = new SqlStringParser(setSqlDialectStatement);
		parser.Tokens = new string[4] { " ", "\r\n", "\n", "\r" };
		using IEnumerator<FbStatement> enumerator = parser.Parse().GetEnumerator();
		enumerator.MoveNext();
		if (enumerator.Current.Text.ToUpperInvariant() != "SET")
		{
			throw new ArgumentException("Malformed isql SET statement. Expected keyword SET but something else was found.");
		}
		enumerator.MoveNext();
		enumerator.MoveNext();
		enumerator.MoveNext();
		int.TryParse(enumerator.Current.Text, out var dialect);
		_connectionString.Dialect = dialect;
	}

	protected FbCommand ProvideCommand()
	{
		if (_sqlCommand == null)
		{
			_sqlCommand = new FbCommand();
		}
		_sqlCommand.Connection = ProvideConnection();
		return _sqlCommand;
	}

	protected FbConnection ProvideConnection()
	{
		if (_requiresNewConnection)
		{
			if (_sqlConnection != null && _sqlConnection.State != 0)
			{
				CloseConnection();
			}
			_sqlConnection = new FbConnection(_connectionString.ToString());
		}
		if (_sqlConnection.State == ConnectionState.Closed)
		{
			_sqlConnection.Open();
			_shouldClose = true;
		}
		return _sqlConnection;
	}

	protected int ExecuteCommand(bool autoCommit)
	{
		int result = _sqlCommand.ExecuteNonQuery();
		if (autoCommit && _sqlCommand.IsDDLCommand)
		{
			CommitTransaction();
		}
		return result;
	}

	protected void CommitTransaction()
	{
		if (_sqlTransaction != null)
		{
			_sqlTransaction.Commit();
			_sqlTransaction = null;
		}
	}

	protected void RollbackTransaction()
	{
		if (_sqlTransaction != null)
		{
			_sqlTransaction.Rollback();
			_sqlTransaction = null;
		}
	}

	protected void CloseConnection()
	{
		if (_shouldClose)
		{
			_sqlConnection.Close();
		}
	}

	protected void OnCommandExecuting(FbCommand sqlCommand, SqlStatementType statementType)
	{
		this.CommandExecuting?.Invoke(this, new CommandExecutingEventArgs(sqlCommand, statementType));
	}

	protected void OnCommandExecuted(FbDataReader dataReader, string commandText, SqlStatementType statementType, int rowsAffected)
	{
		this.CommandExecuted?.Invoke(this, new CommandExecutedEventArgs(dataReader, commandText, statementType, rowsAffected));
	}
}
