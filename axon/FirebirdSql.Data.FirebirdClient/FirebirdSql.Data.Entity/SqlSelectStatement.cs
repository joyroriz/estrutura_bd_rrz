using System.Collections.Generic;
using System.Globalization;

namespace FirebirdSql.Data.Entity;

internal sealed class SqlSelectStatement : ISqlFragment
{
	private bool _isDistinct;

	private List<Symbol> _allJoinExtents;

	private List<Symbol> _fromExtents;

	private Dictionary<Symbol, bool> _outerExtents;

	private FirstClause _first;

	private SkipClause _skip;

	private SqlBuilder _select = new SqlBuilder();

	private SqlBuilder _from = new SqlBuilder();

	private SqlBuilder _where;

	private SqlBuilder _groupBy;

	private SqlBuilder _orderBy;

	private bool _isTopMost;

	public SqlBuilder OrderBy
	{
		get
		{
			if (_orderBy == null)
			{
				_orderBy = new SqlBuilder();
			}
			return _orderBy;
		}
	}

	internal bool IsDistinct
	{
		get
		{
			return _isDistinct;
		}
		set
		{
			_isDistinct = value;
		}
	}

	internal List<Symbol> AllJoinExtents
	{
		get
		{
			return _allJoinExtents;
		}
		set
		{
			_allJoinExtents = value;
		}
	}

	internal List<Symbol> FromExtents
	{
		get
		{
			if (_fromExtents == null)
			{
				_fromExtents = new List<Symbol>();
			}
			return _fromExtents;
		}
	}

	internal Dictionary<Symbol, bool> OuterExtents
	{
		get
		{
			if (_outerExtents == null)
			{
				_outerExtents = new Dictionary<Symbol, bool>();
			}
			return _outerExtents;
		}
	}

	internal FirstClause First
	{
		get
		{
			return _first;
		}
		set
		{
			_first = value;
		}
	}

	internal SkipClause Skip
	{
		get
		{
			return _skip;
		}
		set
		{
			_skip = value;
		}
	}

	internal SqlBuilder Select => _select;

	internal SqlBuilder From => _from;

	internal SqlBuilder Where
	{
		get
		{
			if (_where == null)
			{
				_where = new SqlBuilder();
			}
			return _where;
		}
	}

	internal SqlBuilder GroupBy
	{
		get
		{
			if (_groupBy == null)
			{
				_groupBy = new SqlBuilder();
			}
			return _groupBy;
		}
	}

	internal bool IsTopMost
	{
		get
		{
			return _isTopMost;
		}
		set
		{
			_isTopMost = value;
		}
	}

	public void WriteSql(SqlWriter writer, SqlGenerator sqlGenerator)
	{
		List<string> outerExtentAliases = null;
		if (_outerExtents != null && 0 < _outerExtents.Count)
		{
			foreach (Symbol outerExtent in _outerExtents.Keys)
			{
				if (outerExtent is JoinSymbol joinSymbol)
				{
					foreach (Symbol symbol in joinSymbol.FlattenedExtentList)
					{
						if (outerExtentAliases == null)
						{
							outerExtentAliases = new List<string>();
						}
						outerExtentAliases.Add(symbol.NewName);
					}
				}
				else
				{
					if (outerExtentAliases == null)
					{
						outerExtentAliases = new List<string>();
					}
					outerExtentAliases.Add(outerExtent.NewName);
				}
			}
		}
		List<Symbol> extentList = AllJoinExtents ?? _fromExtents;
		if (extentList != null)
		{
			foreach (Symbol fromAlias in extentList)
			{
				if (outerExtentAliases != null && outerExtentAliases.Contains(fromAlias.Name))
				{
					int i = sqlGenerator.AllExtentNames[fromAlias.Name];
					string newName;
					do
					{
						i++;
						newName = fromAlias.Name + i.ToString(CultureInfo.InvariantCulture);
					}
					while (sqlGenerator.AllExtentNames.ContainsKey(newName));
					sqlGenerator.AllExtentNames[fromAlias.Name] = i;
					fromAlias.NewName = newName;
					sqlGenerator.AllExtentNames[newName] = 0;
				}
				if (outerExtentAliases == null)
				{
					outerExtentAliases = new List<string>();
				}
				outerExtentAliases.Add(fromAlias.NewName);
			}
		}
		writer.Indent++;
		writer.Write("SELECT ");
		if (IsDistinct)
		{
			writer.Write("DISTINCT ");
		}
		if (First != null)
		{
			First.WriteSql(writer, sqlGenerator);
		}
		if (Skip != null)
		{
			Skip.WriteSql(writer, sqlGenerator);
		}
		if (_select == null || Select.IsEmpty)
		{
			writer.Write("*");
		}
		else
		{
			Select.WriteSql(writer, sqlGenerator);
		}
		writer.WriteLine();
		writer.Write("FROM ");
		From.WriteSql(writer, sqlGenerator);
		if (_where != null && !Where.IsEmpty)
		{
			writer.WriteLine();
			writer.Write("WHERE ");
			Where.WriteSql(writer, sqlGenerator);
		}
		if (_groupBy != null && !GroupBy.IsEmpty)
		{
			writer.WriteLine();
			writer.Write("GROUP BY ");
			GroupBy.WriteSql(writer, sqlGenerator);
		}
		if (_orderBy != null && !OrderBy.IsEmpty && (IsTopMost || First != null || Skip != null))
		{
			writer.WriteLine();
			writer.Write("ORDER BY ");
			OrderBy.WriteSql(writer, sqlGenerator);
		}
		writer.Indent--;
	}
}
