using System;
using System.Collections.Generic;
using System.Data.Metadata.Edm;

namespace FirebirdSql.Data.Entity;

internal sealed class JoinSymbol : Symbol
{
	private List<Symbol> _columnList;

	private List<Symbol> _extentList;

	private List<Symbol> _flattenedExtentList;

	private Dictionary<string, Symbol> _nameToExtent;

	private bool _isNestedJoin;

	internal List<Symbol> ColumnList
	{
		get
		{
			if (_columnList == null)
			{
				_columnList = new List<Symbol>();
			}
			return _columnList;
		}
		set
		{
			_columnList = value;
		}
	}

	internal List<Symbol> ExtentList => _extentList;

	internal List<Symbol> FlattenedExtentList
	{
		get
		{
			if (_flattenedExtentList == null)
			{
				_flattenedExtentList = new List<Symbol>();
			}
			return _flattenedExtentList;
		}
		set
		{
			_flattenedExtentList = value;
		}
	}

	internal Dictionary<string, Symbol> NameToExtent => _nameToExtent;

	internal bool IsNestedJoin
	{
		get
		{
			return _isNestedJoin;
		}
		set
		{
			_isNestedJoin = value;
		}
	}

	public JoinSymbol(string name, TypeUsage type, List<Symbol> extents)
		: base(name, type)
	{
		_extentList = new List<Symbol>(extents.Count);
		_nameToExtent = new Dictionary<string, Symbol>(extents.Count, StringComparer.OrdinalIgnoreCase);
		foreach (Symbol symbol in extents)
		{
			_nameToExtent[symbol.Name] = symbol;
			ExtentList.Add(symbol);
		}
	}
}
