using System.Globalization;
using System.Text;

namespace FirebirdSql.Data.Schema;

internal class FbCharacterSets : FbSchema
{
	protected override StringBuilder GetCommandText(string[] restrictions)
	{
		StringBuilder sql = new StringBuilder();
		StringBuilder where = new StringBuilder();
		sql.Append("SELECT\r\n\t\t\t\t\tnull AS CHARACTER_SET_CATALOG,\r\n\t\t\t\t\tnull AS CHARACTER_SET_SCHEMA,\r\n\t\t\t\t\trdb$character_set_name AS CHARACTER_SET_NAME,\r\n\t\t\t\t\trdb$character_set_id AS CHARACTER_SET_ID,\r\n\t\t\t\t    rdb$default_collate_name AS DEFAULT_COLLATION,\r\n\t\t\t\t    rdb$bytes_per_character AS BYTES_PER_CHARACTER,\r\n\t\t\t\t    rdb$description AS DESCRIPTION\r\n\t\t\t\t FROM rdb$character_sets");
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
				where.AppendFormat(CultureInfo.CurrentUICulture, "rdb$character_set_name = @p{0}", new object[1] { index++ });
			}
		}
		if (where.Length > 0)
		{
			sql.AppendFormat(CultureInfo.CurrentUICulture, " WHERE {0} ", new object[1] { where.ToString() });
		}
		sql.Append(" ORDER BY rdb$character_set_name");
		return sql;
	}
}
