using System.Globalization;
using System.Text;

namespace FirebirdSql.Data.Schema;

internal class FbForeignKeyColumns : FbSchema
{
	protected override StringBuilder GetCommandText(string[] restrictions)
	{
		StringBuilder sql = new StringBuilder();
		StringBuilder where = new StringBuilder();
		sql.Append("SELECT\r\n\t\t\t\t\tnull AS CONSTRAINT_CATALOG,\r\n\t\t\t\t\tnull AS CONSTRAINT_SCHEMA,\r\n\t\t\t\t\tco.rdb$constraint_name AS CONSTRAINT_NAME,\r\n\t\t\t\t\tnull AS TABLE_CATALOG,\r\n\t\t\t\t\tnull AS TABLE_SCHEMA,\r\n\t\t\t\t\tco.rdb$relation_name AS TABLE_NAME,\r\n\t\t\t\t\tcoidxseg.rdb$field_name AS COLUMN_NAME,\r\n\t\t\t\t\tnull as REFERENCED_TABLE_CATALOG,\r\n\t\t\t\t\tnull as REFERENCED_TABLE_SCHEMA,\r\n\t\t\t\t\trefidx.rdb$relation_name as REFERENCED_TABLE_NAME,\r\n\t\t\t\t\trefidxseg.rdb$field_name AS REFERENCED_COLUMN_NAME,\r\n\t\t\t\t\tcoidxseg.rdb$field_position as ORDINAL_POSITION\r\n\t\t\t\tFROM rdb$relation_constraints co\r\n\t\t\t\t\tINNER JOIN rdb$ref_constraints ref ON co.rdb$constraint_name = ref.rdb$constraint_name\r\n\t\t\t\t\tINNER JOIN rdb$indices tempidx ON co.rdb$index_name = tempidx.rdb$index_name\r\n\t\t\t\t\tINNER JOIN rdb$index_segments coidxseg ON co.rdb$index_name = coidxseg.rdb$index_name\r\n\t\t\t\t\tINNER JOIN rdb$indices refidx ON refidx.rdb$index_name = tempidx.rdb$foreign_key\r\n\t\t\t\t\tINNER JOIN rdb$index_segments refidxseg ON refidxseg.rdb$index_name = refidx.rdb$index_name AND refidxseg.rdb$field_position = coidxseg.rdb$field_position");
		where.Append("co.rdb$constraint_type = 'FOREIGN KEY'");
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
				where.AppendFormat(CultureInfo.CurrentCulture, " AND co.rdb$relation_name = @p{0}", new object[1] { index++ });
			}
			if (restrictions.Length >= 4 && restrictions[3] != null)
			{
				where.AppendFormat(CultureInfo.CurrentCulture, " AND co.rdb$constraint_name = @p{0}", new object[1] { index++ });
			}
			if (restrictions.Length >= 5 && restrictions[4] != null)
			{
				where.AppendFormat(CultureInfo.CurrentCulture, " AND coidxseg.rdb$field_name = @p{0}", new object[1] { index++ });
			}
		}
		if (where.Length > 0)
		{
			sql.AppendFormat(CultureInfo.CurrentCulture, " WHERE {0} ", new object[1] { where.ToString() });
		}
		sql.Append(" ORDER BY co.rdb$constraint_name, coidxseg.rdb$field_position");
		return sql;
	}
}
