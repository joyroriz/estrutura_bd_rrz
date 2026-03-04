using System;
using System.Data;
using FirebirdSql.Data.FirebirdClient;

namespace FirebirdSql.Data.Common;

internal static class TypeHelper
{
	public static bool IsDBNull(object value)
	{
		if (value != null)
		{
			return value == DBNull.Value;
		}
		return true;
	}

	public static short? GetSize(DbDataType type)
	{
		switch (type)
		{
		case DbDataType.Array:
		case DbDataType.Binary:
		case DbDataType.Text:
			return (short)8;
		case DbDataType.SmallInt:
			return (short)2;
		case DbDataType.Date:
		case DbDataType.Float:
		case DbDataType.Integer:
		case DbDataType.Time:
			return (short)4;
		case DbDataType.BigInt:
		case DbDataType.Double:
		case DbDataType.TimeStamp:
			return (short)8;
		case DbDataType.Guid:
			return (short)16;
		case DbDataType.Boolean:
			return (short)1;
		default:
			return null;
		}
	}

	public static int GetSqlTypeFromDbDataType(DbDataType type, bool isNullable)
	{
		int sqltype = 0;
		switch (type)
		{
		case DbDataType.Array:
			sqltype = 540;
			break;
		case DbDataType.Binary:
		case DbDataType.Text:
			sqltype = 520;
			break;
		case DbDataType.Char:
			sqltype = 452;
			break;
		case DbDataType.VarChar:
			sqltype = 448;
			break;
		case DbDataType.SmallInt:
			sqltype = 500;
			break;
		case DbDataType.Integer:
			sqltype = 496;
			break;
		case DbDataType.BigInt:
			sqltype = 580;
			break;
		case DbDataType.Float:
			sqltype = 482;
			break;
		case DbDataType.Guid:
			sqltype = 452;
			break;
		case DbDataType.Double:
			sqltype = 480;
			break;
		case DbDataType.Date:
			sqltype = 570;
			break;
		case DbDataType.Time:
			sqltype = 560;
			break;
		case DbDataType.TimeStamp:
			sqltype = 510;
			break;
		case DbDataType.Boolean:
			sqltype = 32764;
			break;
		default:
			throw InvalidDataType((int)type);
		}
		if (isNullable)
		{
			sqltype++;
		}
		return sqltype;
	}

	public static int GetSqlTypeFromBlrType(int type)
	{
		switch (type)
		{
		case 37:
		case 38:
			return 448;
		case 14:
		case 15:
		case 40:
		case 41:
			return 452;
		case 7:
			return 500;
		case 8:
			return 496;
		case 9:
			return 550;
		case 16:
		case 45:
			return 580;
		case 27:
			return 480;
		case 11:
			return 530;
		case 10:
			return 482;
		case 12:
			return 570;
		case 13:
			return 560;
		case 35:
			return 510;
		case 261:
			return 520;
		case 23:
			return 32764;
		default:
			throw InvalidDataType(type);
		}
	}

	public static string GetDataTypeName(DbDataType type)
	{
		switch (type)
		{
		case DbDataType.Array:
			return "ARRAY";
		case DbDataType.Binary:
			return "BLOB";
		case DbDataType.Text:
			return "BLOB SUB_TYPE 1";
		case DbDataType.Char:
		case DbDataType.Guid:
			return "CHAR";
		case DbDataType.VarChar:
			return "VARCHAR";
		case DbDataType.SmallInt:
			return "SMALLINT";
		case DbDataType.Integer:
			return "INTEGER";
		case DbDataType.Float:
			return "FLOAT";
		case DbDataType.Double:
			return "DOUBLE PRECISION";
		case DbDataType.BigInt:
			return "BIGINT";
		case DbDataType.Numeric:
			return "NUMERIC";
		case DbDataType.Decimal:
			return "DECIMAL";
		case DbDataType.Date:
			return "DATE";
		case DbDataType.Time:
			return "TIME";
		case DbDataType.TimeStamp:
			return "TIMESTAMP";
		case DbDataType.Boolean:
			return "BOOLEAN";
		default:
			throw InvalidDataType((int)type);
		}
	}

	public static Type GetTypeFromDbDataType(DbDataType type)
	{
		switch (type)
		{
		case DbDataType.Array:
			return typeof(Array);
		case DbDataType.Binary:
			return typeof(byte[]);
		case DbDataType.Char:
		case DbDataType.Text:
		case DbDataType.VarChar:
			return typeof(string);
		case DbDataType.Guid:
			return typeof(Guid);
		case DbDataType.SmallInt:
			return typeof(short);
		case DbDataType.Integer:
			return typeof(int);
		case DbDataType.BigInt:
			return typeof(long);
		case DbDataType.Float:
			return typeof(float);
		case DbDataType.Double:
			return typeof(double);
		case DbDataType.Decimal:
		case DbDataType.Numeric:
			return typeof(decimal);
		case DbDataType.Date:
		case DbDataType.TimeStamp:
			return typeof(DateTime);
		case DbDataType.Time:
			return typeof(TimeSpan);
		case DbDataType.Boolean:
			return typeof(bool);
		default:
			throw InvalidDataType((int)type);
		}
	}

	public static Type GetTypeFromBlrType(int type, int subType, int scale)
	{
		return GetTypeFromDbDataType(GetDbDataTypeFromBlrType(type, subType, scale));
	}

	public static DbType GetDbTypeFromDbDataType(DbDataType type)
	{
		switch (type)
		{
		case DbDataType.Array:
		case DbDataType.Binary:
			return DbType.Binary;
		case DbDataType.Char:
		case DbDataType.Text:
		case DbDataType.VarChar:
			return DbType.String;
		case DbDataType.SmallInt:
			return DbType.Int16;
		case DbDataType.Integer:
			return DbType.Int32;
		case DbDataType.BigInt:
			return DbType.Int64;
		case DbDataType.Date:
			return DbType.Date;
		case DbDataType.Time:
			return DbType.Time;
		case DbDataType.TimeStamp:
			return DbType.DateTime;
		case DbDataType.Decimal:
		case DbDataType.Numeric:
			return DbType.Decimal;
		case DbDataType.Float:
			return DbType.Single;
		case DbDataType.Double:
			return DbType.Double;
		case DbDataType.Guid:
			return DbType.Guid;
		case DbDataType.Boolean:
			return DbType.Boolean;
		default:
			throw InvalidDataType((int)type);
		}
	}

	public static DbDataType GetDbDataTypeFromDbType(DbType type)
	{
		switch (type)
		{
		case DbType.AnsiString:
		case DbType.String:
			return DbDataType.VarChar;
		case DbType.AnsiStringFixedLength:
		case DbType.StringFixedLength:
			return DbDataType.Char;
		case DbType.Byte:
		case DbType.Int16:
		case DbType.SByte:
		case DbType.UInt16:
			return DbDataType.SmallInt;
		case DbType.Int32:
		case DbType.UInt32:
			return DbDataType.Integer;
		case DbType.Int64:
		case DbType.UInt64:
			return DbDataType.BigInt;
		case DbType.Date:
			return DbDataType.Date;
		case DbType.Time:
			return DbDataType.Time;
		case DbType.DateTime:
			return DbDataType.TimeStamp;
		case DbType.Binary:
		case DbType.Object:
			return DbDataType.Binary;
		case DbType.Decimal:
			return DbDataType.Decimal;
		case DbType.Double:
			return DbDataType.Double;
		case DbType.Single:
			return DbDataType.Float;
		case DbType.Guid:
			return DbDataType.Guid;
		case DbType.Boolean:
			return DbDataType.Boolean;
		default:
			throw InvalidDataType((int)type);
		}
	}

	public static DbDataType GetDbDataTypeFromBlrType(int type, int subType, int scale)
	{
		return GetDbDataTypeFromSqlType(GetSqlTypeFromBlrType(type), subType, scale);
	}

	public static DbDataType GetDbDataTypeFromSqlType(int type, int subType, int scale, int? length = null, Charset charset = null)
	{
		if (type == 452)
		{
			int? num = length;
			int num2 = 16;
			if (num.GetValueOrDefault() == num2 && num.HasValue && charset != null && charset.IsOctetsCharset)
			{
				return DbDataType.Guid;
			}
		}
		switch (type)
		{
		case 452:
			return DbDataType.Char;
		case 448:
			return DbDataType.VarChar;
		case 500:
			switch (subType)
			{
			case 2:
				return DbDataType.Decimal;
			case 1:
				return DbDataType.Numeric;
			default:
				if (scale < 0)
				{
					return DbDataType.Decimal;
				}
				return DbDataType.SmallInt;
			}
		case 496:
			switch (subType)
			{
			case 2:
				return DbDataType.Decimal;
			case 1:
				return DbDataType.Numeric;
			default:
				if (scale < 0)
				{
					return DbDataType.Decimal;
				}
				return DbDataType.Integer;
			}
		case 550:
		case 580:
			switch (subType)
			{
			case 2:
				return DbDataType.Decimal;
			case 1:
				return DbDataType.Numeric;
			default:
				if (scale < 0)
				{
					return DbDataType.Decimal;
				}
				return DbDataType.BigInt;
			}
		case 482:
			return DbDataType.Float;
		case 480:
		case 530:
			switch (subType)
			{
			case 2:
				return DbDataType.Decimal;
			case 1:
				return DbDataType.Numeric;
			default:
				if (scale < 0)
				{
					return DbDataType.Decimal;
				}
				return DbDataType.Double;
			}
		case 520:
			if (subType == 1)
			{
				return DbDataType.Text;
			}
			return DbDataType.Binary;
		case 510:
			return DbDataType.TimeStamp;
		case 560:
			return DbDataType.Time;
		case 570:
			return DbDataType.Date;
		case 540:
			return DbDataType.Array;
		case 32766:
			return DbDataType.Null;
		case 32764:
			return DbDataType.Boolean;
		default:
			throw InvalidDataType(type);
		}
	}

	public static DbDataType GetDbDataTypeFromFbDbType(FbDbType type)
	{
		return (DbDataType)type;
	}

	public static TimeSpan DateTimeToTimeSpan(DateTime d)
	{
		return TimeSpan.FromTicks(d.Subtract(d.Date).Ticks);
	}

	public static Exception InvalidDataType(int type)
	{
		return new ArgumentException($"Invalid data type: {type}.");
	}
}
