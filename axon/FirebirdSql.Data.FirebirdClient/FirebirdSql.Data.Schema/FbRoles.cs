using System.Globalization;
using System.Text;

namespace FirebirdSql.Data.Schema;

internal class FbRoles : FbSchema
{
	protected override StringBuilder GetCommandText(string[] restrictions)
	{
		StringBuilder sql = new StringBuilder();
		StringBuilder where = new StringBuilder();
		sql.Append("SELECT\r\n\t\t\t\t\trdb$role_name AS ROLE_NAME,\r\n\t\t\t\t\trdb$owner_name AS OWNER_NAME\r\n\t\t\t\tFROM rdb$roles");
		if (restrictions != null)
		{
			int index = 0;
			if (restrictions.Length >= 1 && restrictions[0] != null)
			{
				where.AppendFormat(CultureInfo.CurrentUICulture, "rdb$role_name = @p{0}", new object[1] { index++ });
			}
		}
		if (where.Length > 0)
		{
			sql.AppendFormat(CultureInfo.CurrentUICulture, " WHERE {0} ", new object[1] { where.ToString() });
		}
		sql.Append(" ORDER BY rdb$role_name");
		return sql;
	}
}
