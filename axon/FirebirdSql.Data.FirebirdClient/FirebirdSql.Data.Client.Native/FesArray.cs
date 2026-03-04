using System;
using System.Globalization;
using System.IO;
using FirebirdSql.Data.Client.Native.Handle;
using FirebirdSql.Data.Client.Native.Marshalers;
using FirebirdSql.Data.Common;

namespace FirebirdSql.Data.Client.Native;

internal sealed class FesArray : ArrayBase
{
	private long _handle;

	private FesDatabase _db;

	private FesTransaction _transaction;

	private IntPtr[] _statusVector;

	public override long Handle
	{
		get
		{
			return _handle;
		}
		set
		{
			_handle = value;
		}
	}

	public override IDatabase DB
	{
		get
		{
			return _db;
		}
		set
		{
			_db = (FesDatabase)value;
		}
	}

	public override TransactionBase Transaction
	{
		get
		{
			return _transaction;
		}
		set
		{
			_transaction = (FesTransaction)value;
		}
	}

	public FesArray(ArrayDesc descriptor)
		: base(descriptor)
	{
		_statusVector = new IntPtr[20];
	}

	public FesArray(IDatabase db, TransactionBase transaction, string tableName, string fieldName)
		: this(db, transaction, -1L, tableName, fieldName)
	{
	}

	public FesArray(IDatabase db, TransactionBase transaction, long handle, string tableName, string fieldName)
		: base(tableName, fieldName)
	{
		if (!(db is FesDatabase))
		{
			throw new ArgumentException(string.Format("Specified argument is not of {0} type.", "FesDatabase"));
		}
		if (!(transaction is FesTransaction))
		{
			throw new ArgumentException(string.Format("Specified argument is not of {0} type.", "FesTransaction"));
		}
		_db = (FesDatabase)db;
		_transaction = (FesTransaction)transaction;
		_handle = handle;
		_statusVector = new IntPtr[20];
		LookupBounds();
	}

	public override byte[] GetSlice(int sliceLength)
	{
		ClearStatusVector();
		DatabaseHandle dbHandle = _db.HandlePtr;
		TransactionHandle trHandle = _transaction.HandlePtr;
		IntPtr arrayDesc = ArrayDescMarshaler.MarshalManagedToNative(base.Descriptor);
		byte[] buffer = new byte[sliceLength];
		_db.FbClient.isc_array_get_slice(_statusVector, ref dbHandle, ref trHandle, ref _handle, arrayDesc, buffer, ref sliceLength);
		ArrayDescMarshaler.CleanUpNativeData(ref arrayDesc);
		_db.ProcessStatusVector(_statusVector);
		return buffer;
	}

	public override void PutSlice(Array sourceArray, int sliceLength)
	{
		ClearStatusVector();
		DatabaseHandle dbHandle = _db.HandlePtr;
		TransactionHandle trHandle = _transaction.HandlePtr;
		IntPtr arrayDesc = ArrayDescMarshaler.MarshalManagedToNative(base.Descriptor);
		Type systemType = GetSystemType();
		byte[] buffer = new byte[sliceLength];
		if (systemType.IsPrimitive)
		{
			Buffer.BlockCopy(sourceArray, 0, buffer, 0, buffer.Length);
		}
		else
		{
			buffer = EncodeSlice(base.Descriptor, sourceArray, sliceLength);
		}
		_db.FbClient.isc_array_put_slice(_statusVector, ref dbHandle, ref trHandle, ref _handle, arrayDesc, buffer, ref sliceLength);
		ArrayDescMarshaler.CleanUpNativeData(ref arrayDesc);
		_db.ProcessStatusVector(_statusVector);
	}

	protected override Array DecodeSlice(byte[] slice)
	{
		Array sliceData = null;
		int slicePosition = 0;
		int type = 0;
		DbDataType dbType = DbDataType.Array;
		Type systemType = GetSystemType();
		Charset charset = _db.Charset;
		int[] lengths = new int[base.Descriptor.Dimensions];
		int[] lowerBounds = new int[base.Descriptor.Dimensions];
		for (int j = 0; j < base.Descriptor.Dimensions; j++)
		{
			lowerBounds[j] = base.Descriptor.Bounds[j].LowerBound;
			lengths[j] = base.Descriptor.Bounds[j].UpperBound;
			if (lowerBounds[j] == 0)
			{
				lengths[j]++;
			}
		}
		sliceData = Array.CreateInstance(systemType, lengths, lowerBounds);
		Array tempData = Array.CreateInstance(systemType, sliceData.Length);
		type = TypeHelper.GetSqlTypeFromBlrType(base.Descriptor.DataType);
		dbType = TypeHelper.GetDbDataTypeFromBlrType(base.Descriptor.DataType, 0, base.Descriptor.Scale);
		int itemLength = base.Descriptor.Length;
		for (int i = 0; i < tempData.Length; i++)
		{
			if (slicePosition >= slice.Length)
			{
				break;
			}
			switch (dbType)
			{
			case DbDataType.Char:
				tempData.SetValue(charset.GetString(slice, slicePosition, itemLength), i);
				break;
			case DbDataType.VarChar:
			{
				int index = slicePosition;
				int count = 0;
				while (slice[index++] != 0)
				{
					count++;
				}
				tempData.SetValue(charset.GetString(slice, slicePosition, count), i);
				slicePosition += 2;
				break;
			}
			case DbDataType.SmallInt:
				tempData.SetValue(BitConverter.ToInt16(slice, slicePosition), i);
				break;
			case DbDataType.Integer:
				tempData.SetValue(BitConverter.ToInt32(slice, slicePosition), i);
				break;
			case DbDataType.BigInt:
				tempData.SetValue(BitConverter.ToInt64(slice, slicePosition), i);
				break;
			case DbDataType.Decimal:
			case DbDataType.Numeric:
			{
				object evalue = null;
				switch (type)
				{
				case 500:
					evalue = BitConverter.ToInt16(slice, slicePosition);
					break;
				case 496:
					evalue = BitConverter.ToInt32(slice, slicePosition);
					break;
				case 550:
				case 580:
					evalue = BitConverter.ToInt64(slice, slicePosition);
					break;
				}
				decimal dvalue = TypeDecoder.DecodeDecimal(evalue, base.Descriptor.Scale, type);
				tempData.SetValue(dvalue, i);
				break;
			}
			case DbDataType.Double:
				tempData.SetValue(BitConverter.ToDouble(slice, slicePosition), i);
				break;
			case DbDataType.Float:
				tempData.SetValue(BitConverter.ToSingle(slice, slicePosition), i);
				break;
			case DbDataType.Date:
			{
				DateTime date = TypeDecoder.DecodeDate(BitConverter.ToInt32(slice, slicePosition));
				tempData.SetValue(date, i);
				break;
			}
			case DbDataType.Time:
			{
				TimeSpan time = TypeDecoder.DecodeTime(BitConverter.ToInt32(slice, slicePosition));
				tempData.SetValue(time, i);
				break;
			}
			case DbDataType.TimeStamp:
			{
				int idate = BitConverter.ToInt32(slice, slicePosition);
				int sql_time = BitConverter.ToInt32(slice, slicePosition + 4);
				DateTime date2 = TypeDecoder.DecodeDate(idate);
				TimeSpan time2 = TypeDecoder.DecodeTime(sql_time);
				DateTime timestamp = date2.Add(time2);
				tempData.SetValue(timestamp, i);
				break;
			}
			}
			slicePosition += itemLength;
		}
		if (systemType.IsPrimitive)
		{
			Buffer.BlockCopy(tempData, 0, sliceData, 0, Buffer.ByteLength(tempData));
		}
		else
		{
			sliceData = tempData;
		}
		return sliceData;
	}

	private void ClearStatusVector()
	{
		Array.Clear(_statusVector, 0, _statusVector.Length);
	}

	private byte[] EncodeSlice(ArrayDesc desc, Array sourceArray, int length)
	{
		BinaryWriter writer = new BinaryWriter(new MemoryStream());
		Charset charset = _db.Charset;
		DbDataType dbType = DbDataType.Array;
		int subType = ((base.Descriptor.Scale < 0) ? 2 : 0);
		int type = 0;
		type = TypeHelper.GetSqlTypeFromBlrType(base.Descriptor.DataType);
		dbType = TypeHelper.GetDbDataTypeFromBlrType(base.Descriptor.DataType, subType, base.Descriptor.Scale);
		foreach (object source in sourceArray)
		{
			switch (dbType)
			{
			case DbDataType.Char:
			{
				string value = ((source != null) ? ((string)source) : string.Empty);
				byte[] buffer = charset.GetBytes(value);
				writer.Write(buffer);
				if (desc.Length > buffer.Length)
				{
					for (int i = buffer.Length; i < desc.Length; i++)
					{
						writer.Write((byte)32);
					}
				}
				break;
			}
			case DbDataType.VarChar:
			{
				string value2 = ((source != null) ? ((string)source) : string.Empty);
				byte[] buffer2 = charset.GetBytes(value2);
				writer.Write(buffer2);
				if (desc.Length > buffer2.Length)
				{
					for (int j = buffer2.Length; j < desc.Length; j++)
					{
						writer.Write((byte)0);
					}
				}
				writer.Write((short)0);
				break;
			}
			case DbDataType.SmallInt:
				writer.Write((short)source);
				break;
			case DbDataType.Integer:
				writer.Write((int)source);
				break;
			case DbDataType.BigInt:
				writer.Write((long)source);
				break;
			case DbDataType.Float:
				writer.Write((float)source);
				break;
			case DbDataType.Double:
				writer.Write((double)source);
				break;
			case DbDataType.Decimal:
			case DbDataType.Numeric:
			{
				object numeric = TypeEncoder.EncodeDecimal((decimal)source, desc.Scale, type);
				switch (type)
				{
				case 500:
					writer.Write((short)numeric);
					break;
				case 496:
					writer.Write((int)numeric);
					break;
				case 550:
				case 580:
					writer.Write((long)numeric);
					break;
				}
				break;
			}
			case DbDataType.Date:
				writer.Write(TypeEncoder.EncodeDate(Convert.ToDateTime(source, CultureInfo.CurrentCulture.DateTimeFormat)));
				break;
			case DbDataType.Time:
				writer.Write(TypeEncoder.EncodeTime((TimeSpan)source));
				break;
			case DbDataType.TimeStamp:
			{
				DateTime dt = Convert.ToDateTime(source, CultureInfo.CurrentCulture.DateTimeFormat);
				writer.Write(TypeEncoder.EncodeDate(dt));
				writer.Write(TypeEncoder.EncodeTime(TypeHelper.DateTimeToTimeSpan(dt)));
				break;
			}
			default:
				throw TypeHelper.InvalidDataType((int)dbType);
			}
		}
		return ((MemoryStream)writer.BaseStream).ToArray();
	}
}
