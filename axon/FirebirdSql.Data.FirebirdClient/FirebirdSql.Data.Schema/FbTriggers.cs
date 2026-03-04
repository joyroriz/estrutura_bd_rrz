using System;
using System.Data;
using System.Globalization;
using System.Text;

namespace FirebirdSql.Data.Schema;

internal class FbTriggers : FbSchema
{
	protected override StringBuilder GetCommandText(string[] restrictions)
	{
		StringBuilder sql = new StringBuilder();
		StringBuilder where = new StringBuilder();
		sql.Append("SELECT\r\n\t\t\t\t\tnull AS TABLE_CATALOG,\r\n\t\t\t\t\tnull AS TABLE_SCHEMA,\r\n\t\t\t\t\trdb$relation_name AS TABLE_NAME,\r\n\t\t\t\t\trdb$trigger_name AS TRIGGER_NAME,\r\n\t\t\t\t\trdb$system_flag AS IS_SYSTEM_TRIGGER,\r\n\t\t\t\t\trdb$trigger_type AS TRIGGER_TYPE,\r\n\t\t\t\t\trdb$trigger_inactive AS IS_INACTIVE,\r\n\t\t\t\t\trdb$trigger_sequence AS SEQUENCE,\r\n\t\t\t\t\trdb$trigger_source AS SOURCE,\r\n\t\t\t\t\trdb$description AS DESCRIPTION\r\n\t\t\t\tFROM rdb$triggers");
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
				where.AppendFormat(CultureInfo.CurrentUICulture, "rdb$trigger_name = @p{0}", new object[1] { index++ });
			}
		}
		if (where.Length > 0)
		{
			sql.AppendFormat(CultureInfo.CurrentUICulture, " WHERE {0} ", new object[1] { where.ToString() });
		}
		sql.Append(" ORDER BY rdb$relation_name, rdb$trigger_name");
		return sql;
	}

	protected override DataTable ProcessResult(DataTable schema)
	{
		schema.BeginLoadData();
		foreach (DataRow row in schema.Rows)
		{
			if (row["IS_SYSTEM_TRIGGER"] == DBNull.Value || Convert.ToInt32(row["IS_SYSTEM_TRIGGER"], CultureInfo.InvariantCulture) == 0)
			{
				row["IS_SYSTEM_TRIGGER"] = false;
			}
			else
			{
				row["IS_SYSTEM_TRIGGER"] = true;
			}
		}
		schema.EndLoadData();
		schema.AcceptChanges();
		return schema;
	}
}
