using System.Globalization;
using System.Text;

namespace FirebirdSql.Data.Schema;

internal class FbIndexColumns : FbSchema
{
	protected override StringBuilder GetCommandText(string[] restrictions)
	{
		StringBuilder sql = new StringBuilder();
		StringBuilder where = new StringBuilder();
		sql.Append("SELECT\r\n\t\t\t\t\tnull AS CONSTRAINT_CATALOG,\r\n\t\t\t\t\tnull AS CONSTRAINT_SCHEMA,\r\n\t\t\t\t\tidx.rdb$index_name AS CONSTRAINT_NAME,\r\n\t\t\t\t\tnull AS TABLE_CATALOG,\r\n\t\t\t\t\tnull AS TABLE_SCHEMA,\r\n\t\t\t\t\tidx.rdb$relation_name AS TABLE_NAME,\r\n\t\t\t\t\tseg.rdb$field_name AS COLUMN_NAME,\r\n\t\t\t\t\tseg.rdb$field_position AS ORDINAL_POSITION,\r\n\t\t\t\t\tidx.rdb$index_name AS INDEX_NAME\r\n\t\t\t\tFROM rdb$indices idx\r\n\t\t\t\t\tLEFT JOIN rdb$index_segments seg ON idx.rdb$index_name = seg.rdb$index_name");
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
				where.AppendFormat(CultureInfo.CurrentCulture, "idx.rdb$relation_name = @p{0}", new object[1] { index++ });
			}
			if (restrictions.Length >= 4 && restrictions[3] != null)
			{
				if (where.Length > 0)
				{
					where.Append(" AND ");
				}
				where.AppendFormat(CultureInfo.CurrentCulture, "idx.rdb$index_name = @p{0}", new object[1] { index++ });
			}
			if (restrictions.Length >= 5 && restrictions[4] != null)
			{
				if (where.Length > 0)
				{
					where.Append(" AND ");
				}
				where.AppendFormat(CultureInfo.CurrentCulture, "seg.rdb$field_name = @p{0}", new object[1] { index++ });
			}
		}
		if (where.Length > 0)
		{
			sql.AppendFormat(CultureInfo.CurrentCulture, " WHERE {0} ", new object[1] { where.ToString() });
		}
		sql.Append(" ORDER BY idx.rdb$relation_name, idx.rdb$index_name, seg.rdb$field_position");
		return sql;
	}
}
