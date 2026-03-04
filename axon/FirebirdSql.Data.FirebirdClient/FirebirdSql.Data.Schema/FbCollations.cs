using System.Globalization;
using System.Text;

namespace FirebirdSql.Data.Schema;

internal class FbCollations : FbSchema
{
	protected override StringBuilder GetCommandText(string[] restrictions)
	{
		StringBuilder sql = new StringBuilder();
		StringBuilder where = new StringBuilder();
		sql.Append("SELECT\r\n\t\t\t\t\tnull AS COLLATION_CATALOG,\r\n\t\t\t\t\tnull AS COLLATION_SCHEMA,\r\n\t\t\t\t\tcoll.rdb$collation_name AS COLLATION_NAME,\r\n\t\t\t\t\tcs.rdb$character_set_name AS CHARACTER_SET_NAME,\r\n\t\t\t\t\tcoll.rdb$description AS DESCRIPTION\r\n\t\t\t\tFROM rdb$collations coll\r\n\t\t\t\t\tLEFT JOIN rdb$character_sets cs ON coll.rdb$character_set_id = cs.rdb$character_set_id");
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
				where.AppendFormat(CultureInfo.CurrentUICulture, "coll.rdb$collation_name = @p{0}", new object[1] { index++ });
			}
		}
		if (where.Length > 0)
		{
			sql.AppendFormat(CultureInfo.CurrentUICulture, " WHERE {0} ", new object[1] { where.ToString() });
		}
		sql.Append(" ORDER BY cs.rdb$character_set_name, coll.rdb$collation_name");
		return sql;
	}
}
