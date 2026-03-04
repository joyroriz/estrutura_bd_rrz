using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Linq;
using FirebirdSql.Data.Common;

namespace FirebirdSql.Data.FirebirdClient;

public sealed class FbDataReader : DbDataReader
{
	private const int StartPosition = -1;

	private DataTable _schemaTable;

	private FbCommand _command;

	private FbConnection _connection;

	private DbValue[] _row;

	private Descriptor _fields;

	private CommandBehavior _commandBehavior;

	private bool _eof;

	private bool _isClosed;

	private int _position;

	private int _recordsAffected;

	private Dictionary<string, int> _columnsIndexesOrdinal;

	private Dictionary<string, int> _columnsIndexesOrdinalCI;

	public override object this[int i] => GetValue(i);

	public override object this[string name] => GetValue(GetOrdinal(name));

	public override int Depth
	{
		get
		{
			CheckState();
			return 0;
		}
	}

	public override bool HasRows => _command.IsSelectCommand;

	public override bool IsClosed => _isClosed;

	public override int FieldCount
	{
		get
		{
			CheckState();
			return _fields.Count;
		}
	}

	public override int RecordsAffected => _recordsAffected;

	public override int VisibleFieldCount
	{
		get
		{
			CheckState();
			return _fields.Count;
		}
	}

	internal FbDataReader()
	{
	}

	internal FbDataReader(FbCommand command, FbConnection connection, CommandBehavior commandBehavior)
	{
		_position = -1;
		_command = command;
		_connection = connection;
		_commandBehavior = commandBehavior;
		_fields = _command.GetFieldsDescriptor();
		UpdateRecordsAffected();
	}

	public override void Close()
	{
		Dispose();
	}

	protected override void Dispose(bool disposing)
	{
		if (!disposing || IsClosed)
		{
			return;
		}
		if (_command != null && !_command.IsDisposed)
		{
			if (_command.CommandType == CommandType.StoredProcedure)
			{
				_command.SetOutputParameters();
			}
			if (_command.HasImplicitTransaction)
			{
				_command.CommitImplicitTransaction();
			}
			_command.ActiveReader = null;
		}
		if (_connection != null && IsCommandBehavior(CommandBehavior.CloseConnection))
		{
			_connection.Close();
		}
		_isClosed = true;
		_position = -1;
		_command = null;
		_connection = null;
		_row = null;
		_schemaTable = null;
		_fields = null;
	}

	public override bool Read()
	{
		CheckState();
		bool retValue = false;
		if ((!IsCommandBehavior(CommandBehavior.SingleRow) || _position == -1) && !IsCommandBehavior(CommandBehavior.SchemaOnly))
		{
			_row = _command.Fetch();
			if (_row != null)
			{
				_position++;
				retValue = true;
			}
			else
			{
				_eof = true;
			}
		}
		return retValue;
	}

	public override DataTable GetSchemaTable()
	{
		CheckState();
		if (_schemaTable != null)
		{
			return _schemaTable;
		}
		DataRow schemaRow = null;
		int tableCount = 0;
		string currentTable = string.Empty;
		_schemaTable = GetSchemaTableStructure();
		FbCommand schemaCmd = new FbCommand(GetSchemaCommandText(), _command.Connection, _command.Connection.InnerConnection.ActiveTransaction);
		schemaCmd.Parameters.Add("@TABLE_NAME", FbDbType.Char, 31);
		schemaCmd.Parameters.Add("@COLUMN_NAME", FbDbType.Char, 31);
		schemaCmd.Prepare();
		_schemaTable.BeginLoadData();
		for (int i = 0; i < _fields.Count; i++)
		{
			bool isKeyColumn = false;
			bool isUnique = false;
			bool isReadOnly = false;
			int precision = 0;
			bool isExpression = false;
			schemaCmd.Parameters[0].Value = _fields[i].Relation;
			schemaCmd.Parameters[1].Value = _fields[i].Name;
			using (FbDataReader r = schemaCmd.ExecuteReader())
			{
				if (r.Read())
				{
					isReadOnly = ((IsReadOnly(r) || IsExpression(r)) ? true : false);
					isKeyColumn = r.GetInt32(2) == 1;
					isUnique = r.GetInt32(3) == 1;
					precision = (r.IsDBNull(4) ? (-1) : r.GetInt32(4));
					isExpression = IsExpression(r);
				}
			}
			schemaRow = _schemaTable.NewRow();
			schemaRow["ColumnName"] = GetName(i);
			schemaRow["ColumnOrdinal"] = i;
			schemaRow["ColumnSize"] = _fields[i].GetSize();
			if (_fields[i].IsDecimal())
			{
				schemaRow["NumericPrecision"] = schemaRow["ColumnSize"];
				if (precision > 0)
				{
					schemaRow["NumericPrecision"] = precision;
				}
				schemaRow["NumericScale"] = _fields[i].NumericScale * -1;
			}
			schemaRow["DataType"] = GetFieldType(i);
			schemaRow["ProviderType"] = GetProviderType(i);
			schemaRow["IsLong"] = _fields[i].IsLong();
			schemaRow["AllowDBNull"] = _fields[i].AllowDBNull();
			schemaRow["IsRowVersion"] = false;
			schemaRow["IsAutoIncrement"] = false;
			schemaRow["IsReadOnly"] = isReadOnly;
			schemaRow["IsKey"] = isKeyColumn;
			schemaRow["IsUnique"] = isUnique;
			schemaRow["IsAliased"] = _fields[i].IsAliased();
			schemaRow["IsExpression"] = isExpression;
			schemaRow["BaseSchemaName"] = DBNull.Value;
			schemaRow["BaseCatalogName"] = DBNull.Value;
			schemaRow["BaseTableName"] = _fields[i].Relation;
			schemaRow["BaseColumnName"] = _fields[i].Name;
			_schemaTable.Rows.Add(schemaRow);
			if (!string.IsNullOrEmpty(_fields[i].Relation) && currentTable != _fields[i].Relation)
			{
				tableCount++;
				currentTable = _fields[i].Relation;
			}
			schemaCmd.Close();
		}
		if (tableCount > 1)
		{
			foreach (DataRow row in _schemaTable.Rows)
			{
				row["IsKey"] = false;
				row["IsUnique"] = false;
			}
		}
		_schemaTable.EndLoadData();
		schemaCmd.Dispose();
		return _schemaTable;
	}

	public override int GetOrdinal(string name)
	{
		CheckState();
		return GetColumnIndex(name);
	}

	public override string GetName(int i)
	{
		CheckState();
		CheckIndex(i);
		if (_fields[i].Alias.Length > 0)
		{
			return _fields[i].Alias;
		}
		return _fields[i].Name;
	}

	public override string GetDataTypeName(int i)
	{
		CheckState();
		CheckIndex(i);
		return TypeHelper.GetDataTypeName(_fields[i].DbDataType);
	}

	public override Type GetFieldType(int i)
	{
		CheckState();
		CheckIndex(i);
		return _fields[i].GetSystemType();
	}

	public override Type GetProviderSpecificFieldType(int i)
	{
		return GetFieldType(i);
	}

	public override object GetProviderSpecificValue(int i)
	{
		return GetValue(i);
	}

	public override int GetProviderSpecificValues(object[] values)
	{
		return GetValues(values);
	}

	public override object GetValue(int i)
	{
		if (_command.ExpectedColumnTypes != null)
		{
			Type type = _command.ExpectedColumnTypes.ElementAtOrDefault(i);
			Type nullableUnderlying = Nullable.GetUnderlyingType(type);
			if (nullableUnderlying != null)
			{
				if (IsDBNull(i))
				{
					return null;
				}
				if (nullableUnderlying == typeof(bool))
				{
					return GetBoolean(i);
				}
			}
			if (type == typeof(bool))
			{
				return GetBoolean(i);
			}
		}
		CheckState();
		CheckPosition();
		CheckIndex(i);
		return CheckedGetValue(() => _row[i].Value);
	}

	public override int GetValues(object[] values)
	{
		CheckState();
		CheckPosition();
		int i;
		for (i = 0; i < _fields.Count; i++)
		{
			values[i] = CheckedGetValue(() => GetValue(i));
		}
		return values.Length;
	}

	public override bool GetBoolean(int i)
	{
		CheckPosition();
		CheckIndex(i);
		return CheckedGetValue(() => _row[i].GetBoolean());
	}

	public override byte GetByte(int i)
	{
		CheckPosition();
		CheckIndex(i);
		return CheckedGetValue(() => _row[i].GetByte());
	}

	public override long GetBytes(int i, long dataIndex, byte[] buffer, int bufferIndex, int length)
	{
		CheckPosition();
		CheckIndex(i);
		int bytesRead = 0;
		int realLength = length;
		if (buffer == null)
		{
			if (IsDBNull(i))
			{
				return 0L;
			}
			return CheckedGetValue(() => _row[i].GetBinary()).Length;
		}
		byte[] byteArray = CheckedGetValue(() => _row[i].GetBinary());
		if (length > byteArray.Length - dataIndex)
		{
			realLength = byteArray.Length - (int)dataIndex;
		}
		Array.Copy(byteArray, (int)dataIndex, buffer, bufferIndex, realLength);
		bytesRead = ((byteArray.Length - dataIndex >= length) ? length : (byteArray.Length - (int)dataIndex));
		return bytesRead;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override char GetChar(int i)
	{
		CheckPosition();
		CheckIndex(i);
		return CheckedGetValue(() => _row[i].GetChar());
	}

	public override long GetChars(int i, long dataIndex, char[] buffer, int bufferIndex, int length)
	{
		CheckPosition();
		CheckIndex(i);
		if (buffer == null)
		{
			if (IsDBNull(i))
			{
				return 0L;
			}
			return CheckedGetValue(() => (string)GetValue(i)).ToCharArray().Length;
		}
		char[] charArray = CheckedGetValue(() => (string)GetValue(i)).ToCharArray();
		int charsRead = 0;
		int realLength = length;
		if (length > charArray.Length - dataIndex)
		{
			realLength = charArray.Length - (int)dataIndex;
		}
		Array.Copy(charArray, (int)dataIndex, buffer, bufferIndex, realLength);
		charsRead = ((charArray.Length - dataIndex >= length) ? length : (charArray.Length - (int)dataIndex));
		return charsRead;
	}

	public override Guid GetGuid(int i)
	{
		CheckPosition();
		CheckIndex(i);
		return CheckedGetValue(() => _row[i].GetGuid());
	}

	public override short GetInt16(int i)
	{
		CheckPosition();
		CheckIndex(i);
		return CheckedGetValue(() => _row[i].GetInt16());
	}

	public override int GetInt32(int i)
	{
		CheckPosition();
		CheckIndex(i);
		return CheckedGetValue(() => _row[i].GetInt32());
	}

	public override long GetInt64(int i)
	{
		CheckPosition();
		CheckIndex(i);
		return CheckedGetValue(() => _row[i].GetInt64());
	}

	public override float GetFloat(int i)
	{
		CheckPosition();
		CheckIndex(i);
		return CheckedGetValue(() => _row[i].GetFloat());
	}

	public override double GetDouble(int i)
	{
		CheckPosition();
		CheckIndex(i);
		return CheckedGetValue(() => _row[i].GetDouble());
	}

	public override string GetString(int i)
	{
		CheckPosition();
		CheckIndex(i);
		return CheckedGetValue(() => _row[i].GetString());
	}

	public override decimal GetDecimal(int i)
	{
		CheckPosition();
		CheckIndex(i);
		return CheckedGetValue(() => _row[i].GetDecimal());
	}

	public override DateTime GetDateTime(int i)
	{
		CheckPosition();
		CheckIndex(i);
		return CheckedGetValue(() => _row[i].GetDateTime());
	}

	public override bool IsDBNull(int i)
	{
		CheckPosition();
		CheckIndex(i);
		return _row[i].IsDBNull();
	}

	public override IEnumerator GetEnumerator()
	{
		return new DbEnumerator((IDataReader)this, IsCommandBehavior(CommandBehavior.CloseConnection));
	}

	public override bool NextResult()
	{
		return false;
	}

	private void CheckPosition()
	{
		if (_eof || _position == -1)
		{
			throw new InvalidOperationException("There are no data to read.");
		}
	}

	private void CheckState()
	{
		if (IsClosed)
		{
			throw new InvalidOperationException("Invalid attempt of read when the reader is closed.");
		}
	}

	private void CheckIndex(int i)
	{
		if (i < 0 || i >= FieldCount)
		{
			throw new IndexOutOfRangeException("Could not find specified column in results.");
		}
	}

	private FbDbType GetProviderType(int i)
	{
		return (FbDbType)_fields[i].DbDataType;
	}

	private void UpdateRecordsAffected()
	{
		if (_command != null && !_command.IsDisposed && _command.RecordsAffected != -1)
		{
			_recordsAffected = ((_recordsAffected != -1) ? _recordsAffected : 0);
			_recordsAffected += _command.RecordsAffected;
		}
	}

	private bool IsCommandBehavior(CommandBehavior behavior)
	{
		return _commandBehavior.HasFlag(behavior);
	}

	private void InitializeColumnsIndexes()
	{
		_columnsIndexesOrdinal = new Dictionary<string, int>(_fields.Count, StringComparer.Ordinal);
		_columnsIndexesOrdinalCI = new Dictionary<string, int>(_fields.Count, StringComparer.OrdinalIgnoreCase);
		for (int i = 0; i < _fields.Count; i++)
		{
			string fieldName = _fields[i].Alias;
			if (!_columnsIndexesOrdinal.ContainsKey(fieldName))
			{
				_columnsIndexesOrdinal.Add(fieldName, i);
			}
			if (!_columnsIndexesOrdinalCI.ContainsKey(fieldName))
			{
				_columnsIndexesOrdinalCI.Add(fieldName, i);
			}
		}
	}

	private int GetColumnIndex(string name)
	{
		if (_columnsIndexesOrdinal == null || _columnsIndexesOrdinalCI == null)
		{
			InitializeColumnsIndexes();
		}
		if (!_columnsIndexesOrdinal.TryGetValue(name, out var index) && !_columnsIndexesOrdinalCI.TryGetValue(name, out index))
		{
			throw new IndexOutOfRangeException($"Could not find specified column '{name}' in results.");
		}
		return index;
	}

	private static bool IsReadOnly(FbDataReader r)
	{
		return IsExpression(r);
	}

	public static bool IsExpression(FbDataReader r)
	{
		if (!r.IsDBNull(0) || !r.IsDBNull(1))
		{
			return true;
		}
		return false;
	}

	private static DataTable GetSchemaTableStructure()
	{
		return new DataTable("Schema")
		{
			Columns = 
			{
				{
					"ColumnName",
					Type.GetType("System.String")
				},
				{
					"ColumnOrdinal",
					Type.GetType("System.Int32")
				},
				{
					"ColumnSize",
					Type.GetType("System.Int32")
				},
				{
					"NumericPrecision",
					Type.GetType("System.Int32")
				},
				{
					"NumericScale",
					Type.GetType("System.Int32")
				},
				{
					"DataType",
					Type.GetType("System.Type")
				},
				{
					"ProviderType",
					Type.GetType("System.Int32")
				},
				{
					"IsLong",
					Type.GetType("System.Boolean")
				},
				{
					"AllowDBNull",
					Type.GetType("System.Boolean")
				},
				{
					"IsReadOnly",
					Type.GetType("System.Boolean")
				},
				{
					"IsRowVersion",
					Type.GetType("System.Boolean")
				},
				{
					"IsUnique",
					Type.GetType("System.Boolean")
				},
				{
					"IsKey",
					Type.GetType("System.Boolean")
				},
				{
					"IsAutoIncrement",
					Type.GetType("System.Boolean")
				},
				{
					"IsAliased",
					Type.GetType("System.Boolean")
				},
				{
					"IsExpression",
					Type.GetType("System.Boolean")
				},
				{
					"BaseSchemaName",
					Type.GetType("System.String")
				},
				{
					"BaseCatalogName",
					Type.GetType("System.String")
				},
				{
					"BaseTableName",
					Type.GetType("System.String")
				},
				{
					"BaseColumnName",
					Type.GetType("System.String")
				}
			}
		};
	}

	private static string GetSchemaCommandText()
	{
		return "SELECT\r\n\t\t\t\t\tfld.rdb$computed_blr AS computed_blr,\r\n\t\t\t\t\tfld.rdb$computed_source AS computed_source,\r\n\t\t\t\t\t(SELECT COUNT(*) FROM rdb$relation_constraints rel\r\n\t\t\t\t\t  INNER JOIN rdb$indices idx ON rel.rdb$index_name = idx.rdb$index_name\r\n\t\t\t\t\t  INNER JOIN rdb$index_segments seg ON idx.rdb$index_name = seg.rdb$index_name\r\n\t\t\t\t\tWHERE rel.rdb$constraint_type = 'PRIMARY KEY'\r\n\t\t\t\t\t  AND rel.rdb$relation_name = rfr.rdb$relation_name\r\n\t\t\t\t\t  AND seg.rdb$field_name = rfr.rdb$field_name) AS primary_key,\r\n\t\t\t\t\t(SELECT COUNT(*) FROM rdb$relation_constraints rel\r\n\t\t\t\t\t  INNER JOIN rdb$indices idx ON rel.rdb$index_name = idx.rdb$index_name\r\n\t\t\t\t\t  INNER JOIN rdb$index_segments seg ON idx.rdb$index_name = seg.rdb$index_name\r\n\t\t\t\t\tWHERE rel.rdb$constraint_type = 'UNIQUE'\r\n\t\t\t\t\t  AND rel.rdb$relation_name = rfr.rdb$relation_name\r\n\t\t\t\t\t  AND seg.rdb$field_name = rfr.rdb$field_name) AS unique_key,\r\n\t\t\t\t\tfld.rdb$field_precision AS numeric_precision\r\n\t\t\t\t  FROM rdb$relation_fields rfr\r\n\t\t\t\t\tINNER JOIN rdb$fields fld ON rfr.rdb$field_source = fld.rdb$field_name\r\n\t\t\t\t  WHERE rfr.rdb$relation_name = ?\r\n\t\t\t\t\tAND rfr.rdb$field_name = ?\r\n\t\t\t\t  ORDER BY rfr.rdb$relation_name, rfr.rdb$field_position";
	}

	private static T CheckedGetValue<T>(Func<T> f)
	{
		try
		{
			return f();
		}
		catch (IscException ex)
		{
			throw new FbException(ex.Message, ex);
		}
	}
}
