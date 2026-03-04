using System;
using System.Collections.Generic;
using System.Data.Metadata.Edm;
using System.Globalization;

namespace FirebirdSql.Data.Entity;

internal class Symbol : ISqlFragment
{
	private Dictionary<string, Symbol> _columns = new Dictionary<string, Symbol>(StringComparer.CurrentCultureIgnoreCase);

	private bool _needsRenaming;

	private bool _isUnnest;

	private string _name;

	private string _newName;

	private TypeUsage _type;

	public string Name => _name;

	public string NewName
	{
		get
		{
			return _newName;
		}
		set
		{
			_newName = value;
		}
	}

	internal Dictionary<string, Symbol> Columns => _columns;

	internal bool NeedsRenaming
	{
		get
		{
			return _needsRenaming;
		}
		set
		{
			_needsRenaming = value;
		}
	}

	internal bool IsUnnest
	{
		get
		{
			return _isUnnest;
		}
		set
		{
			_isUnnest = value;
		}
	}

	internal TypeUsage Type
	{
		get
		{
			return _type;
		}
		set
		{
			_type = value;
		}
	}

	public Symbol(string name, TypeUsage type)
	{
		_name = name;
		_newName = name;
		Type = type;
	}

	public void WriteSql(SqlWriter writer, SqlGenerator sqlGenerator)
	{
		if (NeedsRenaming)
		{
			int i = sqlGenerator.AllColumnNames[NewName];
			string newName;
			do
			{
				i++;
				newName = Name + i.ToString(CultureInfo.InvariantCulture);
			}
			while (sqlGenerator.AllColumnNames.ContainsKey(newName));
			sqlGenerator.AllColumnNames[NewName] = i;
			NeedsRenaming = false;
			NewName = newName;
			sqlGenerator.AllColumnNames[newName] = 0;
		}
		writer.Write(SqlGenerator.QuoteIdentifier(NewName));
	}
}
