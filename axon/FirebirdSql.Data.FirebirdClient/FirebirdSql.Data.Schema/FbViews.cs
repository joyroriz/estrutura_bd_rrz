using System;
using System.Data;
using System.Globalization;
using System.Text;

namespace FirebirdSql.Data.Schema;

internal class FbViews : FbSchema
{
	protected override StringBuilder GetCommandText(string[] restrictions)
	{
		StringBuilder sql = new StringBuilder();
		StringBuilder where = new StringBuilder();
		sql.Append("SELECT\r\n\t\t\t\t\tnull AS VIEW_CATALOG,\r\n\t\t\t\t\tnull AS VIEW_SCHEMA,\r\n\t\t\t\t\trel.rdb$relation_name AS VIEW_NAME,\r\n\t\t\t\t\trel.rdb$system_flag AS IS_SYSTEM_VIEW,\r\n\t\t\t\t\trel.rdb$view_source AS DEFINITION,\r\n\t\t\t\t\trel.rdb$description AS DESCRIPTION\r\n\t\t\t\tFROM rdb$relations rel");
		where.Append("rel.rdb$view_source IS NOT NULL");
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
				where.AppendFormat(CultureInfo.CurrentUICulture, " AND rel.rdb$relation_name = @p{0}", new object[1] { index++ });
			}
		}
		if (where.Length > 0)
		{
			sql.AppendFormat(CultureInfo.CurrentUICulture, " WHERE {0} ", new object[1] { where.ToString() });
		}
		sql.Append(" ORDER BY rel.rdb$relation_name");
		return sql;
	}

	protected override DataTable ProcessResult(DataTable schema)
	{
		schema.BeginLoadData();
		foreach (DataRow row in schema.Rows)
		{
			if (row["IS_SYSTEM_VIEW"] == DBNull.Value || Convert.ToInt32(row["IS_SYSTEM_VIEW"], CultureInfo.InvariantCulture) == 0)
			{
				row["IS_SYSTEM_VIEW"] = false;
			}
			else
			{
				row["IS_SYSTEM_VIEW"] = true;
			}
		}
		schema.EndLoadData();
		schema.AcceptChanges();
		return schema;
	}
}
