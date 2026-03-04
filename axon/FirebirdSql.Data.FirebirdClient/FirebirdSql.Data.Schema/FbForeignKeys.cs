using System.Globalization;
using System.Text;

namespace FirebirdSql.Data.Schema;

internal class FbForeignKeys : FbSchema
{
	protected override StringBuilder GetCommandText(string[] restrictions)
	{
		StringBuilder sql = new StringBuilder();
		StringBuilder where = new StringBuilder();
		sql.Append("SELECT\r\n\t\t\t\t\tnull AS CONSTRAINT_CATALOG,\r\n\t\t\t\t\tnull AS CONSTRAINT_SCHEMA,\r\n\t\t\t\t\tco.rdb$constraint_name AS CONSTRAINT_NAME,\r\n\t\t\t\t\tnull AS TABLE_CATALOG,\r\n\t                null AS TABLE_SCHEMA,\r\n\t\t\t\t\tco.rdb$relation_name AS TABLE_NAME,\r\n\t\t\t\t\tnull as REFERENCED_TABLE_CATALOG,\r\n\t\t\t\t\tnull as REFERENCED_TABLE_SCHEMA,\r\n\t\t\t\t\trefidx.rdb$relation_name as REFERENCED_TABLE_NAME,\r\n\t\t\t\t\tco.rdb$deferrable AS IS_DEFERRABLE,\r\n\t\t\t\t\tco.rdb$initially_deferred AS INITIALLY_DEFERRED,\r\n\t\t\t\t\tref.rdb$match_option AS MATCH_OPTION,\r\n\t\t\t\t\tref.rdb$update_rule AS UPDATE_RULE,\r\n\t\t\t\t\tref.rdb$delete_rule AS DELETE_RULE,\r\n\t\t\t\t\tco.rdb$index_name as INDEX_NAME\r\n\t\t\t\tFROM rdb$relation_constraints co\r\n\t                INNER JOIN rdb$ref_constraints ref ON co.rdb$constraint_name = ref.rdb$constraint_name\r\n\t\t\t\t\tINNER JOIN rdb$indices tempidx ON co.rdb$index_name = tempidx.rdb$index_name\r\n\t\t\t\t\tINNER JOIN rdb$indices refidx ON refidx.rdb$index_name = tempidx.rdb$foreign_key");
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
				where.AppendFormat(CultureInfo.CurrentCulture, " AND rel.rdb$constraint_name = @p{0}", new object[1] { index++ });
			}
		}
		if (where.Length > 0)
		{
			sql.AppendFormat(CultureInfo.CurrentCulture, " WHERE {0} ", new object[1] { where.ToString() });
		}
		sql.Append(" ORDER BY co.rdb$relation_name, co.rdb$constraint_name");
		return sql;
	}
}
