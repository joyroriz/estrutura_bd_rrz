using System;
using System.Globalization;
using System.IO;
using FirebirdSql.Data.Common;

namespace FirebirdSql.Data.Client.Managed.Version10;

internal sealed class GdsArray : ArrayBase
{
	private const long ArrayHandle = 0L;

	private long _handle;

	private GdsDatabase _database;

	private GdsTransaction _transaction;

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
			return _database;
		}
		set
		{
			_database = (GdsDatabase)value;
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
			_transaction = (GdsTransaction)value;
		}
	}

	public GdsArray(ArrayDesc descriptor)
		: base(descriptor)
	{
	}

	public GdsArray(IDatabase db, TransactionBase transaction, string tableName, string fieldName)
		: this(db, transaction, -1L, tableName, fieldName)
	{
	}

	public GdsArray(IDatabase db, TransactionBase transaction, long handle, string tableName, string fieldName)
		: base(tableName, fieldName)
	{
		if (!(db is GdsDatabase))
		{
			throw new ArgumentException(string.Format("Specified argument is not of {0} type.", "GdsDatabase"));
		}
		if (!(transaction is GdsTransaction))
		{
			throw new ArgumentException(string.Format("Specified argument is not of {0} type.", "GdsTransaction"));
		}
		_database = (GdsDatabase)db;
		_transaction = (GdsTransaction)transaction;
		_handle = handle;
		LookupBounds();
	}

	public override byte[] GetSlice(int sliceLength)
	{
		try
		{
			byte[] sdl = GenerateSDL(base.Descriptor);
			_database.XdrStream.Write(58);
			_database.XdrStream.Write(_transaction.Handle);
			_database.XdrStream.Write(_handle);
			_database.XdrStream.Write(sliceLength);
			_database.XdrStream.WriteBuffer(sdl);
			_database.XdrStream.Write(string.Empty);
			_database.XdrStream.Write(0);
			_database.XdrStream.Flush();
			return ReceiveSliceResponse(base.Descriptor);
		}
		catch (IOException ex)
		{
			throw IscException.ForErrorCode(335544726, ex);
		}
	}

	public override void PutSlice(Array sourceArray, int sliceLength)
	{
		try
		{
			byte[] sdl = GenerateSDL(base.Descriptor);
			byte[] slice = EncodeSliceArray(sourceArray);
			_database.XdrStream.Write(59);
			_database.XdrStream.Write(_transaction.Handle);
			_database.XdrStream.Write(0L);
			_database.XdrStream.Write(sliceLength);
			_database.XdrStream.WriteBuffer(sdl);
			_database.XdrStream.Write(string.Empty);
			_database.XdrStream.Write(sliceLength);
			_database.XdrStream.Write(slice, 0, slice.Length);
			_database.XdrStream.Flush();
			GenericResponse response = _database.ReadGenericResponse();
			_handle = response.BlobId;
		}
		catch (IOException ex)
		{
			throw IscException.ForErrorCode(335544726, ex);
		}
	}

	protected override Array DecodeSlice(byte[] slice)
	{
		DbDataType dbType = DbDataType.Array;
		Array sliceData = null;
		Array tempData = null;
		Type systemType = GetSystemType();
		int[] lengths = new int[base.Descriptor.Dimensions];
		int[] lowerBounds = new int[base.Descriptor.Dimensions];
		int type = 0;
		int index = 0;
		for (int i = 0; i < base.Descriptor.Dimensions; i++)
		{
			lowerBounds[i] = base.Descriptor.Bounds[i].LowerBound;
			lengths[i] = base.Descriptor.Bounds[i].UpperBound;
			if (lowerBounds[i] == 0)
			{
				lengths[i]++;
			}
		}
		sliceData = Array.CreateInstance(systemType, lengths, lowerBounds);
		tempData = Array.CreateInstance(systemType, sliceData.Length);
		type = TypeHelper.GetSqlTypeFromBlrType(base.Descriptor.DataType);
		dbType = TypeHelper.GetDbDataTypeFromBlrType(base.Descriptor.DataType, 0, base.Descriptor.Scale);
		using XdrStream xdr = new XdrStream(slice, _database.Charset);
		while (xdr.Position < xdr.Length)
		{
			switch (dbType)
			{
			case DbDataType.Char:
				tempData.SetValue(xdr.ReadString(base.Descriptor.Length), index);
				break;
			case DbDataType.VarChar:
				tempData.SetValue(xdr.ReadString(), index);
				break;
			case DbDataType.SmallInt:
				tempData.SetValue(xdr.ReadInt16(), index);
				break;
			case DbDataType.Integer:
				tempData.SetValue(xdr.ReadInt32(), index);
				break;
			case DbDataType.BigInt:
				tempData.SetValue(xdr.ReadInt64(), index);
				break;
			case DbDataType.Decimal:
			case DbDataType.Numeric:
				tempData.SetValue(xdr.ReadDecimal(type, base.Descriptor.Scale), index);
				break;
			case DbDataType.Float:
				tempData.SetValue(xdr.ReadSingle(), index);
				break;
			case DbDataType.Double:
				tempData.SetValue(xdr.ReadDouble(), index);
				break;
			case DbDataType.Date:
				tempData.SetValue(xdr.ReadDate(), index);
				break;
			case DbDataType.Time:
				tempData.SetValue(xdr.ReadTime(), index);
				break;
			case DbDataType.TimeStamp:
				tempData.SetValue(xdr.ReadDateTime(), index);
				break;
			}
			index++;
		}
		if (systemType.IsPrimitive)
		{
			Buffer.BlockCopy(tempData, 0, sliceData, 0, Buffer.ByteLength(tempData));
			return sliceData;
		}
		return tempData;
	}

	private byte[] ReceiveSliceResponse(ArrayDesc desc)
	{
		try
		{
			int operation = _database.ReadOperation();
			if (operation == 60)
			{
				bool isVariying = false;
				int elements = 0;
				int length = _database.XdrStream.ReadInt32();
				length = _database.XdrStream.ReadInt32();
				switch (desc.DataType)
				{
				case 14:
				case 15:
				case 40:
				case 41:
					elements = length / desc.Length;
					length += elements * ((4 - desc.Length) & 3);
					break;
				case 37:
				case 38:
					elements = length / desc.Length;
					isVariying = true;
					break;
				case 7:
					length *= desc.Length;
					break;
				}
				if (isVariying)
				{
					using (XdrStream xdr = new XdrStream())
					{
						for (int i = 0; i < elements; i++)
						{
							byte[] buffer = _database.XdrStream.ReadOpaque(_database.XdrStream.ReadInt32());
							xdr.WriteBuffer(buffer, buffer.Length);
						}
						return xdr.ToArray();
					}
				}
				return _database.XdrStream.ReadOpaque(length);
			}
			_database.SetOperation(operation);
			_database.ReadResponse();
			return null;
		}
		catch (IOException ex)
		{
			throw IscException.ForErrorCode(335544726, ex);
		}
	}

	private byte[] EncodeSliceArray(Array sourceArray)
	{
		DbDataType dbType = DbDataType.Array;
		Charset charset = _database.Charset;
		int subType = ((base.Descriptor.Scale < 0) ? 2 : 0);
		int type = 0;
		using XdrStream xdr = new XdrStream(_database.Charset);
		type = TypeHelper.GetSqlTypeFromBlrType(base.Descriptor.DataType);
		dbType = TypeHelper.GetDbDataTypeFromBlrType(base.Descriptor.DataType, subType, base.Descriptor.Scale);
		foreach (object source in sourceArray)
		{
			switch (dbType)
			{
			case DbDataType.Char:
			{
				byte[] buffer = charset.GetBytes(source.ToString());
				xdr.WriteOpaque(buffer, base.Descriptor.Length);
				break;
			}
			case DbDataType.VarChar:
				xdr.Write((string)source);
				break;
			case DbDataType.SmallInt:
				xdr.Write((short)source);
				break;
			case DbDataType.Integer:
				xdr.Write((int)source);
				break;
			case DbDataType.BigInt:
				xdr.Write((long)source);
				break;
			case DbDataType.Decimal:
			case DbDataType.Numeric:
				xdr.Write((decimal)source, type, base.Descriptor.Scale);
				break;
			case DbDataType.Float:
				xdr.Write((float)source);
				break;
			case DbDataType.Double:
				xdr.Write((double)source);
				break;
			case DbDataType.Date:
				xdr.WriteDate(Convert.ToDateTime(source, CultureInfo.CurrentCulture.DateTimeFormat));
				break;
			case DbDataType.Time:
				xdr.WriteTime((TimeSpan)source);
				break;
			case DbDataType.TimeStamp:
				xdr.Write(Convert.ToDateTime(source, CultureInfo.CurrentCulture.DateTimeFormat));
				break;
			default:
				throw TypeHelper.InvalidDataType((int)dbType);
			}
		}
		return xdr.ToArray();
	}

	private byte[] GenerateSDL(ArrayDesc desc)
	{
		int dimensions = desc.Dimensions;
		if (dimensions > 16)
		{
			throw IscException.ForErrorCode(335544458);
		}
		BinaryWriter sdl = new BinaryWriter(new MemoryStream());
		Stuff(sdl, 4, 1, 6, 1, desc.DataType);
		switch (desc.DataType)
		{
		case 7:
		case 8:
		case 9:
		case 16:
			StuffSdl(sdl, (byte)desc.Scale);
			break;
		case 14:
		case 37:
		case 40:
			StuffWord(sdl, desc.Length);
			break;
		}
		StuffString(sdl, 2, desc.RelationName);
		StuffString(sdl, 4, desc.FieldName);
		int from;
		int to;
		int increment;
		if ((desc.Flags & 1) == 1)
		{
			from = dimensions - 1;
			to = -1;
			increment = -1;
		}
		else
		{
			from = 0;
			to = dimensions;
			increment = 1;
		}
		for (int i = from; i != to; i += increment)
		{
			ArrayBound tail = desc.Bounds[i];
			if (tail.LowerBound == 1)
			{
				Stuff(sdl, 2, 35, i);
			}
			else
			{
				Stuff(sdl, 2, 34, i);
				StuffLiteral(sdl, tail.LowerBound);
			}
			StuffLiteral(sdl, tail.UpperBound);
		}
		Stuff(sdl, 5, 36, 1, 8, 0, dimensions);
		for (int i = 0; i < dimensions; i++)
		{
			Stuff(sdl, 2, 7, i);
		}
		StuffSdl(sdl, byte.MaxValue);
		return ((MemoryStream)sdl.BaseStream).ToArray();
	}

	private void Stuff(BinaryWriter sdl, short count, params object[] args)
	{
		for (int i = 0; i < count; i++)
		{
			sdl.Write(Convert.ToByte(args[i], CultureInfo.InvariantCulture));
		}
	}

	private void Stuff(BinaryWriter sdl, byte[] args)
	{
		sdl.Write(args);
	}

	private void StuffSdl(BinaryWriter sdl, byte sdl_byte)
	{
		Stuff(sdl, 1, sdl_byte);
	}

	private void StuffWord(BinaryWriter sdl, short word)
	{
		Stuff(sdl, BitConverter.GetBytes(word));
	}

	private void StuffLong(BinaryWriter sdl, int word)
	{
		Stuff(sdl, BitConverter.GetBytes(word));
	}

	private void StuffLiteral(BinaryWriter sdl, int literal)
	{
		if (literal >= -128 && literal <= 127)
		{
			Stuff(sdl, 2, 9, literal);
		}
		else if (literal >= -32768 && literal <= 32767)
		{
			StuffSdl(sdl, 10);
			StuffWord(sdl, (short)literal);
		}
		else
		{
			StuffSdl(sdl, 11);
			StuffLong(sdl, literal);
		}
	}

	private void StuffString(BinaryWriter sdl, int constant, string value)
	{
		StuffSdl(sdl, (byte)constant);
		StuffSdl(sdl, (byte)value.Length);
		for (int i = 0; i < value.Length; i++)
		{
			StuffSdl(sdl, (byte)value[i]);
		}
	}
}
