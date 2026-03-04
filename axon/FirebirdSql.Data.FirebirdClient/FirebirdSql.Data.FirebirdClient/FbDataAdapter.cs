using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Text;
using FirebirdSql.Data.Common;

namespace FirebirdSql.Data.FirebirdClient;

[DefaultEvent("RowUpdated")]
public sealed class FbDataAdapter : DbDataAdapter, ICloneable
{
	private static readonly object EventRowUpdated = new object();

	private static readonly object EventRowUpdating = new object();

	private bool _disposed;

	private bool _shouldDisposeSelectCommand;

	[Category("Fill")]
	[DefaultValue(null)]
	public new FbCommand SelectCommand
	{
		get
		{
			return (FbCommand)base.SelectCommand;
		}
		set
		{
			base.SelectCommand = value;
		}
	}

	[Category("Update")]
	[DefaultValue(null)]
	public new FbCommand InsertCommand
	{
		get
		{
			return (FbCommand)base.InsertCommand;
		}
		set
		{
			base.InsertCommand = value;
		}
	}

	[Category("Update")]
	[DefaultValue(null)]
	public new FbCommand UpdateCommand
	{
		get
		{
			return (FbCommand)base.UpdateCommand;
		}
		set
		{
			base.UpdateCommand = value;
		}
	}

	[Category("Update")]
	[DefaultValue(null)]
	public new FbCommand DeleteCommand
	{
		get
		{
			return (FbCommand)base.DeleteCommand;
		}
		set
		{
			base.DeleteCommand = value;
		}
	}

	public event EventHandler<FbRowUpdatedEventArgs> RowUpdated
	{
		add
		{
			base.Events.AddHandler(EventRowUpdated, value);
		}
		remove
		{
			base.Events.RemoveHandler(EventRowUpdated, value);
		}
	}

	public event EventHandler<FbRowUpdatingEventArgs> RowUpdating
	{
		add
		{
			base.Events.AddHandler(EventRowUpdating, value);
		}
		remove
		{
			base.Events.RemoveHandler(EventRowUpdating, value);
		}
	}

	public FbDataAdapter()
	{
	}

	public FbDataAdapter(FbCommand selectCommand)
	{
		SelectCommand = selectCommand;
	}

	public FbDataAdapter(string selectCommandText, string selectConnectionString)
		: this(selectCommandText, new FbConnection(selectConnectionString))
	{
	}

	public FbDataAdapter(string selectCommandText, FbConnection selectConnection)
	{
		SelectCommand = new FbCommand(selectCommandText, selectConnection);
		_shouldDisposeSelectCommand = true;
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && !_disposed)
		{
			_disposed = true;
			if (_shouldDisposeSelectCommand && SelectCommand != null)
			{
				SelectCommand.Dispose();
				SelectCommand = null;
			}
			base.Dispose(disposing);
		}
	}

	protected override RowUpdatingEventArgs CreateRowUpdatingEvent(DataRow dataRow, IDbCommand command, StatementType statementType, DataTableMapping tableMapping)
	{
		return new FbRowUpdatingEventArgs(dataRow, command, statementType, tableMapping);
	}

	protected override RowUpdatedEventArgs CreateRowUpdatedEvent(DataRow dataRow, IDbCommand command, StatementType statementType, DataTableMapping tableMapping)
	{
		return new FbRowUpdatedEventArgs(dataRow, command, statementType, tableMapping);
	}

	protected override void OnRowUpdating(RowUpdatingEventArgs value)
	{
		EventHandler<FbRowUpdatingEventArgs> handler = null;
		handler = (EventHandler<FbRowUpdatingEventArgs>)base.Events[EventRowUpdating];
		if (handler != null && value is FbRowUpdatingEventArgs && value != null)
		{
			handler(this, (FbRowUpdatingEventArgs)value);
		}
	}

	protected override void OnRowUpdated(RowUpdatedEventArgs value)
	{
		EventHandler<FbRowUpdatedEventArgs> handler = null;
		handler = (EventHandler<FbRowUpdatedEventArgs>)base.Events[EventRowUpdated];
		if (handler != null && value is FbRowUpdatedEventArgs && value != null)
		{
			handler(this, (FbRowUpdatedEventArgs)value);
		}
	}

	protected override int Update(DataRow[] dataRows, DataTableMapping tableMapping)
	{
		int updated = 0;
		IDbCommand command = null;
		StatementType statementType = StatementType.Insert;
		ICollection<IDbConnection> connections = new List<IDbConnection>();
		RowUpdatingEventArgs updatingArgs = null;
		Exception updateException = null;
		foreach (DataRow row in dataRows)
		{
			updateException = null;
			if (row.RowState == DataRowState.Detached || row.RowState == DataRowState.Unchanged)
			{
				continue;
			}
			DataRowState rowState = row.RowState;
			if (rowState <= DataRowState.Added)
			{
				if ((uint)(rowState - 1) <= 1u)
				{
					continue;
				}
				if (rowState == DataRowState.Added)
				{
					command = InsertCommand;
					statementType = StatementType.Insert;
				}
			}
			else
			{
				switch (rowState)
				{
				case DataRowState.Modified:
					command = UpdateCommand;
					statementType = StatementType.Update;
					break;
				case DataRowState.Deleted:
					command = DeleteCommand;
					statementType = StatementType.Delete;
					break;
				}
			}
			try
			{
				updatingArgs = CreateRowUpdatingEvent(row, command, statementType, tableMapping);
				if (command != null && command.Parameters.Count > 0)
				{
					try
					{
						UpdateParameterValues(command, statementType, row, tableMapping);
					}
					catch (Exception ex3)
					{
						Exception ex2 = (updatingArgs.Errors = ex3);
						updatingArgs.Status = UpdateStatus.ErrorsOccurred;
					}
				}
				OnRowUpdating(updatingArgs);
				if (updatingArgs.Status == UpdateStatus.SkipAllRemainingRows)
				{
					break;
				}
				if (updatingArgs.Status == UpdateStatus.ErrorsOccurred)
				{
					if (updatingArgs.Errors == null)
					{
						throw new InvalidOperationException("RowUpdatingEvent: Errors occurred; no additional information is available.");
					}
					throw updatingArgs.Errors;
				}
				if (updatingArgs.Status == UpdateStatus.SkipCurrentRow)
				{
					updated++;
					continue;
				}
				if (updatingArgs.Status == UpdateStatus.Continue)
				{
					if (command != updatingArgs.Command)
					{
						command = updatingArgs.Command;
					}
					if (command == null)
					{
						throw new InvalidOperationException(CreateExceptionMessage(statementType));
					}
					if (command.Connection.State == ConnectionState.Closed)
					{
						command.Connection.Open();
						connections.Add(command.Connection);
					}
					if (command.ExecuteNonQuery() == 0)
					{
						throw new DBConcurrencyException(new DBConcurrencyException().Message, null, new DataRow[1] { row });
					}
					updated++;
					if (statementType == StatementType.Insert)
					{
						row.AcceptChanges();
					}
					if (command.UpdatedRowSource == UpdateRowSource.OutputParameters || command.UpdatedRowSource == UpdateRowSource.Both)
					{
						foreach (IDataParameter parameter in command.Parameters)
						{
							if ((parameter.Direction != ParameterDirection.Output && parameter.Direction != ParameterDirection.ReturnValue && parameter.Direction != ParameterDirection.InputOutput) || string.IsNullOrEmpty(parameter.SourceColumn))
							{
								continue;
							}
							DataColumn column = null;
							DataColumnMapping columnMapping = tableMapping.GetColumnMappingBySchemaAction(parameter.SourceColumn, base.MissingMappingAction);
							if (columnMapping != null)
							{
								column = columnMapping.GetDataColumnBySchemaAction(row.Table, null, base.MissingSchemaAction);
								if (column != null)
								{
									row[column] = parameter.Value;
								}
							}
						}
					}
				}
				goto IL_0285;
			}
			catch (Exception ex)
			{
				row.RowError = ex.Message;
				updateException = ex;
				goto IL_0285;
			}
			IL_0285:
			if (updatingArgs != null && updatingArgs.Status == UpdateStatus.Continue)
			{
				RowUpdatedEventArgs updatedArgs = CreateRowUpdatedEvent(row, command, statementType, tableMapping);
				OnRowUpdated(updatedArgs);
				if (updatedArgs.Status == UpdateStatus.SkipAllRemainingRows)
				{
					break;
				}
				if (updatedArgs.Status == UpdateStatus.ErrorsOccurred)
				{
					if (updatingArgs.Errors == null)
					{
						throw new InvalidOperationException("RowUpdatedEvent: Errors occurred; no additional information available.");
					}
					throw updatedArgs.Errors;
				}
				if (updatedArgs.Status != UpdateStatus.SkipCurrentRow && updatingArgs.Status == UpdateStatus.Continue)
				{
					if (!base.ContinueUpdateOnError && updateException != null)
					{
						CloseConnections(connections);
						throw updateException;
					}
					if (base.AcceptChangesDuringUpdate && !row.HasErrors)
					{
						row.AcceptChanges();
					}
				}
			}
			else if (!base.ContinueUpdateOnError && updateException != null)
			{
				CloseConnections(connections);
				throw updateException;
			}
		}
		CloseConnections(connections);
		return updated;
	}

	private string CreateExceptionMessage(StatementType statementType)
	{
		StringBuilder sb = new StringBuilder();
		sb.Append("Update requires a valid ");
		sb.Append(statementType.ToString());
		sb.Append("Command when passed DataRow collection with ");
		switch (statementType)
		{
		case StatementType.Insert:
			sb.Append("new");
			break;
		case StatementType.Update:
			sb.Append("modified");
			break;
		case StatementType.Delete:
			sb.Append("deleted");
			break;
		}
		sb.Append(" rows.");
		return sb.ToString();
	}

	private void UpdateParameterValues(IDbCommand command, StatementType statementType, DataRow row, DataTableMapping tableMapping)
	{
		foreach (DbParameter parameter in command.Parameters)
		{
			if ((parameter.Direction != ParameterDirection.Input && parameter.Direction != ParameterDirection.InputOutput) || string.IsNullOrEmpty(parameter.SourceColumn))
			{
				continue;
			}
			DataColumn column = null;
			DataColumnMapping columnMapping = tableMapping.GetColumnMappingBySchemaAction(parameter.SourceColumn, base.MissingMappingAction);
			if (columnMapping == null)
			{
				continue;
			}
			column = columnMapping.GetDataColumnBySchemaAction(row.Table, null, base.MissingSchemaAction);
			if (column != null)
			{
				DataRowVersion dataRowVersion = DataRowVersion.Default;
				switch (statementType)
				{
				case StatementType.Insert:
					dataRowVersion = DataRowVersion.Current;
					break;
				case StatementType.Update:
					dataRowVersion = parameter.SourceVersion;
					break;
				case StatementType.Delete:
					dataRowVersion = DataRowVersion.Original;
					break;
				}
				if (parameter.SourceColumnNullMapping)
				{
					parameter.Value = (IsNull(row[column, dataRowVersion]) ? 1 : 0);
				}
				else
				{
					parameter.Value = row[column, dataRowVersion];
				}
			}
		}
	}

	private void CloseConnections(ICollection<IDbConnection> connections)
	{
		foreach (IDbConnection connection in connections)
		{
			connection.Close();
		}
		connections.Clear();
	}

	private bool IsNull(object value)
	{
		return TypeHelper.IsDBNull(value);
	}
}
