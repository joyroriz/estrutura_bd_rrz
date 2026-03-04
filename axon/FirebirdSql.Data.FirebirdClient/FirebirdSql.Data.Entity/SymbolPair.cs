namespace FirebirdSql.Data.Entity;

internal class SymbolPair : ISqlFragment
{
	private Symbol _source;

	private Symbol _column;

	public Symbol Source
	{
		get
		{
			return _source;
		}
		set
		{
			_source = value;
		}
	}

	public Symbol Column
	{
		get
		{
			return _column;
		}
		set
		{
			_column = value;
		}
	}

	public SymbolPair(Symbol source, Symbol column)
	{
		Source = source;
		Column = column;
	}

	public void WriteSql(SqlWriter writer, SqlGenerator sqlGenerator)
	{
	}
}
