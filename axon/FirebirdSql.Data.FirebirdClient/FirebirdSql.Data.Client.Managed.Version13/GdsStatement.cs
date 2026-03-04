using System;
using System.Collections;
using System.IO;
using FirebirdSql.Data.Client.Managed.Version12;
using FirebirdSql.Data.Common;

namespace FirebirdSql.Data.Client.Managed.Version13;

internal class GdsStatement : FirebirdSql.Data.Client.Managed.Version12.GdsStatement
{
	public GdsStatement(IDatabase db)
		: base(db)
	{
	}

	public GdsStatement(IDatabase db, TransactionBase transaction)
		: base(db, transaction)
	{
	}

	protected override byte[] WriteParameters()
	{
		if (_parameters == null)
		{
			return null;
		}
		using XdrStream xdr = new XdrStream(_database.Charset);
		try
		{
			BitArray bits = new BitArray(_parameters.Count);
			for (int k = 0; k < _parameters.Count; k++)
			{
				DbField field = _parameters[k];
				bits.Set(k, field.DbValue.IsDBNull());
			}
			byte[] buffer = new byte[(int)Math.Ceiling((double)_parameters.Count / 8.0)];
			for (int j = 0; j < buffer.Length * 8; j++)
			{
				int index = j / 8;
				buffer[index] = (byte)((uint)(buffer[index] >> 1) | ((bits.Length > j && bits[j]) ? 128u : 0u));
			}
			xdr.WriteOpaque(buffer);
			for (int i = 0; i < _parameters.Count; i++)
			{
				DbField field2 = _parameters[i];
				if (!field2.DbValue.IsDBNull())
				{
					WriteRawParameter(xdr, field2);
				}
			}
			return xdr.ToArray();
		}
		catch (IOException ex)
		{
			throw IscException.ForErrorCode(335544727, ex);
		}
	}

	protected override DbValue[] ReadRow()
	{
		DbValue[] row = new DbValue[_fields.Count];
		try
		{
			BitArray nullBits = new BitArray(_database.XdrStream.ReadOpaque((int)Math.Ceiling((double)_fields.Count / 8.0)));
			for (int i = 0; i < _fields.Count; i++)
			{
				if (nullBits.Get(i))
				{
					row[i] = new DbValue(this, _fields[i], null);
					continue;
				}
				object value = ReadRawValue(_fields[i]);
				row[i] = new DbValue(this, _fields[i], value);
			}
			return row;
		}
		catch (IOException ex)
		{
			throw IscException.ForErrorCode(335544726, ex);
		}
	}
}
