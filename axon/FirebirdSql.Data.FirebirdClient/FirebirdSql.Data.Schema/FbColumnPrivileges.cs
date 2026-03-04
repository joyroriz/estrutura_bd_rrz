using System.Globalization;
using System.Text;

namespace FirebirdSql.Data.Schema;

internal class FbColumnPrivileges : FbSchema
{
	protected override StringBuilder GetCommandText(string[] restrictions)
	{
		StringBuilder sql = new StringBuilder();
		StringBuilder where = new StringBuilder();
		sql.Append("SELECT\r\n\t\t\t\t\tnull AS TABLE_CATALOG,\r\n\t\t\t\t\tnull AS TABLE_SCHEMA,\r\n\t\t\t\t\trdb$relation_name AS TABLE_NAME,\r\n\t\t\t\t\trdb$field_name AS COLUMN_NAME,\r\n\t\t\t\t\trdb$user AS GRANTEE,\r\n\t\t\t\t\trdb$grantor AS GRANTOR,\r\n\t\t\t\t\trdb$privilege AS PRIVILEGE,\r\n\t\t\t\t\trdb$grant_option AS WITH_GRANT\r\n\t\t\t\tFROM rdb$user_privileges");
		where.Append("rdb$object_type = 0");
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
				where.AppendFormat(CultureInfo.CurrentUICulture, " AND rdb$relation_name = @p{0}", new object[1] { index++ });
			}
			if (restrictions.Length >= 4 && restrictions[3] != null)
			{
				where.AppendFormat(CultureInfo.CurrentUICulture, " AND rdb$field_name = @p{0}", new object[1] { index++ });
			}
			if (restrictions.Length >= 6 && restrictions[5] != null)
			{
				where.AppendFormat(CultureInfo.CurrentUICulture, " AND rdb$grantor = @p{0}", new object[1] { index++ });
			}
			if (restrictions.Length >= 5 && restrictions[4] != null)
			{
				where.AppendFormat(CultureInfo.CurrentUICulture, " AND rdb$user = @p{0}", new object[1] { index++ });
			}
		}
		if (where.Length > 0)
		{
			sql.AppendFormat(CultureInfo.CurrentUICulture, " WHERE {0} ", new object[1] { where.ToString() });
		}
		sql.Append(" ORDER BY rdb$relation_name");
		return sql;
	}
}
