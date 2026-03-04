using System.Globalization;
using System.Text;

namespace FirebirdSql.Data.Schema;

internal class FbTableConstraints : FbSchema
{
	protected override StringBuilder GetCommandText(string[] restrictions)
	{
		StringBuilder sql = new StringBuilder();
		StringBuilder where = new StringBuilder();
		sql.Append("SELECT\r\n\t\t\t\t\tnull AS CONSTRAINT_CATALOG,\r\n\t\t\t\t\tnull AS CONSTRAINT_SCHEMA,\r\n\t\t\t\t\trc.rdb$constraint_name AS CONSTRAINT_NAME,\r\n\t\t\t\t\tnull AS TABLE_CATALOG,\r\n\t\t\t\t\tnull AS TABLE_SCHEMA,\r\n\t\t\t\t\trc.rdb$relation_name AS TABLE_NAME,\r\n\t\t\t\t\trc.rdb$constraint_type AS CONSTRAINT_TYPE,\r\n\t\t\t\t    rc.rdb$deferrable AS IS_DEFERRABLE,\r\n\t\t\t\t    rc.rdb$initially_deferred AS INITIALLY_DEFERRED\r\n\t\t\t\tFROM rdb$relation_constraints rc");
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
				if (where.Length > 0)
				{
					where.Append(" AND ");
				}
				where.AppendFormat(CultureInfo.CurrentUICulture, "rc.rdb$constraint_name = @p{0}", new object[1] { index++ });
			}
			if (restrictions.Length >= 4)
			{
				_ = restrictions[3];
			}
			if (restrictions.Length >= 5)
			{
				_ = restrictions[4];
			}
			if (restrictions.Length >= 6 && restrictions[5] != null)
			{
				if (where.Length > 0)
				{
					where.Append(" AND ");
				}
				where.AppendFormat(CultureInfo.CurrentUICulture, "rc.rdb$relation_name = @p{0}", new object[1] { index++ });
			}
			if (restrictions.Length >= 7 && restrictions[6] != null)
			{
				if (where.Length > 0)
				{
					where.Append(" AND ");
				}
				where.AppendFormat(CultureInfo.CurrentUICulture, "rc.rdb$constraint_type = @p{0}", new object[1] { index++ });
			}
		}
		if (where.Length > 0)
		{
			sql.AppendFormat(CultureInfo.CurrentUICulture, " WHERE {0} ", new object[1] { where.ToString() });
		}
		sql.Append(" ORDER BY rc.rdb$relation_name, rc.rdb$constraint_name");
		return sql;
	}

	protected override string[] ParseRestrictions(string[] restrictions)
	{
		if (restrictions != null && restrictions.Length == 7 && restrictions[6] != null)
		{
			switch (restrictions[6].ToString().ToUpper(CultureInfo.InvariantCulture))
			{
			case "UNIQUE":
				restrictions[3] = "u";
				break;
			case "PRIMARY KEY":
				restrictions[3] = "p";
				break;
			case "FOREIGN KEY":
				restrictions[3] = "f";
				break;
			case "CHECK":
				restrictions[3] = "c";
				break;
			}
		}
		return restrictions;
	}
}
