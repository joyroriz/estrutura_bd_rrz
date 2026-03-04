using System.Globalization;
using System.Text;

namespace FirebirdSql.Data.Schema;

internal class FbPrimaryKeys : FbSchema
{
	protected override StringBuilder GetCommandText(string[] restrictions)
	{
		StringBuilder sql = new StringBuilder();
		StringBuilder where = new StringBuilder();
		sql.Append("SELECT\r\n\t\t\t\t\tnull AS TABLE_CATALOG,\r\n\t\t\t\t\tnull AS TABLE_SCHEMA,\r\n\t\t\t\t\trel.rdb$relation_name AS TABLE_NAME,\r\n\t\t\t\t\tseg.rdb$field_name AS COLUMN_NAME,\r\n\t\t\t\t\tseg.rdb$field_position AS ORDINAL_POSITION,\r\n\t\t\t\t\trel.rdb$constraint_name AS PK_NAME\r\n\t\t\t\tFROM rdb$relation_constraints rel\r\n\t\t\t\t\tLEFT JOIN rdb$indices idx ON rel.rdb$index_name = idx.rdb$index_name\r\n\t\t\t\t\tLEFT JOIN rdb$index_segments seg ON idx.rdb$index_name = seg.rdb$index_name");
		where.Append("rel.rdb$constraint_type = 'PRIMARY KEY'");
		if (restrictions != null)
		{
			int index = 0;
			if (restrictions.Length >= 1)
			{
				_ = restrictions[0];
			}
			if (restrictions.Length >= 2)
			{
				_ = restrictions[1];
			}
			if (restrictions.Length >= 3 && restrictions[2] != null)
			{
				where.AppendFormat(CultureInfo.CurrentCulture, " AND rel.rdb$relation_name = @p{0}", new object[1] { index++ });
			}
		}
		if (where.Length > 0)
		{
			sql.AppendFormat(CultureInfo.CurrentCulture, " WHERE {0} ", new object[1] { where.ToString() });
		}
		sql.Append(" ORDER BY rel.rdb$relation_name, rel.rdb$constraint_name, seg.rdb$field_position");
		return sql;
	}
}
