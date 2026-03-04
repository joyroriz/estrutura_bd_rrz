using System.Globalization;

namespace FirebirdSql.Data.Entity;

internal class SkipClause : ISqlFragment
{
	private ISqlFragment _skipCount;

	internal ISqlFragment SkipCount => _skipCount;

	internal SkipClause(ISqlFragment skipCount)
	{
		_skipCount = skipCount;
	}

	internal SkipClause(int skipCount)
	{
		SqlBuilder sqlBuilder = new SqlBuilder();
		sqlBuilder.Append(skipCount.ToString(CultureInfo.InvariantCulture));
		_skipCount = sqlBuilder;
	}

	public void WriteSql(SqlWriter writer, SqlGenerator sqlGenerator)
	{
		writer.Write("SKIP (");
		SkipCount.WriteSql(writer, sqlGenerator);
		writer.Write(")");
		writer.Write(" ");
	}
}
