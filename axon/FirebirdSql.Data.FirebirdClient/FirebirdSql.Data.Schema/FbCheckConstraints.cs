using System.Globalization;
using System.Text;

namespace FirebirdSql.Data.Schema;

internal class FbCheckConstraints : FbSchema
{
	protected override StringBuilder GetCommandText(string[] restrictions)
	{
		StringBuilder sql = new StringBuilder();
		StringBuilder where = new StringBuilder();
		sql.Append("SELECT\r\n\t\t\t\t\tnull AS CONSTRAINT_CATALOG,\r\n\t\t\t\t\tnull AS CONSTRAINT_SCHEMA,\r\n\t\t\t\t\tchk.rdb$constraint_name AS CONSTRAINT_NAME,\r\n\t\t\t\t\ttrig.rdb$trigger_source AS CHECK_CLAUSULE,\r\n\t\t\t\t    trig.rdb$description AS DESCRIPTION\r\n\t\t\t\tFROM rdb$check_constraints chk\r\n\t\t\t\t    INNER JOIN rdb$triggers trig ON chk.rdb$trigger_name = trig.rdb$trigger_name");
		if (restrictions != null)
		{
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
				where.Append("chk.rdb$constraint_name = @p0");
			}
		}
		if (where.Length > 0)
		{
			sql.AppendFormat(CultureInfo.CurrentUICulture, " WHERE {0}", new object[1] { where.ToString() });
		}
		sql.Append(" ORDER BY chk.rdb$constraint_name");
		return sql;
	}
}
