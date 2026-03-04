using System.Globalization;
using System.Text;

namespace FirebirdSql.Data.Schema;

internal class FbViewPrivileges : FbSchema
{
	protected override StringBuilder GetCommandText(string[] restrictions)
	{
		StringBuilder sql = new StringBuilder();
		StringBuilder where = new StringBuilder();
		sql.Append("SELECT\r\n\t\t\t\t\tnull AS VIEW_CATALOG,\r\n\t\t\t\t\tnull AS VIEW_SCHEMA,\r\n\t\t\t\t\tpriv.rdb$relation_name AS VIEW_NAME,\r\n\t\t\t\t\tpriv.rdb$user AS GRANTEE,\r\n\t\t\t\t\tpriv.rdb$grantor AS GRANTOR,\r\n\t\t\t\t\tpriv.rdb$privilege AS PRIVILEGE,\r\n\t\t\t\t\tpriv.rdb$grant_option AS WITH_GRANT\r\n\t\t\t\tFROM rdb$user_privileges priv\r\n\t\t\t\t\tLEFT JOIN rdb$relations rel ON priv.rdb$relation_name = rel.rdb$relation_name");
		where.Append("priv.rdb$object_type = 0");
		where.Append(" AND rel.rdb$view_source IS NOT NULL");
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
				where.AppendFormat(CultureInfo.CurrentUICulture, " AND priv.rdb$relation_name = @p{0}", new object[1] { index++ });
			}
			if (restrictions.Length >= 4 && restrictions[3] != null)
			{
				where.AppendFormat(CultureInfo.CurrentUICulture, " AND priv.rdb$grantor = @p{0}", new object[1] { index++ });
			}
			if (restrictions.Length >= 5 && restrictions[4] != null)
			{
				where.AppendFormat(CultureInfo.CurrentUICulture, " AND priv.rdb$user = @p{0}", new object[1] { index++ });
			}
		}
		if (where.Length > 0)
		{
			sql.AppendFormat(CultureInfo.CurrentUICulture, " WHERE {0} ", new object[1] { where.ToString() });
		}
		sql.Append(" ORDER BY priv.rdb$relation_name, priv.rdb$user");
		return sql;
	}
}
