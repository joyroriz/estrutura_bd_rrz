using System;
using System.Data;
using System.Globalization;
using System.Text;

namespace FirebirdSql.Data.Schema;

internal class FbFunctions : FbSchema
{
	protected override StringBuilder GetCommandText(string[] restrictions)
	{
		StringBuilder sql = new StringBuilder();
		StringBuilder where = new StringBuilder();
		sql.Append("SELECT\r\n\t\t\t\t\tnull AS FUNCTION_CATALOG,\r\n\t\t\t\t\tnull AS FUNCTION_SCHEMA,\r\n\t\t\t\t\trdb$function_name AS FUNCTION_NAME,\r\n\t\t\t\t\trdb$system_flag AS IS_SYSTEM_FUNCTION,\r\n\t\t\t\t\trdb$function_type AS FUNCTION_TYPE,\r\n\t\t\t\t\trdb$query_name AS QUERY_NAME,\r\n\t\t\t\t\trdb$module_name AS FUNCTION_MODULE_NAME,\r\n\t\t\t\t\trdb$entrypoint AS FUNCTION_ENTRY_POINT,\r\n\t\t\t\t\trdb$return_argument AS RETURN_ARGUMENT,\r\n\t\t\t\t\trdb$description AS DESCRIPTION\r\n\t\t\t\tFROM rdb$functions");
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
				where.AppendFormat(CultureInfo.CurrentCulture, "rdb$function_name = @p{0}", new object[1] { index++ });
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
		sql.Append(" ORDER BY rdb$function_name");
		return sql;
	}

	protected override DataTable ProcessResult(DataTable schema)
	{
		schema.BeginLoadData();
		foreach (DataRow row in schema.Rows)
		{
			if (row["IS_SYSTEM_FUNCTION"] == DBNull.Value || Convert.ToInt32(row["IS_SYSTEM_FUNCTION"], CultureInfo.InvariantCulture) == 0)
			{
				row["IS_SYSTEM_FUNCTION"] = false;
			}
			else
			{
				row["IS_SYSTEM_FUNCTION"] = true;
			}
		}
		schema.EndLoadData();
		schema.AcceptChanges();
		return schema;
	}
}
