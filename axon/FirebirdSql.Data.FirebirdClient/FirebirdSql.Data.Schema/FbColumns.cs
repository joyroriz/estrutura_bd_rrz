using System;
using System.Data;
using System.Globalization;
using System.Text;
using FirebirdSql.Data.Common;
using FirebirdSql.Data.FirebirdClient;

namespace FirebirdSql.Data.Schema;

internal class FbColumns : FbSchema
{
	protected override StringBuilder GetCommandText(string[] restrictions)
	{
		StringBuilder sql = new StringBuilder();
		StringBuilder where = new StringBuilder();
		sql.Append("SELECT\r\n\t\t\t\t\tnull AS TABLE_CATALOG,\r\n\t\t\t\t\tnull AS TABLE_SCHEMA,\r\n\t\t\t\t\trfr.rdb$relation_name AS TABLE_NAME,\r\n\t\t\t\t\trfr.rdb$field_name AS COLUMN_NAME,\r\n\t\t\t\t    null AS COLUMN_DATA_TYPE,\r\n\t\t\t\t    fld.rdb$field_sub_type AS COLUMN_SUB_TYPE,\r\n\t\t\t\t\tCAST(fld.rdb$field_length AS integer) AS COLUMN_SIZE,\r\n\t\t\t\t\tCAST(fld.rdb$field_precision AS integer) AS NUMERIC_PRECISION,\r\n\t\t\t\t\tCAST(fld.rdb$field_scale AS integer) AS NUMERIC_SCALE,\r\n\t\t\t\t\tCAST(fld.rdb$character_length AS integer) AS CHARACTER_MAX_LENGTH,\r\n\t\t\t\t\tCAST(fld.rdb$field_length AS integer) AS CHARACTER_OCTET_LENGTH,\r\n\t\t\t\t\trfr.rdb$field_position AS ORDINAL_POSITION,\r\n\t\t\t\t\tnull AS DOMAIN_CATALOG,\r\n\t\t\t\t\tnull AS DOMAIN_SCHEMA,\r\n\t\t\t\t\trfr.rdb$field_source AS DOMAIN_NAME,\r\n\t\t\t\t\tnull AS SYSTEM_DATA_TYPE,\r\n\t\t\t\t\trfr.rdb$default_source AS COLUMN_DEFAULT,\r\n\t\t\t\t    fld.rdb$computed_source AS COMPUTED_SOURCE,\r\n\t\t\t\t\tfld.rdb$dimensions AS COLUMN_ARRAY,\r\n\t\t\t\t\tcoalesce(fld.rdb$null_flag, rfr.rdb$null_flag) AS COLUMN_NULLABLE,\r\n\t\t\t\t    0 AS IS_READONLY,\r\n\t\t\t\t\tfld.rdb$field_type AS FIELD_TYPE,\r\n\t\t\t\t\tnull AS CHARACTER_SET_CATALOG,\r\n\t\t\t\t\tnull AS CHARACTER_SET_SCHEMA,\r\n\t\t\t\t\tcs.rdb$character_set_name AS CHARACTER_SET_NAME,\r\n\t\t\t\t\tnull AS COLLATION_CATALOG,\r\n\t\t\t\t\tnull AS COLLATION_SCHEMA,\r\n\t\t\t\t\tcoll.rdb$collation_name AS COLLATION_NAME,\r\n\t\t\t\t\trfr.rdb$description AS DESCRIPTION\r\n\t\t\t\tFROM rdb$relation_fields rfr\r\n\t\t\t\t    LEFT JOIN rdb$fields fld ON rfr.rdb$field_source = fld.rdb$field_name\r\n\t\t\t\t    LEFT JOIN rdb$character_sets cs ON cs.rdb$character_set_id = fld.rdb$character_set_id\r\n\t\t\t\t    LEFT JOIN rdb$collations coll ON (coll.rdb$collation_id = fld.rdb$collation_id AND coll.rdb$character_set_id = fld.rdb$character_set_id)");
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
				where.AppendFormat(CultureInfo.CurrentUICulture, "rfr.rdb$relation_name = @p{0}", new object[1] { index++ });
			}
			if (restrictions.Length >= 4 && restrictions[3] != null)
			{
				if (where.Length > 0)
				{
					where.Append(" AND ");
				}
				where.AppendFormat(CultureInfo.CurrentUICulture, "rfr.rdb$field_name = @p{0}", new object[1] { index++ });
			}
		}
		if (where.Length > 0)
		{
			sql.AppendFormat(CultureInfo.CurrentUICulture, " WHERE {0} ", new object[1] { where.ToString() });
		}
		sql.Append(" ORDER BY rfr.rdb$relation_name, rfr.rdb$field_position");
		return sql;
	}

	protected override DataTable ProcessResult(DataTable schema)
	{
		schema.BeginLoadData();
		schema.Columns.Add("IS_NULLABLE", typeof(bool));
		schema.Columns.Add("IS_ARRAY", typeof(bool));
		foreach (DataRow row in schema.Rows)
		{
			int type = Convert.ToInt32(row["FIELD_TYPE"], CultureInfo.InvariantCulture);
			int subType = 0;
			if (row["COLUMN_SUB_TYPE"] != DBNull.Value)
			{
				subType = Convert.ToInt32(row["COLUMN_SUB_TYPE"], CultureInfo.InvariantCulture);
			}
			int scale = 0;
			if (row["NUMERIC_SCALE"] != DBNull.Value)
			{
				scale = Convert.ToInt32(row["NUMERIC_SCALE"], CultureInfo.InvariantCulture);
			}
			row["IS_NULLABLE"] = row["COLUMN_NULLABLE"] == DBNull.Value;
			row["IS_ARRAY"] = row["COLUMN_ARRAY"] != DBNull.Value;
			FbDbType dbType = (FbDbType)TypeHelper.GetDbDataTypeFromBlrType(type, subType, scale);
			row["COLUMN_DATA_TYPE"] = TypeHelper.GetDataTypeName((DbDataType)dbType).ToLower(CultureInfo.InvariantCulture);
			if (dbType == FbDbType.Binary || dbType == FbDbType.Text)
			{
				row["COLUMN_SIZE"] = int.MaxValue;
			}
			if (dbType == FbDbType.Char || dbType == FbDbType.VarChar)
			{
				row["COLUMN_SIZE"] = row["CHARACTER_MAX_LENGTH"];
			}
			else
			{
				row["CHARACTER_OCTET_LENGTH"] = 0;
			}
			if (row["NUMERIC_PRECISION"] == DBNull.Value)
			{
				row["NUMERIC_PRECISION"] = 0;
			}
			if ((dbType == FbDbType.Decimal || dbType == FbDbType.Numeric) && (row["NUMERIC_PRECISION"] == DBNull.Value || Convert.ToInt32(row["NUMERIC_PRECISION"]) == 0))
			{
				row["NUMERIC_PRECISION"] = row["COLUMN_SIZE"];
			}
			row["NUMERIC_SCALE"] = -1 * scale;
			string domainName = row["DOMAIN_NAME"].ToString();
			if (domainName != null && domainName.StartsWith("RDB$"))
			{
				row["DOMAIN_NAME"] = null;
			}
		}
		schema.EndLoadData();
		schema.AcceptChanges();
		schema.Columns.Remove("COLUMN_NULLABLE");
		schema.Columns.Remove("COLUMN_ARRAY");
		schema.Columns.Remove("FIELD_TYPE");
		schema.Columns.Remove("CHARACTER_MAX_LENGTH");
		return schema;
	}
}
