using System;

namespace FirebirdSql.Data.Common;

internal sealed class DbField
{
	private short _dataType;

	private short _numericScale;

	private short _subType;

	private short _length;

	private short _nullFlag;

	private string _name;

	private string _relation;

	private string _owner;

	private string _alias;

	private int _charCount;

	private DbValue _dbValue;

	private Charset _charset;

	private ArrayBase _arrayHandle;

	public DbDataType DbDataType => TypeHelper.GetDbDataTypeFromSqlType(SqlType, SubType, NumericScale, Length, Charset);

	public int SqlType => _dataType & -2;

	public short DataType
	{
		get
		{
			return _dataType;
		}
		set
		{
			_dataType = value;
		}
	}

	public short NumericScale
	{
		get
		{
			return _numericScale;
		}
		set
		{
			_numericScale = value;
		}
	}

	public short SubType
	{
		get
		{
			return _subType;
		}
		set
		{
			_subType = value;
			if (IsCharacter())
			{
				byte[] cs = BitConverter.GetBytes(value);
				_charset = Charset.GetCharset(cs[0]);
				if (_charset == null)
				{
					_charset = Charset.DefaultCharset;
				}
			}
		}
	}

	public short Length
	{
		get
		{
			return _length;
		}
		set
		{
			_length = value;
			if (IsCharacter())
			{
				_charCount = _length / _charset.BytesPerCharacter;
			}
		}
	}

	public short NullFlag
	{
		get
		{
			return _nullFlag;
		}
		set
		{
			_nullFlag = value;
		}
	}

	public string Name
	{
		get
		{
			return _name;
		}
		set
		{
			_name = value.Trim();
		}
	}

	public string Relation
	{
		get
		{
			return _relation;
		}
		set
		{
			_relation = value.Trim();
		}
	}

	public string Owner
	{
		get
		{
			return _owner;
		}
		set
		{
			_owner = value.Trim();
		}
	}

	public string Alias
	{
		get
		{
			return _alias;
		}
		set
		{
			_alias = value.Trim();
		}
	}

	public Charset Charset => _charset;

	public int CharCount => _charCount;

	public ArrayBase ArrayHandle
	{
		get
		{
			EnsureArray();
			return _arrayHandle;
		}
		set
		{
			EnsureArray();
			_arrayHandle = value;
		}
	}

	public DbValue DbValue => _dbValue;

	public object Value
	{
		get
		{
			return _dbValue.Value;
		}
		set
		{
			_dbValue.Value = value;
		}
	}

	public DbField()
	{
		_charCount = -1;
		_name = string.Empty;
		_relation = string.Empty;
		_owner = string.Empty;
		_alias = string.Empty;
		_dbValue = new DbValue(this, DBNull.Value);
	}

	public bool IsNumeric()
	{
		if (_dataType == 0)
		{
			return false;
		}
		switch (DbDataType)
		{
		case DbDataType.BigInt:
		case DbDataType.Decimal:
		case DbDataType.Double:
		case DbDataType.Float:
		case DbDataType.Integer:
		case DbDataType.Numeric:
		case DbDataType.SmallInt:
			return true;
		default:
			return false;
		}
	}

	public bool IsDecimal()
	{
		if (_dataType == 0)
		{
			return false;
		}
		DbDataType dbDataType = DbDataType;
		if (dbDataType == DbDataType.Decimal || dbDataType == DbDataType.Numeric)
		{
			return true;
		}
		return false;
	}

	public bool IsLong()
	{
		if (_dataType == 0)
		{
			return false;
		}
		DbDataType dbDataType = DbDataType;
		if (dbDataType == DbDataType.Binary || dbDataType == DbDataType.Text)
		{
			return true;
		}
		return false;
	}

	public bool IsCharacter()
	{
		if (_dataType == 0)
		{
			return false;
		}
		DbDataType dbDataType = DbDataType;
		if (dbDataType == DbDataType.Char || dbDataType == DbDataType.Text || dbDataType == DbDataType.VarChar)
		{
			return true;
		}
		return false;
	}

	public bool IsArray()
	{
		if (_dataType == 0)
		{
			return false;
		}
		if (DbDataType == DbDataType.Array)
		{
			return true;
		}
		return false;
	}

	public bool IsAliased()
	{
		if (!(Name != Alias))
		{
			return false;
		}
		return true;
	}

	public int GetSize()
	{
		if (IsLong())
		{
			return int.MaxValue;
		}
		if (IsCharacter())
		{
			return CharCount;
		}
		return Length;
	}

	public bool AllowDBNull()
	{
		return (DataType & 1) == 1;
	}

	public void SetValue(byte[] buffer)
	{
		if (buffer == null || NullFlag == -1)
		{
			Value = DBNull.Value;
			return;
		}
		switch (SqlType)
		{
		case 448:
		case 452:
		{
			if (DbDataType == DbDataType.Guid)
			{
				Value = new Guid(buffer);
				break;
			}
			if (Charset.IsOctetsCharset)
			{
				Value = buffer;
				break;
			}
			string s = Charset.GetString(buffer, 0, buffer.Length);
			if (Length % Charset.BytesPerCharacter == 0 && s.Length > CharCount)
			{
				s = s.Substring(0, CharCount);
			}
			Value = s;
			break;
		}
		case 500:
			if (_numericScale < 0)
			{
				Value = TypeDecoder.DecodeDecimal(BitConverter.ToInt16(buffer, 0), _numericScale, _dataType);
			}
			else
			{
				Value = BitConverter.ToInt16(buffer, 0);
			}
			break;
		case 496:
			if (NumericScale < 0)
			{
				Value = TypeDecoder.DecodeDecimal(BitConverter.ToInt32(buffer, 0), _numericScale, _dataType);
			}
			else
			{
				Value = BitConverter.ToInt32(buffer, 0);
			}
			break;
		case 482:
			Value = BitConverter.ToSingle(buffer, 0);
			break;
		case 480:
		case 530:
			Value = BitConverter.ToDouble(buffer, 0);
			break;
		case 520:
		case 540:
		case 550:
		case 580:
			if (NumericScale < 0)
			{
				Value = TypeDecoder.DecodeDecimal(BitConverter.ToInt64(buffer, 0), _numericScale, _dataType);
			}
			else
			{
				Value = BitConverter.ToInt64(buffer, 0);
			}
			break;
		case 510:
		{
			DateTime date = TypeDecoder.DecodeDate(BitConverter.ToInt32(buffer, 0));
			TimeSpan time = TypeDecoder.DecodeTime(BitConverter.ToInt32(buffer, 4));
			Value = date.Add(time);
			break;
		}
		case 560:
			Value = TypeDecoder.DecodeTime(BitConverter.ToInt32(buffer, 0));
			break;
		case 570:
			Value = TypeDecoder.DecodeDate(BitConverter.ToInt32(buffer, 0));
			break;
		case 32764:
			Value = TypeDecoder.DecodeBoolean(buffer);
			break;
		default:
			throw TypeHelper.InvalidDataType(SqlType);
		}
	}

	public void FixNull()
	{
		if (NullFlag == -1 && _dbValue.IsDBNull())
		{
			switch (DbDataType)
			{
			case DbDataType.Char:
			case DbDataType.VarChar:
				Value = string.Empty;
				break;
			case DbDataType.Guid:
				Value = Guid.Empty;
				break;
			case DbDataType.SmallInt:
				Value = (short)0;
				break;
			case DbDataType.Integer:
				Value = 0;
				break;
			case DbDataType.Array:
			case DbDataType.BigInt:
			case DbDataType.Binary:
			case DbDataType.Text:
				Value = 0L;
				break;
			case DbDataType.Decimal:
			case DbDataType.Numeric:
				Value = 0m;
				break;
			case DbDataType.Float:
				Value = 0f;
				break;
			case DbDataType.Double:
				Value = 0.0;
				break;
			case DbDataType.Date:
			case DbDataType.TimeStamp:
				Value = new DateTime(621355968000000000L);
				break;
			case DbDataType.Time:
				Value = TimeSpan.Zero;
				break;
			case DbDataType.Boolean:
				Value = false;
				break;
			default:
				throw IscException.ForStrParam($"Unknown sql data type: {DataType}.");
			}
		}
	}

	public Type GetSystemType()
	{
		return TypeHelper.GetTypeFromDbDataType(DbDataType);
	}

	public bool HasDataType()
	{
		return _dataType != 0;
	}

	private void EnsureArray()
	{
		if (!IsArray())
		{
			throw IscException.ForStrParam("Field is not an array type.");
		}
	}
}
