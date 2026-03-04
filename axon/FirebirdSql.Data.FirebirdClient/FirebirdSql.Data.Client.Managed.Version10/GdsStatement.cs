using System;
using System.Collections.Generic;
using System.IO;
using FirebirdSql.Data.Common;

namespace FirebirdSql.Data.Client.Managed.Version10;

internal class GdsStatement : StatementBase
{
	protected int _handle;

	private bool _disposed;

	protected GdsDatabase _database;

	private GdsTransaction _transaction;

	protected Descriptor _parameters;

	protected Descriptor _fields;

	protected StatementState _state;

	protected DbStatementType _statementType;

	protected bool _allRowsFetched;

	private Queue<DbValue[]> _rows;

	private Queue<DbValue[]> _outputParams;

	private int _fetchSize;

	private bool _returnRecordsAffected;

	public override IDatabase Database => _database;

	public override TransactionBase Transaction
	{
		get
		{
			return _transaction;
		}
		set
		{
			if (_transaction != value)
			{
				if (TransactionUpdate != null && _transaction != null)
				{
					_transaction.Update -= TransactionUpdate;
					TransactionUpdate = null;
				}
				if (value == null)
				{
					_transaction = null;
					return;
				}
				_transaction = (GdsTransaction)value;
				TransactionUpdate = TransactionUpdated;
				_transaction.Update += TransactionUpdate;
			}
		}
	}

	public override Descriptor Parameters
	{
		get
		{
			return _parameters;
		}
		set
		{
			_parameters = value;
		}
	}

	public override Descriptor Fields => _fields;

	public override int RecordsAffected { get; protected set; }

	public override bool IsPrepared
	{
		get
		{
			if (_state == StatementState.Deallocated || _state == StatementState.Error)
			{
				return false;
			}
			return true;
		}
	}

	public override DbStatementType StatementType
	{
		get
		{
			return _statementType;
		}
		protected set
		{
			_statementType = value;
		}
	}

	public override StatementState State
	{
		get
		{
			return _state;
		}
		protected set
		{
			_state = value;
		}
	}

	public override int FetchSize
	{
		get
		{
			return _fetchSize;
		}
		set
		{
			_fetchSize = value;
		}
	}

	public override bool ReturnRecordsAffected
	{
		get
		{
			return _returnRecordsAffected;
		}
		set
		{
			_returnRecordsAffected = value;
		}
	}

	public GdsStatement(IDatabase db)
		: this(db, null)
	{
	}

	public GdsStatement(IDatabase db, TransactionBase transaction)
	{
		if (!(db is GdsDatabase))
		{
			throw new ArgumentException(string.Format("Specified argument is not of {0} type.", "GdsDatabase"));
		}
		if (transaction != null && !(transaction is GdsTransaction))
		{
			throw new ArgumentException(string.Format("Specified argument is not of {0} type.", "GdsTransaction"));
		}
		_handle = 65535;
		RecordsAffected = -1;
		_fetchSize = 200;
		_rows = new Queue<DbValue[]>();
		_outputParams = new Queue<DbValue[]>();
		_database = (GdsDatabase)db;
		if (transaction != null)
		{
			Transaction = transaction;
		}
	}

	public override void Dispose()
	{
		if (!_disposed)
		{
			_disposed = true;
			Release();
			Clear();
			_rows = null;
			_outputParams = null;
			_database = null;
			_fields = null;
			_parameters = null;
			_transaction = null;
			_allRowsFetched = false;
			_state = StatementState.Deallocated;
			_statementType = DbStatementType.None;
			_handle = 0;
			_fetchSize = 0;
			RecordsAffected = 0;
			base.Dispose();
		}
	}

	public override BlobBase CreateBlob()
	{
		return new GdsBlob(_database, _transaction);
	}

	public override BlobBase CreateBlob(long blobId)
	{
		return new GdsBlob(_database, _transaction, blobId);
	}

	public override ArrayBase CreateArray(ArrayDesc descriptor)
	{
		return new GdsArray(descriptor);
	}

	public override ArrayBase CreateArray(string tableName, string fieldName)
	{
		return new GdsArray(_database, _transaction, tableName, fieldName);
	}

	public override ArrayBase CreateArray(long handle, string tableName, string fieldName)
	{
		return new GdsArray(_database, _transaction, handle, tableName, fieldName);
	}

	public override void Prepare(string commandText)
	{
		ClearAll();
		try
		{
			if (_state == StatementState.Deallocated)
			{
				SendAllocateToBuffer();
				_database.XdrStream.Flush();
				ProcessAllocateResponce(_database.ReadGenericResponse());
			}
			SendPrepareToBuffer(commandText);
			_database.XdrStream.Flush();
			ProcessPrepareResponse(_database.ReadGenericResponse());
			SendInfoSqlToBuffer(StatementBase.StatementTypeInfoItems, 8);
			_database.XdrStream.Flush();
			_statementType = ProcessStatementTypeInfoBuffer(ProcessInfoSqlResponse(_database.ReadGenericResponse()));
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
			_database.XdrStream.Flush();
			if (_statementType == DbStatementType.StoredProcedure)
			{
				ProcessStoredProcedureExecuteResponse(_database.ReadSqlResponse());
			}
			GenericResponse executeResponse = _database.ReadGenericResponse();
			ProcessExecuteResponse(executeResponse);
			if (ReturnRecordsAffected && (StatementType == DbStatementType.Insert || StatementType == DbStatementType.Delete || StatementType == DbStatementType.Update || StatementType == DbStatementType.StoredProcedure))
			{
				SendInfoSqlToBuffer(StatementBase.RowsAffectedInfoItems, 34);
				_database.XdrStream.Flush();
				RecordsAffected = ProcessRecordsAffectedBuffer(ProcessInfoSqlResponse(_database.ReadGenericResponse()));
			}
			_state = StatementState.Executed;
		}
		catch (IOException ex)
		{
			_state = StatementState.Error;
			throw IscException.ForErrorCode(335544726, ex);
		}
	}

	public override DbValue[] Fetch()
	{
		if (_state == StatementState.Deallocated)
		{
			throw new InvalidOperationException("Statement is not correctly created.");
		}
		if (_statementType != DbStatementType.Select && _statementType != DbStatementType.SelectForUpdate)
		{
			return null;
		}
		if (!_allRowsFetched && _rows.Count == 0)
		{
			try
			{
				_database.XdrStream.Write(65);
				_database.XdrStream.Write(_handle);
				_database.XdrStream.WriteBuffer(_fields.ToBlrArray());
				_database.XdrStream.Write(0);
				_database.XdrStream.Write(_fetchSize);
				_database.XdrStream.Flush();
				if (_database.NextOperation() == 66)
				{
					IResponse response = null;
					while (!_allRowsFetched)
					{
						response = _database.ReadResponse();
						if (!(response is FetchResponse))
						{
							break;
						}
						FetchResponse fetchResponse = (FetchResponse)response;
						if (fetchResponse.Count > 0 && fetchResponse.Status == 0)
						{
							_rows.Enqueue(ReadRow());
							continue;
						}
						if (fetchResponse.Status == 100)
						{
							_allRowsFetched = true;
							continue;
						}
						break;
					}
				}
				else
				{
					_database.ReadResponse();
				}
			}
			catch (IOException ex)
			{
				throw IscException.ForErrorCode(335544726, ex);
			}
		}
		if (_rows != null && _rows.Count > 0)
		{
			return _rows.Dequeue();
		}
		_rows.Clear();
		return null;
	}

	public override DbValue[] GetOutputParameters()
	{
		if (_outputParams.Count > 0)
		{
			return _outputParams.Dequeue();
		}
		return null;
	}

	public override void Describe()
	{
	}

	public override void DescribeParameters()
	{
	}

	protected void SendPrepareToBuffer(string commandText)
	{
		_database.XdrStream.Write(68);
		_database.XdrStream.Write(_transaction.Handle);
		_database.XdrStream.Write(_handle);
		_database.XdrStream.Write((int)_database.Dialect);
		_database.XdrStream.Write(commandText);
		_database.XdrStream.WriteBuffer(StatementBase.DescribeInfoAndBindInfoItems, StatementBase.DescribeInfoAndBindInfoItems.Length);
		_database.XdrStream.Write(32768);
	}

	protected void ProcessPrepareResponse(GenericResponse response)
	{
		Descriptor[] descriptors = new Descriptor[2];
		ParseSqlInfo(response.Data, StatementBase.DescribeInfoAndBindInfoItems, ref descriptors);
		_fields = descriptors[0];
		_parameters = descriptors[1];
	}

	protected override byte[] GetSqlInfo(byte[] items, int bufferLength)
	{
		DoInfoSqlPacket(items, bufferLength);
		_database.XdrStream.Flush();
		return ProcessInfoSqlResponse(_database.ReadGenericResponse());
	}

	protected void DoInfoSqlPacket(byte[] items, int bufferLength)
	{
		try
		{
			SendInfoSqlToBuffer(items, bufferLength);
		}
		catch (IOException ex)
		{
			throw IscException.ForErrorCode(335544726, ex);
		}
	}

	protected void SendInfoSqlToBuffer(byte[] items, int bufferLength)
	{
		_database.XdrStream.Write(70);
		_database.XdrStream.Write(_handle);
		_database.XdrStream.Write(0);
		_database.XdrStream.WriteBuffer(items, items.Length);
		_database.XdrStream.Write(bufferLength);
	}

	protected byte[] ProcessInfoSqlResponse(GenericResponse respose)
	{
		return respose.Data;
	}

	protected override void Free(int option)
	{
		if (!FreeNotNeeded(option))
		{
			DoFreePacket(option);
			_database.XdrStream.Flush();
			ProcessFreeResponse(_database.ReadResponse());
		}
	}

	protected bool FreeNotNeeded(int option)
	{
		if (StatementType == DbStatementType.StoredProcedure && option == 1)
		{
			return true;
		}
		return false;
	}

	protected void DoFreePacket(int option)
	{
		try
		{
			SendFreeToBuffer(option);
			if (option == 2)
			{
				_parameters = null;
				_fields = null;
			}
			Clear();
		}
		catch (IOException ex)
		{
			_state = StatementState.Error;
			throw IscException.ForErrorCode(335544726, ex);
		}
	}

	protected void SendFreeToBuffer(int option)
	{
		_database.XdrStream.Write(67);
		_database.XdrStream.Write(_handle);
		_database.XdrStream.Write(option);
	}

	protected void ProcessFreeResponse(IResponse response)
	{
	}

	protected void SendAllocateToBuffer()
	{
		_database.XdrStream.Write(62);
		_database.XdrStream.Write(_database.Handle);
	}

	protected void ProcessAllocateResponce(GenericResponse response)
	{
		_handle = response.ObjectHandle;
		_allRowsFetched = false;
		_state = StatementState.Allocated;
		_statementType = DbStatementType.None;
	}

	protected void SendExecuteToBuffer()
	{
		byte[] descriptor = WriteParameters();
		if (_statementType == DbStatementType.StoredProcedure)
		{
			_database.XdrStream.Write(76);
		}
		else
		{
			_database.XdrStream.Write(63);
		}
		_database.XdrStream.Write(_handle);
		_database.XdrStream.Write(_transaction.Handle);
		if (_parameters != null)
		{
			_database.XdrStream.WriteBuffer(_parameters.ToBlrArray());
			_database.XdrStream.Write(0);
			_database.XdrStream.Write(1);
			_database.XdrStream.Write(descriptor, 0, descriptor.Length);
		}
		else
		{
			_database.XdrStream.WriteBuffer(null);
			_database.XdrStream.Write(0);
			_database.XdrStream.Write(0);
		}
		if (_statementType == DbStatementType.StoredProcedure)
		{
			_database.XdrStream.WriteBuffer((_fields == null) ? null : _fields.ToBlrArray());
			_database.XdrStream.Write(0);
		}
	}

	protected void ProcessExecuteResponse(GenericResponse response)
	{
	}

	protected void ProcessStoredProcedureExecuteResponse(SqlResponse response)
	{
		try
		{
			if (response.Count > 0)
			{
				_outputParams.Enqueue(ReadRow());
			}
		}
		catch (IOException ex)
		{
			throw IscException.ForErrorCode(335544726, ex);
		}
	}

	protected override void TransactionUpdated(object sender, EventArgs e)
	{
		if (Transaction != null && TransactionUpdate != null)
		{
			Transaction.Update -= TransactionUpdate;
		}
		_state = StatementState.Closed;
		TransactionUpdate = null;
		_allRowsFetched = false;
	}

	protected void ParseSqlInfo(byte[] info, byte[] items, ref Descriptor[] rowDescs)
	{
		ParseTruncSqlInfo(info, items, ref rowDescs);
	}

	protected void ParseTruncSqlInfo(byte[] info, byte[] items, ref Descriptor[] rowDescs)
	{
		int currentPosition = 0;
		int currentDescriptorIndex = -1;
		int currentItemIndex = 0;
		while (info[currentPosition] != 1)
		{
			byte item;
			while ((item = info[currentPosition++]) != 8)
			{
				switch (item)
				{
				case 2:
				{
					currentItemIndex--;
					List<byte> newItems = new List<byte>(items.Length);
					int part = 0;
					int chock = 0;
					for (int i = 0; i < items.Length; i++)
					{
						if (items[i] == 8)
						{
							newItems.Insert(chock, 20);
							newItems.Insert(chock + 1, 2);
							short processedItems = (short)((rowDescs[part] != null) ? rowDescs[part].Count : 0);
							newItems.Insert(chock + 2, (byte)((uint)((part == currentDescriptorIndex) ? currentItemIndex : processedItems) & 0xFFu));
							newItems.Insert(chock + 3, (byte)(((part == currentDescriptorIndex) ? currentItemIndex : processedItems) >> 8));
							part++;
							chock = i + 4 + 1;
						}
						newItems.Add(items[i]);
					}
					info = GetSqlInfo(newItems.ToArray(), info.Length);
					currentPosition = 0;
					currentDescriptorIndex = -1;
					break;
				}
				case 4:
				case 5:
				{
					currentDescriptorIndex++;
					if (info[currentPosition] == 2)
					{
						continue;
					}
					currentPosition++;
					int len = IscHelper.VaxInteger(info, currentPosition, 2);
					currentPosition += 2;
					if (rowDescs[currentDescriptorIndex] == null)
					{
						int j = IscHelper.VaxInteger(info, currentPosition, len);
						rowDescs[currentDescriptorIndex] = new Descriptor((short)j);
						if (j == 0)
						{
							currentPosition += len;
							break;
						}
					}
					currentPosition += len;
					continue;
				}
				case 9:
				{
					int len = IscHelper.VaxInteger(info, currentPosition, 2);
					currentPosition += 2;
					currentItemIndex = IscHelper.VaxInteger(info, currentPosition, len);
					currentPosition += len;
					continue;
				}
				case 11:
				{
					int len = IscHelper.VaxInteger(info, currentPosition, 2);
					currentPosition += 2;
					rowDescs[currentDescriptorIndex][currentItemIndex - 1].DataType = (short)IscHelper.VaxInteger(info, currentPosition, len);
					currentPosition += len;
					continue;
				}
				case 12:
				{
					int len = IscHelper.VaxInteger(info, currentPosition, 2);
					currentPosition += 2;
					rowDescs[currentDescriptorIndex][currentItemIndex - 1].SubType = (short)IscHelper.VaxInteger(info, currentPosition, len);
					currentPosition += len;
					continue;
				}
				case 13:
				{
					int len = IscHelper.VaxInteger(info, currentPosition, 2);
					currentPosition += 2;
					rowDescs[currentDescriptorIndex][currentItemIndex - 1].NumericScale = (short)IscHelper.VaxInteger(info, currentPosition, len);
					currentPosition += len;
					continue;
				}
				case 14:
				{
					int len = IscHelper.VaxInteger(info, currentPosition, 2);
					currentPosition += 2;
					rowDescs[currentDescriptorIndex][currentItemIndex - 1].Length = (short)IscHelper.VaxInteger(info, currentPosition, len);
					currentPosition += len;
					continue;
				}
				case 16:
				{
					int len = IscHelper.VaxInteger(info, currentPosition, 2);
					currentPosition += 2;
					rowDescs[currentDescriptorIndex][currentItemIndex - 1].Name = _database.Charset.GetString(info, currentPosition, len);
					currentPosition += len;
					continue;
				}
				case 17:
				{
					int len = IscHelper.VaxInteger(info, currentPosition, 2);
					currentPosition += 2;
					rowDescs[currentDescriptorIndex][currentItemIndex - 1].Relation = _database.Charset.GetString(info, currentPosition, len);
					currentPosition += len;
					continue;
				}
				case 18:
				{
					int len = IscHelper.VaxInteger(info, currentPosition, 2);
					currentPosition += 2;
					rowDescs[currentDescriptorIndex][currentItemIndex - 1].Owner = _database.Charset.GetString(info, currentPosition, len);
					currentPosition += len;
					continue;
				}
				case 19:
				{
					int len = IscHelper.VaxInteger(info, currentPosition, 2);
					currentPosition += 2;
					rowDescs[currentDescriptorIndex][currentItemIndex - 1].Alias = _database.Charset.GetString(info, currentPosition, len);
					currentPosition += len;
					continue;
				}
				default:
					throw IscException.ForErrorCode(335544583);
				}
				break;
			}
		}
	}

	protected void WriteRawParameter(XdrStream xdr, DbField field)
	{
		if (field.DbDataType == DbDataType.Null)
		{
			return;
		}
		field.FixNull();
		switch (field.DbDataType)
		{
		case DbDataType.Char:
		{
			if (field.Charset.IsOctetsCharset)
			{
				xdr.WriteOpaque(field.DbValue.GetBinary(), field.Length);
				break;
			}
			string svalue = field.DbValue.GetString();
			if (field.Length % field.Charset.BytesPerCharacter == 0 && svalue.Length > field.CharCount)
			{
				throw IscException.ForErrorCodes(new int[2] { 335544321, 335544914 });
			}
			xdr.WriteOpaque(field.Charset.GetBytes(svalue), field.Length);
			break;
		}
		case DbDataType.VarChar:
		{
			if (field.Charset.IsOctetsCharset)
			{
				xdr.WriteBuffer(field.DbValue.GetBinary());
				break;
			}
			string svalue2 = field.DbValue.GetString();
			if (field.Length % field.Charset.BytesPerCharacter == 0 && svalue2.Length > field.CharCount)
			{
				throw IscException.ForErrorCodes(new int[2] { 335544321, 335544914 });
			}
			xdr.WriteBuffer(field.Charset.GetBytes(svalue2));
			break;
		}
		case DbDataType.SmallInt:
			xdr.Write(field.DbValue.GetInt16());
			break;
		case DbDataType.Integer:
			xdr.Write(field.DbValue.GetInt32());
			break;
		case DbDataType.Array:
		case DbDataType.BigInt:
		case DbDataType.Binary:
		case DbDataType.Text:
			xdr.Write(field.DbValue.GetInt64());
			break;
		case DbDataType.Decimal:
		case DbDataType.Numeric:
			xdr.Write(field.DbValue.GetDecimal(), field.DataType, field.NumericScale);
			break;
		case DbDataType.Float:
			xdr.Write(field.DbValue.GetFloat());
			break;
		case DbDataType.Guid:
			xdr.WriteOpaque(field.DbValue.GetGuid().ToByteArray());
			break;
		case DbDataType.Double:
			xdr.Write(field.DbValue.GetDouble());
			break;
		case DbDataType.Date:
			xdr.Write(field.DbValue.GetDate());
			break;
		case DbDataType.Time:
			xdr.Write(field.DbValue.GetTime());
			break;
		case DbDataType.TimeStamp:
			xdr.Write(field.DbValue.GetDate());
			xdr.Write(field.DbValue.GetTime());
			break;
		case DbDataType.Boolean:
			xdr.Write(Convert.ToBoolean(field.Value));
			break;
		default:
			throw IscException.ForStrParam($"Unknown SQL data type: {field.DataType}.");
		}
	}

	protected object ReadRawValue(DbField field)
	{
		Charset innerCharset = ((!_database.Charset.IsNoneCharset) ? _database.Charset : field.Charset);
		switch (field.DbDataType)
		{
		case DbDataType.Char:
		{
			if (field.Charset.IsOctetsCharset)
			{
				return _database.XdrStream.ReadOpaque(field.Length);
			}
			string s = _database.XdrStream.ReadString(innerCharset, field.Length);
			if (field.Length % field.Charset.BytesPerCharacter == 0 && s.Length > field.CharCount)
			{
				return s.Substring(0, field.CharCount);
			}
			return s;
		}
		case DbDataType.VarChar:
			if (field.Charset.IsOctetsCharset)
			{
				return _database.XdrStream.ReadBuffer();
			}
			return _database.XdrStream.ReadString(innerCharset);
		case DbDataType.SmallInt:
			return _database.XdrStream.ReadInt16();
		case DbDataType.Integer:
			return _database.XdrStream.ReadInt32();
		case DbDataType.Array:
		case DbDataType.BigInt:
		case DbDataType.Binary:
		case DbDataType.Text:
			return _database.XdrStream.ReadInt64();
		case DbDataType.Decimal:
		case DbDataType.Numeric:
			return _database.XdrStream.ReadDecimal(field.DataType, field.NumericScale);
		case DbDataType.Float:
			return _database.XdrStream.ReadSingle();
		case DbDataType.Guid:
			return _database.XdrStream.ReadGuid(field.Length);
		case DbDataType.Double:
			return _database.XdrStream.ReadDouble();
		case DbDataType.Date:
			return _database.XdrStream.ReadDate();
		case DbDataType.Time:
			return _database.XdrStream.ReadTime();
		case DbDataType.TimeStamp:
			return _database.XdrStream.ReadDateTime();
		case DbDataType.Boolean:
			return _database.XdrStream.ReadBoolean();
		default:
			throw TypeHelper.InvalidDataType((int)field.DbDataType);
		}
	}

	protected void Clear()
	{
		if (_rows != null && _rows.Count > 0)
		{
			_rows.Clear();
		}
		if (_outputParams != null && _outputParams.Count > 0)
		{
			_outputParams.Clear();
		}
		_allRowsFetched = false;
	}

	protected void ClearAll()
	{
		Clear();
		_parameters = null;
		_fields = null;
	}

	protected virtual byte[] WriteParameters()
	{
		if (_parameters == null)
		{
			return null;
		}
		using XdrStream xdr = new XdrStream(_database.Charset);
		for (int i = 0; i < _parameters.Count; i++)
		{
			DbField field = _parameters[i];
			try
			{
				WriteRawParameter(xdr, field);
				xdr.Write(field.NullFlag);
			}
			catch (IOException ex)
			{
				throw IscException.ForErrorCode(335544727, ex);
			}
		}
		return xdr.ToArray();
	}

	protected virtual DbValue[] ReadRow()
	{
		DbValue[] row = new DbValue[_fields.Count];
		try
		{
			for (int i = 0; i < _fields.Count; i++)
			{
				object value = ReadRawValue(_fields[i]);
				int sqlInd = _database.XdrStream.ReadInt32();
				switch (sqlInd)
				{
				case -1:
					row[i] = new DbValue(this, _fields[i], null);
					break;
				case 0:
					row[i] = new DbValue(this, _fields[i], value);
					break;
				default:
					throw IscException.ForStrParam(string.Format("Invalid {0} value: {1}.", "sqlInd", sqlInd));
				}
			}
			return row;
		}
		catch (IOException ex)
		{
			throw IscException.ForErrorCode(335544726, ex);
		}
	}
}
