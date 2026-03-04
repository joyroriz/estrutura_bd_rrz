using System;
using System.Data;
using System.Globalization;
using System.Text;

namespace FirebirdSql.Data.Schema;

internal class FbGenerators : FbSchema
{
	protected override StringBuilder GetCommandText(string[] restrictions)
	{
		StringBuilder sql = new StringBuilder();
		StringBuilder where = new StringBuilder();
		sql.Append("SELECT\r\n\t\t\t\t\tnull AS GENERATOR_CATALOG,\r\n\t\t\t\t\tnull AS GENERATOR_SCHEMA,\r\n\t\t\t\t\trdb$generator_name AS GENERATOR_NAME,\r\n\t\t\t\t\trdb$system_flag AS IS_SYSTEM_GENERATOR,\r\n\t\t\t\t\trdb$generator_id AS GENERATOR_ID\r\n\t\t\t\tFROM rdb$generators");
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
				where.AppendFormat(CultureInfo.CurrentCulture, "rdb$generator_name = @p{0}", new object[1] { index++ });
			}
			if (restrictions.Length >= 4 && restrictions[3] != null)
			{
				if (where.Length > 0)
				{
					where.Append(" AND ");
				}
				where.AppendFormat(CultureInfo.CurrentCulture, "rdb$system_flag = @p{0}", new object[1] { index++ });
			}
		}
		if (where.Length > 0)
		{
			sql.AppendFormat(CultureInfo.CurrentCulture, " WHERE {0} ", new object[1] { where.ToString() });
		}
		sql.Append(" ORDER BY rdb$generator_name");
		return sql;
	}

	protected override DataTable ProcessResult(DataTable schema)
	{
		schema.BeginLoadData();
		foreach (DataRow row in schema.Rows)
		{
			if (row["IS_SYSTEM_GENERATOR"] == DBNull.Value || Convert.ToInt32(row["IS_SYSTEM_GENERATOR"], CultureInfo.InvariantCulture) == 0)
			{
				row["IS_SYSTEM_GENERATOR"] = false;
			}
			else
			{
				row["IS_SYSTEM_GENERATOR"] = true;
			}
		}
		schema.EndLoadData();
		schema.AcceptChanges();
		return schema;
	}
}
