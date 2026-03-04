using System;
using System.Globalization;

namespace FirebirdSql.Data.Common;

internal sealed class DbValue
{
	private StatementBase _statement;

	private DbField _field;

	private object _value;

	public DbField Field => _field;

	public object Value
	{
		get
		{
			return GetValue();
		}
		set
		{
			_value = value;
		}
	}

	public DbValue(DbField field, object value)
	{
		_field = field;
		_value = value ?? DBNull.Value;
	}

	public DbValue(StatementBase statement, DbField field)
	{
		_statement = statement;
		_field = field;
		_value = field.Value;
	}

	public DbValue(StatementBase statement, DbField field, object value)
	{
		_statement = statement;
		_field = field;
		_value = value ?? DBNull.Value;
	}

	public bool IsDBNull()
	{
		return TypeHelper.IsDBNull(_value);
	}

	public string GetString()
	{
		if (Field.DbDataType == DbDataType.Text && _value is long)
		{
			_value = GetClobData((long)_value);
		}
		if (_value is byte[])
		{
			return Field.Charset.GetString((byte[])_value);
		}
		return _value.ToString();
	}

	public char GetChar()
	{
		return Convert.ToChar(_value, CultureInfo.CurrentCulture);
	}

	public bool GetBoolean()
	{
		return Convert.ToBoolean(_value, CultureInfo.InvariantCulture);
	}

	public byte GetByte()
	{
		return Convert.ToByte(_value, CultureInfo.InvariantCulture);
	}

	public short GetInt16()
	{
		return Convert.ToInt16(_value, CultureInfo.InvariantCulture);
	}

	public int GetInt32()
	{
		return Convert.ToInt32(_value, CultureInfo.InvariantCulture);
	}

	public long GetInt64()
	{
		return Convert.ToInt64(_value, CultureInfo.InvariantCulture);
	}

	public decimal GetDecimal()
	{
		return Convert.ToDecimal(_value, CultureInfo.InvariantCulture);
	}

	public float GetFloat()
	{
		return Convert.ToSingle(_value, CultureInfo.InvariantCulture);
	}

	public Guid GetGuid()
	{
		if (Value is Guid)
		{
			return (Guid)Value;
		}
		if (Value is byte[])
		{
			return new Guid((byte[])_value);
		}
		throw new InvalidOperationException("Incorrect Guid value");
	}

	public double GetDouble()
	{
		return Convert.ToDouble(_value, CultureInfo.InvariantCulture);
	}

	public DateTime GetDateTime()
	{
		if (_value is TimeSpan)
		{
			return new DateTime(621355968000000000L + ((TimeSpan)_value).Ticks);
		}
		if (_value is DateTimeOffset)
		{
			return Convert.ToDateTime(((DateTimeOffset)_value).DateTime, CultureInfo.CurrentCulture.DateTimeFormat);
		}
		return Convert.ToDateTime(_value, CultureInfo.CurrentCulture.DateTimeFormat);
	}

	public Array GetArray()
	{
		if (_value is long)
		{
			_value = GetArrayData((long)_value);
		}
		return (Array)_value;
	}

	public byte[] GetBinary()
	{
		if (_value is long)
		{
			_value = GetBlobData((long)_value);
		}
		return (byte[])_value;
	}

	public int GetDate()
	{
		return TypeEncoder.EncodeDate(GetDateTime());
	}

	public int GetTime()
	{
		if (_value is TimeSpan)
		{
			return TypeEncoder.EncodeTime((TimeSpan)_value);
		}
		return TypeEncoder.EncodeTime(TypeHelper.DateTimeToTimeSpan(GetDateTime()));
	}

	public byte[] GetBytes()
	{
		if (IsDBNull())
		{
			int length = _field.Length;
			if (Field.SqlType == 448)
			{
				length += 2;
			}
			return new byte[length];
		}
		switch (Field.DbDataType)
		{
		case DbDataType.Char:
		{
			byte[] buffer = new byte[Field.Length];
			byte[] bytes;
			if (Field.Charset.IsOctetsCharset)
			{
				bytes = GetBinary();
			}
			else
			{
				string svalue = GetString();
				if (Field.Length % Field.Charset.BytesPerCharacter == 0 && svalue.Length > Field.CharCount)
				{
					throw IscException.ForErrorCodes(new int[2] { 335544321, 335544914 });
				}
				bytes = Field.Charset.GetBytes(svalue);
			}
			for (int i = 0; i < buffer.Length; i++)
			{
				buffer[i] = 32;
			}
			Buffer.BlockCopy(bytes, 0, buffer, 0, bytes.Length);
			return buffer;
		}
		case DbDataType.VarChar:
		{
			byte[] buffer2 = new byte[Field.Length + 2];
			byte[] bytes2;
			if (Field.Charset.IsOctetsCharset)
			{
				bytes2 = GetBinary();
			}
			else
			{
				string svalue2 = GetString();
				if (Field.Length % Field.Charset.BytesPerCharacter == 0 && svalue2.Length > Field.CharCount)
				{
					throw IscException.ForErrorCodes(new int[2] { 335544321, 335544914 });
				}
				bytes2 = Field.Charset.GetBytes(svalue2);
			}
			Buffer.BlockCopy(BitConverter.GetBytes((short)bytes2.Length), 0, buffer2, 0, 2);
			Buffer.BlockCopy(bytes2, 0, buffer2, 2, bytes2.Length);
			return buffer2;
		}
		case DbDataType.Decimal:
		case DbDataType.Numeric:
			return GetNumericBytes();
		case DbDataType.SmallInt:
			return BitConverter.GetBytes(GetInt16());
		case DbDataType.Integer:
			return BitConverter.GetBytes(GetInt32());
		case DbDataType.Array:
		case DbDataType.BigInt:
		case DbDataType.Binary:
		case DbDataType.Text:
			return BitConverter.GetBytes(GetInt64());
		case DbDataType.Float:
			return BitConverter.GetBytes(GetFloat());
		case DbDataType.Double:
			return BitConverter.GetBytes(GetDouble());
		case DbDataType.Date:
			return BitConverter.GetBytes(TypeEncoder.EncodeDate(GetDateTime()));
		case DbDataType.Time:
			return BitConverter.GetBytes(GetTime());
		case DbDataType.TimeStamp:
		{
			DateTime dateTime = GetDateTime();
			byte[] date = BitConverter.GetBytes(TypeEncoder.EncodeDate(dateTime));
			byte[] time = BitConverter.GetBytes(TypeEncoder.EncodeTime(TypeHelper.DateTimeToTimeSpan(dateTime)));
			byte[] result = new byte[8];
			Buffer.BlockCopy(date, 0, result, 0, date.Length);
			Buffer.BlockCopy(time, 0, result, 4, time.Length);
			return result;
		}
		case DbDataType.Guid:
			return GetGuid().ToByteArray();
		case DbDataType.Boolean:
			return BitConverter.GetBytes(GetBoolean());
		default:
			throw TypeHelper.InvalidDataType((int)Field.DbDataType);
		}
	}

	private byte[] GetNumericBytes()
	{
		object numeric = TypeEncoder.EncodeDecimal(GetDecimal(), Field.NumericScale, Field.DataType);
		switch (_field.SqlType)
		{
		case 500:
			return BitConverter.GetBytes((short)numeric);
		case 496:
			return BitConverter.GetBytes((int)numeric);
		case 550:
		case 580:
			return BitConverter.GetBytes((long)numeric);
		case 480:
			return BitConverter.GetBytes(GetDouble());
		default:
			return null;
		}
	}

	private object GetValue()
	{
		if (IsDBNull())
		{
			return DBNull.Value;
		}
		switch (_field.DbDataType)
		{
		case DbDataType.Text:
			if (_statement == null)
			{
				return GetInt64();
			}
			return GetString();
		case DbDataType.Binary:
			if (_statement == null)
			{
				return GetInt64();
			}
			return GetBinary();
		case DbDataType.Array:
			if (_statement == null)
			{
				return GetInt64();
			}
			return GetArray();
		default:
			return _value;
		}
	}

	private string GetClobData(long blobId)
	{
		return _statement.CreateBlob(blobId).ReadString();
	}

	private byte[] GetBlobData(long blobId)
	{
		return _statement.CreateBlob(blobId).Read();
	}

	private Array GetArrayData(long handle)
	{
		if (_field.ArrayHandle == null)
		{
			_field.ArrayHandle = _statement.CreateArray(handle, Field.Relation, Field.Name);
		}
		ArrayBase arrayBase = _statement.CreateArray(_field.ArrayHandle.Descriptor);
		arrayBase.Handle = handle;
		arrayBase.DB = _statement.Database;
		arrayBase.Transaction = _statement.Transaction;
		return arrayBase.Read();
	}
}
