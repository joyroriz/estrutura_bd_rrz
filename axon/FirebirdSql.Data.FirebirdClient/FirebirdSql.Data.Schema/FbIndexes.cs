using System;
using System.Data;
using System.Globalization;
using System.Text;

namespace FirebirdSql.Data.Schema;

internal class FbIndexes : FbSchema
{
	protected override StringBuilder GetCommandText(string[] restrictions)
	{
		StringBuilder sql = new StringBuilder();
		StringBuilder where = new StringBuilder();
		sql.Append("SELECT\r\n\t\t\t\t\tnull AS TABLE_CATALOG,\r\n\t\t\t\t\tnull AS TABLE_SCHEMA,\r\n\t\t\t\t\tidx.rdb$relation_name AS TABLE_NAME,\r\n\t\t\t\t\tidx.rdb$index_name AS INDEX_NAME,\r\n\t\t\t\t\tidx.rdb$index_inactive AS IS_INACTIVE,\r\n\t\t\t\t\tidx.rdb$unique_flag AS IS_UNIQUE,\r\n\t\t\t\t    (SELECT COUNT(*) FROM rdb$relation_constraints rel\r\n\t\t\t\t    WHERE rel.rdb$constraint_type = 'PRIMARY KEY' AND rel.rdb$index_name = idx.rdb$index_name AND rel.rdb$relation_name = idx.rdb$relation_name) as PRIMARY_KEY,\r\n\t\t\t\t\t(SELECT COUNT(*) FROM rdb$relation_constraints rel\r\n\t\t\t\t\tWHERE rel.rdb$constraint_type = 'UNIQUE' AND rel.rdb$index_name = idx.rdb$index_name AND rel.rdb$relation_name = idx.rdb$relation_name) as UNIQUE_KEY,\r\n\t\t\t\t\tidx.rdb$system_flag AS IS_SYSTEM_INDEX,\r\n\t\t\t\t\tidx.rdb$index_type AS INDEX_TYPE,\r\n\t\t\t\t\tidx.rdb$description AS DESCRIPTION\r\n\t\t\t\tFROM rdb$indices idx");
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
				where.AppendFormat(CultureInfo.CurrentCulture, "idx.rdb$relation_name = @p{0}", new object[1] { index++ });
			}
			if (restrictions.Length >= 4 && restrictions[3] != null)
			{
				if (where.Length > 0)
				{
					where.Append(" AND ");
				}
				where.AppendFormat(CultureInfo.CurrentCulture, "idx.rdb$index_name = @p{0}", new object[1] { index++ });
			}
		}
		if (where.Length > 0)
		{
			sql.AppendFormat(CultureInfo.CurrentCulture, " WHERE {0} ", new object[1] { where.ToString() });
		}
		sql.Append(" ORDER BY idx.rdb$relation_name, idx.rdb$index_name");
		return sql;
	}

	protected override DataTable ProcessResult(DataTable schema)
	{
		schema.BeginLoadData();
		schema.Columns.Add("IS_PRIMARY", typeof(bool));
		foreach (DataRow row in schema.Rows)
		{
			row["IS_UNIQUE"] = row["IS_UNIQUE"] != DBNull.Value && Convert.ToInt32(row["IS_UNIQUE"], CultureInfo.InvariantCulture) != 0;
			row["IS_PRIMARY"] = row["PRIMARY_KEY"] != DBNull.Value && Convert.ToInt32(row["PRIMARY_KEY"], CultureInfo.InvariantCulture) != 0;
			row["IS_INACTIVE"] = row["IS_INACTIVE"] != DBNull.Value && Convert.ToInt32(row["IS_INACTIVE"], CultureInfo.InvariantCulture) != 0;
			row["IS_SYSTEM_INDEX"] = row["IS_SYSTEM_INDEX"] != DBNull.Value && Convert.ToInt32(row["IS_SYSTEM_INDEX"], CultureInfo.InvariantCulture) != 0;
		}
		schema.EndLoadData();
		schema.AcceptChanges();
		schema.Columns.Remove("PRIMARY_KEY");
		return schema;
	}
}
