using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;

namespace FirebirdSql.Data.FirebirdClient;

[Serializable]
[ListBindable(false)]
public sealed class FbErrorCollection : ICollection<FbError>, IEnumerable<FbError>, IEnumerable
{
	private List<FbError> _errors;

	public int Count => _errors.Count;

	public bool IsReadOnly => true;

	internal FbErrorCollection()
	{
		_errors = new List<FbError>();
	}

	internal int IndexOf(string errorMessage)
	{
		return _errors.FindIndex((FbError x) => string.Equals(x.Message, errorMessage, StringComparison.CurrentCultureIgnoreCase));
	}

	internal FbError Add(FbError error)
	{
		_errors.Add(error);
		return error;
	}

	internal FbError Add(string errorMessage, int number)
	{
		return Add(new FbError(errorMessage, number));
	}

	void ICollection<FbError>.Add(FbError item)
	{
		throw new NotSupportedException();
	}

	void ICollection<FbError>.Clear()
	{
		throw new NotSupportedException();
	}

	public bool Contains(FbError item)
	{
		return _errors.Contains(item);
	}

	public void CopyTo(FbError[] array, int arrayIndex)
	{
		_errors.CopyTo(array, arrayIndex);
	}

	bool ICollection<FbError>.Remove(FbError item)
	{
		throw new NotSupportedException();
	}

	public IEnumerator<FbError> GetEnumerator()
	{
		return _errors.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
