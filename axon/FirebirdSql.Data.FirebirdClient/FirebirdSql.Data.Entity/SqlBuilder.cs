using System;
using System.Collections.Generic;

namespace FirebirdSql.Data.Entity;

internal sealed class SqlBuilder : ISqlFragment
{
	private List<object> _sqlFragments;

	private List<object> SqlFragments
	{
		get
		{
			if (_sqlFragments == null)
			{
				_sqlFragments = new List<object>();
			}
			return _sqlFragments;
		}
	}

	public bool IsEmpty
	{
		get
		{
			if (_sqlFragments != null)
			{
				return _sqlFragments.Count == 0;
			}
			return true;
		}
	}

	public void Append(object s)
	{
		SqlFragments.Add(s);
	}

	public void AppendLine()
	{
		SqlFragments.Add(Environment.NewLine);
	}

	public void WriteSql(SqlWriter writer, SqlGenerator sqlGenerator)
	{
		if (_sqlFragments == null)
		{
			return;
		}
		foreach (object o in _sqlFragments)
		{
			if (o is string str)
			{
				writer.Write(str);
				continue;
			}
			if (o is ISqlFragment sqlFragment)
			{
				sqlFragment.WriteSql(writer, sqlGenerator);
				continue;
			}
			throw new InvalidOperationException();
		}
	}
}
