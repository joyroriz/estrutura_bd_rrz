using System;
using System.Data;
using System.Globalization;
using System.Text;

namespace FirebirdSql.Data.Schema;

internal class FbTables : FbSchema
{
	protected override StringBuilder GetCommandText(string[] restrictions)
	{
		StringBuilder sql = new StringBuilder();
		StringBuilder where = new StringBuilder();
		sql.Append("SELECT\r\n\t\t\t\t\tnull AS TABLE_CATALOG,\r\n\t\t\t\t\tnull AS TABLE_SCHEMA,\r\n\t\t\t\t\trdb$relation_name AS TABLE_NAME,\r\n\t\t\t\t\tnull AS TABLE_TYPE,\r\n\t\t\t\t\trdb$system_flag AS IS_SYSTEM_TABLE,\r\n\t\t\t\t\trdb$owner_name AS OWNER_NAME,\r\n\t\t\t\t\trdb$description AS DESCRIPTION,\r\n\t\t\t\t\trdb$view_source AS VIEW_SOURCE\r\n\t\t\t\tFROM rdb$relations");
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
				where.AppendFormat(CultureInfo.CurrentUICulture, "rdb$relation_name = @p{0}", new object[1] { index++ });
			}
			if (restrictions.Length >= 4 && restrictions[3] != null)
			{
				if (where.Length > 0)
				{
					where.Append(" AND ");
				}
				switch (restrictions[3].ToString())
				{
				case "VIEW":
					where.Append("rdb$view_source IS NOT NULL");
					break;
				case "SYSTEM TABLE":
					where.Append("rdb$view_source IS NULL and rdb$system_flag = 1");
					break;
				default:
					where.Append("rdb$view_source IS NULL and rdb$system_flag = 0");
					break;
				}
			}
		}
		if (where.Length > 0)
		{
			sql.AppendFormat(CultureInfo.CurrentUICulture, " WHERE {0} ", new object[1] { where.ToString() });
		}
		sql.Append(" ORDER BY rdb$system_flag, rdb$owner_name, rdb$relation_name");
		return sql;
	}

	protected override DataTable ProcessResult(DataTable schema)
	{
		schema.BeginLoadData();
		foreach (DataRow row in schema.Rows)
		{
			row["TABLE_TYPE"] = "TABLE";
			if (row["IS_SYSTEM_TABLE"] == DBNull.Value || Convert.ToInt32(row["IS_SYSTEM_TABLE"], CultureInfo.InvariantCulture) == 0)
			{
				row["IS_SYSTEM_TABLE"] = false;
			}
			else
			{
				row["IS_SYSTEM_TABLE"] = true;
				row["TABLE_TYPE"] = "SYSTEM_TABLE";
			}
			if (row["VIEW_SOURCE"] != null && row["VIEW_SOURCE"].ToString().Length > 0)
			{
				row["TABLE_TYPE"] = "VIEW";
			}
		}
		schema.EndLoadData();
		schema.AcceptChanges();
		schema.Columns.Remove("VIEW_SOURCE");
		return schema;
	}
}
