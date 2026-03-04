using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Common;
using System.Globalization;
using System.Linq;

namespace FirebirdSql.Data.FirebirdClient;

[ListBindable(false)]
public sealed class FbParameterCollection : DbParameterCollection
{
	private List<FbParameter> _parameters;

	private bool? _hasParameterWithNonAsciiName;

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public new FbParameter this[string parameterName]
	{
		get
		{
			return this[IndexOf(parameterName)];
		}
		set
		{
			this[IndexOf(parameterName)] = value;
		}
	}

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public new FbParameter this[int index]
	{
		get
		{
			return _parameters[index];
		}
		set
		{
			_parameters[index] = value;
		}
	}

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public override int Count => _parameters.Count;

	public override bool IsFixedSize => ((IList)_parameters).IsFixedSize;

	public override bool IsReadOnly => ((IList)_parameters).IsReadOnly;

	public override bool IsSynchronized => ((ICollection)_parameters).IsSynchronized;

	public override object SyncRoot => ((ICollection)_parameters).SyncRoot;

	internal bool HasParameterWithNonAsciiName
	{
		get
		{
			bool? hasParameterWithNonAsciiName = _hasParameterWithNonAsciiName;
			if (!hasParameterWithNonAsciiName.HasValue)
			{
				bool? flag = (_hasParameterWithNonAsciiName = _parameters.Any((FbParameter x) => x.IsUnicodeParameterName));
				return flag.Value;
			}
			return hasParameterWithNonAsciiName.GetValueOrDefault();
		}
	}

	internal FbParameterCollection()
	{
		_parameters = new List<FbParameter>();
		_hasParameterWithNonAsciiName = null;
	}

	public void AddRange(IEnumerable<FbParameter> values)
	{
		foreach (FbParameter p in values)
		{
			Add(p);
		}
	}

	public override void AddRange(Array values)
	{
		AddRange(values.Cast<object>().Select(delegate(object x)
		{
			EnsureFbParameterType(x);
			return (FbParameter)x;
		}));
	}

	public FbParameter AddWithValue(string parameterName, object value)
	{
		return Add(new FbParameter(parameterName, value));
	}

	public FbParameter Add(string parameterName, object value)
	{
		return Add(new FbParameter(parameterName, value));
	}

	public FbParameter Add(string parameterName, FbDbType type)
	{
		return Add(new FbParameter(parameterName, type));
	}

	public FbParameter Add(string parameterName, FbDbType fbType, int size)
	{
		return Add(new FbParameter(parameterName, fbType, size));
	}

	public FbParameter Add(string parameterName, FbDbType fbType, int size, string sourceColumn)
	{
		return Add(new FbParameter(parameterName, fbType, size, sourceColumn));
	}

	public FbParameter Add(FbParameter value)
	{
		EnsureFbParameterAddOrInsert(value);
		AttachParameter(value);
		_parameters.Add(value);
		return value;
	}

	public override int Add(object value)
	{
		EnsureFbParameterType(value);
		return IndexOf(Add((FbParameter)value));
	}

	public bool Contains(FbParameter value)
	{
		return _parameters.Contains(value);
	}

	public override bool Contains(object value)
	{
		EnsureFbParameterType(value);
		return Contains((FbParameter)value);
	}

	public override bool Contains(string parameterName)
	{
		return IndexOf(parameterName) != -1;
	}

	public int IndexOf(FbParameter value)
	{
		return _parameters.IndexOf(value);
	}

	public override int IndexOf(object value)
	{
		EnsureFbParameterType(value);
		return IndexOf((FbParameter)value);
	}

	public override int IndexOf(string parameterName)
	{
		return IndexOf(parameterName, -1);
	}

	internal int IndexOf(string parameterName, int luckyIndex)
	{
		bool isNonAsciiParameterName = FbParameter.IsNonAsciiParameterName(parameterName);
		StringComparison usedComparison = ((isNonAsciiParameterName || HasParameterWithNonAsciiName) ? StringComparison.CurrentCultureIgnoreCase : StringComparison.OrdinalIgnoreCase);
		string normalizedParameterName = FbParameter.NormalizeParameterName(parameterName);
		if (luckyIndex != -1 && luckyIndex < _parameters.Count && _parameters[luckyIndex].InternalParameterName.Equals(normalizedParameterName, usedComparison))
		{
			return luckyIndex;
		}
		return _parameters.FindIndex((FbParameter x) => x.InternalParameterName.Equals(normalizedParameterName, usedComparison));
	}

	public void Insert(int index, FbParameter value)
	{
		EnsureFbParameterAddOrInsert(value);
		AttachParameter(value);
		_parameters.Insert(index, value);
	}

	public override void Insert(int index, object value)
	{
		EnsureFbParameterType(value);
		Insert(index, (FbParameter)value);
	}

	public void Remove(FbParameter value)
	{
		if (!_parameters.Remove(value))
		{
			throw new ArgumentException("The parameter does not exist in the collection.");
		}
		ReleaseParameter(value);
	}

	public override void Remove(object value)
	{
		EnsureFbParameterType(value);
		Remove((FbParameter)value);
	}

	public override void RemoveAt(int index)
	{
		if (index < 0 || index > Count)
		{
			throw new IndexOutOfRangeException("The specified index does not exist.");
		}
		FbParameter parameter = this[index];
		_parameters.RemoveAt(index);
		ReleaseParameter(parameter);
	}

	public override void RemoveAt(string parameterName)
	{
		RemoveAt(IndexOf(parameterName));
	}

	public void CopyTo(FbParameter[] array, int index)
	{
		_parameters.CopyTo(array, index);
	}

	public override void CopyTo(Array array, int index)
	{
		((ICollection)_parameters).CopyTo(array, index);
	}

	public override void Clear()
	{
		FbParameter[] array = _parameters.ToArray();
		_parameters.Clear();
		FbParameter[] array2 = array;
		foreach (FbParameter parameter in array2)
		{
			ReleaseParameter(parameter);
		}
	}

	public override IEnumerator GetEnumerator()
	{
		return _parameters.GetEnumerator();
	}

	protected override DbParameter GetParameter(string parameterName)
	{
		return this[parameterName];
	}

	protected override DbParameter GetParameter(int index)
	{
		return this[index];
	}

	protected override void SetParameter(int index, DbParameter value)
	{
		this[index] = (FbParameter)value;
	}

	protected override void SetParameter(string parameterName, DbParameter value)
	{
		this[parameterName] = (FbParameter)value;
	}

	internal void ParameterNameChanged()
	{
		_hasParameterWithNonAsciiName = null;
	}

	private string GenerateParameterName()
	{
		int index = Count + 1;
		string name;
		while (true)
		{
			name = "Parameter" + index.ToString(CultureInfo.InvariantCulture);
			if (!Contains(name))
			{
				break;
			}
			index++;
		}
		return name;
	}

	private void EnsureFbParameterType(object value)
	{
		if (!(value is FbParameter))
		{
			throw new InvalidCastException(string.Format("The parameter passed was not a {0}.", "FbParameter"));
		}
	}

	private void EnsureFbParameterAddOrInsert(FbParameter value)
	{
		if (value == null)
		{
			throw new ArgumentNullException();
		}
		if (value.Parent != null)
		{
			throw new ArgumentException(string.Format("The {0} specified in the value parameter is already added to this or another {1}.", "FbParameter", "FbParameterCollection"));
		}
		if (value.ParameterName == null || value.ParameterName.Length == 0)
		{
			value.ParameterName = GenerateParameterName();
		}
		else if (Contains(value.ParameterName))
		{
			throw new ArgumentException(string.Format("{0} already contains {1} with {2} '{3}'.", "FbParameterCollection", "FbParameter", "ParameterName", value.ParameterName));
		}
	}

	private void AttachParameter(FbParameter parameter)
	{
		parameter.Parent = this;
	}

	private void ReleaseParameter(FbParameter parameter)
	{
		parameter.Parent = null;
	}
}
