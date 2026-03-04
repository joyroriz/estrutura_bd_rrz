using System;
using System.Data;
using System.Globalization;
using System.Text;

namespace FirebirdSql.Data.Schema;

internal class FbProcedures : FbSchema
{
	protected override StringBuilder GetCommandText(string[] restrictions)
	{
		StringBuilder sql = new StringBuilder();
		StringBuilder where = new StringBuilder();
		sql.Append("SELECT\r\n\t\t\t\t\tnull AS PROCEDURE_CATALOG,\r\n\t\t\t\t\tnull AS PROCEDURE_SCHEMA,\r\n\t\t\t\t\trdb$procedure_name AS PROCEDURE_NAME,\r\n\t\t\t\t\trdb$procedure_inputs AS INPUTS,\r\n\t\t\t\t\trdb$procedure_outputs AS OUTPUTS,\r\n\t\t\t\t\trdb$system_flag AS IS_SYSTEM_PROCEDURE,\r\n\t\t\t\t\trdb$procedure_source AS SOURCE,\r\n\t\t\t\t\trdb$description AS DESCRIPTION\r\n\t\t\t\tFROM rdb$procedures");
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
				where.AppendFormat(CultureInfo.CurrentUICulture, "rdb$procedure_name = @p{0}", new object[1] { index++ });
			}
		}
		if (where.Length > 0)
		{
			sql.AppendFormat(CultureInfo.CurrentUICulture, " WHERE {0} ", new object[1] { where.ToString() });
		}
		sql.Append(" ORDER BY rdb$procedure_name");
		return sql;
	}

	protected override DataTable ProcessResult(DataTable schema)
	{
		schema.BeginLoadData();
		foreach (DataRow row in schema.Rows)
		{
			if (row["INPUTS"] == DBNull.Value)
			{
				row["INPUTS"] = 0;
			}
			if (row["OUTPUTS"] == DBNull.Value)
			{
				row["OUTPUTS"] = 0;
			}
			if (row["IS_SYSTEM_PROCEDURE"] == DBNull.Value || Convert.ToInt32(row["IS_SYSTEM_PROCEDURE"], CultureInfo.InvariantCulture) == 0)
			{
				row["IS_SYSTEM_PROCEDURE"] = false;
			}
			else
			{
				row["IS_SYSTEM_PROCEDURE"] = true;
			}
		}
		schema.EndLoadData();
		schema.AcceptChanges();
		return schema;
	}
}
