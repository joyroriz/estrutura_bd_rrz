using System;
using System.Text;

namespace FirebirdSql.Data.Common;

internal abstract class ArrayBase
{
	private ArrayDesc _descriptor;

	private string _tableName;

	private string _fieldName;

	private string _rdbFieldName;

	public ArrayDesc Descriptor => _descriptor;

	public abstract long Handle { get; set; }

	public abstract IDatabase DB { get; set; }

	public abstract TransactionBase Transaction { get; set; }

	protected ArrayBase(ArrayDesc descriptor)
	{
		_tableName = descriptor.RelationName;
		_fieldName = descriptor.FieldName;
		_descriptor = descriptor;
	}

	protected ArrayBase(string tableName, string fieldName)
	{
		_tableName = tableName;
		_fieldName = fieldName;
		_rdbFieldName = string.Empty;
	}

	public Array Read()
	{
		byte[] slice = GetSlice(GetSliceLength(read: true));
		return DecodeSlice(slice);
	}

	public void Write(Array sourceArray)
	{
		SetDesc(sourceArray);
		PutSlice(sourceArray, GetSliceLength(read: false));
	}

	public void SetDesc(Array sourceArray)
	{
		_descriptor.Dimensions = (short)sourceArray.Rank;
		for (int i = 0; i < sourceArray.Rank; i++)
		{
			int lb = _descriptor.Bounds[i].LowerBound;
			int ub = sourceArray.GetLength(i) - 1 + lb;
			_descriptor.Bounds[i].UpperBound = ub;
		}
	}

	public void LookupBounds()
	{
		LookupDesc();
		using StatementBase lookup = DB.CreateStatement(Transaction);
		lookup.Prepare(GetArrayBounds());
		lookup.Execute();
		_descriptor.Bounds = new ArrayBound[16];
		int i = 0;
		DbValue[] values;
		while ((values = lookup.Fetch()) != null)
		{
			_descriptor.Bounds[i].LowerBound = values[0].GetInt32();
			_descriptor.Bounds[i].UpperBound = values[1].GetInt32();
			i++;
		}
	}

	public void LookupDesc()
	{
		using StatementBase lookup = DB.CreateStatement(Transaction);
		lookup.Prepare(GetArrayDesc());
		lookup.Execute();
		_descriptor = default(ArrayDesc);
		DbValue[] values = lookup.Fetch();
		if (values != null && values.Length != 0)
		{
			_descriptor.RelationName = _tableName;
			_descriptor.FieldName = _fieldName;
			_descriptor.DataType = values[0].GetByte();
			_descriptor.Scale = values[1].GetInt16();
			_descriptor.Length = values[2].GetInt16();
			_descriptor.Dimensions = values[3].GetInt16();
			_descriptor.Flags = 0;
			_rdbFieldName = values[4].GetString().Trim();
			return;
		}
		throw new InvalidOperationException();
	}

	protected int GetSliceLength(bool read)
	{
		int elements = 1;
		for (int i = 0; i < _descriptor.Dimensions; i++)
		{
			ArrayBound bound = _descriptor.Bounds[i];
			elements *= bound.UpperBound - bound.LowerBound + 1;
		}
		int length = elements * _descriptor.Length;
		byte dataType = _descriptor.DataType;
		if ((uint)(dataType - 37) <= 1u)
		{
			length += elements * 2;
		}
		return length;
	}

	protected Type GetSystemType()
	{
		return TypeHelper.GetTypeFromBlrType(_descriptor.DataType, 0, _descriptor.Scale);
	}

	public abstract byte[] GetSlice(int slice_length);

	public abstract void PutSlice(Array source_array, int slice_length);

	protected abstract Array DecodeSlice(byte[] slice);

	private string GetArrayDesc()
	{
		StringBuilder sql = new StringBuilder();
		sql.Append("SELECT Y.RDB$FIELD_TYPE, Y.RDB$FIELD_SCALE, Y.RDB$FIELD_LENGTH, Y.RDB$DIMENSIONS, X.RDB$FIELD_SOURCE FROM RDB$RELATION_FIELDS X, RDB$FIELDS Y WHERE X.RDB$FIELD_SOURCE = Y.RDB$FIELD_NAME ");
		if (_tableName != null && _tableName.Length != 0)
		{
			sql.AppendFormat(" AND X.RDB$RELATION_NAME = '{0}'", _tableName);
		}
		if (_fieldName != null && _fieldName.Length != 0)
		{
			sql.AppendFormat(" AND X.RDB$FIELD_NAME = '{0}'", _fieldName);
		}
		return sql.ToString();
	}

	private string GetArrayBounds()
	{
		StringBuilder sql = new StringBuilder();
		sql.Append("SELECT X.RDB$LOWER_BOUND, X.RDB$UPPER_BOUND FROM RDB$FIELD_DIMENSIONS X ");
		if (_fieldName != null && _fieldName.Length != 0)
		{
			sql.AppendFormat("WHERE X.RDB$FIELD_NAME = '{0}'", _rdbFieldName);
		}
		sql.Append(" ORDER BY X.RDB$DIMENSION");
		return sql.ToString();
	}
}
