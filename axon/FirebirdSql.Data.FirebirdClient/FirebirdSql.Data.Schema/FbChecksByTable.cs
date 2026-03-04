using System.Globalization;
using System.Text;

namespace FirebirdSql.Data.Schema;

internal class FbChecksByTable : FbSchema
{
	protected override StringBuilder GetCommandText(string[] restrictions)
	{
		StringBuilder sql = new StringBuilder();
		StringBuilder where = new StringBuilder();
		sql.Append("SELECT\r\n\t\t\t\t\tnull AS CONSTRAINT_CATALOG,\r\n\t\t\t\t\tnull AS CONSTRAINT_SCHEMA,\r\n\t\t\t\t\tchktb.rdb$constraint_name AS CONSTRAINT_NAME,\r\n\t\t\t\t\tchktb.rdb$relation_name AS TABLE_NAME,\r\n\t\t\t\t\ttrig.rdb$trigger_source AS CHECK_CLAUSULE,\r\n\t\t\t\t    trig.rdb$description AS DESCRIPTION\r\n\t\t\t\tFROM rdb$relation_constraints chktb\r\n\t\t\t\t    INNER JOIN rdb$check_constraints chk ON (chktb.rdb$constraint_name = chk.rdb$constraint_name AND chktb.rdb$constraint_type = 'CHECK')\r\n\t\t\t\t    INNER JOIN rdb$triggers trig ON chk.rdb$trigger_name = trig.rdb$trigger_name");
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
				where.AppendFormat(CultureInfo.CurrentUICulture, "chktb.rdb$constraint_name = @p{0}", new object[1] { index++ });
			}
		}
		if (where.Length > 0)
		{
			sql.AppendFormat(CultureInfo.CurrentUICulture, " WHERE {0} ", new object[1] { where.ToString() });
		}
		sql.Append(" ORDER BY chktb.rdb$relation_name, chktb.rdb$constraint_name");
		return sql;
	}
}
