using System.Globalization;

namespace FirebirdSql.Data.Entity;

internal class FirstClause : ISqlFragment
{
	private ISqlFragment _firstCount;

	internal ISqlFragment FirstCount => _firstCount;

	internal FirstClause(ISqlFragment firstCount)
	{
		_firstCount = firstCount;
	}

	internal FirstClause(int firstCount)
	{
		SqlBuilder sqlBuilder = new SqlBuilder();
		sqlBuilder.Append(firstCount.ToString(CultureInfo.InvariantCulture));
		_firstCount = sqlBuilder;
	}

	public void WriteSql(SqlWriter writer, SqlGenerator sqlGenerator)
	{
		writer.Write("FIRST (");
		FirstCount.WriteSql(writer, sqlGenerator);
		writer.Write(")");
		writer.Write(" ");
	}
}
