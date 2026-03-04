using System;
using System.Data;
using System.Globalization;
using System.Text;
using FirebirdSql.Data.Common;
using FirebirdSql.Data.FirebirdClient;

namespace FirebirdSql.Data.Schema;

internal class FbProcedureParameters : FbSchema
{
	protected override StringBuilder GetCommandText(string[] restrictions)
	{
		StringBuilder sql = new StringBuilder();
		StringBuilder where = new StringBuilder();
		sql.Append("SELECT\r\n\t\t\t\t\tnull AS PROCEDURE_CATALOG,\r\n\t\t\t\t\tnull AS PROCEDURE_SCHEMA,\r\n\t\t\t\t\tpp.rdb$procedure_name AS PROCEDURE_NAME,\r\n\t\t\t\t\tpp.rdb$parameter_name AS PARAMETER_NAME,\r\n\t\t\t\t\tnull AS PARAMETER_DATA_TYPE,\r\n\t\t\t\t\tfld.rdb$field_sub_type AS PARAMETER_SUB_TYPE,\r\n\t\t\t\t\tpp.rdb$parameter_number AS ORDINAL_POSITION,\r\n\t\t\t\t\tCAST(pp.rdb$parameter_type AS integer) AS PARAMETER_DIRECTION,\r\n\t\t\t\t\tCAST(fld.rdb$field_length AS integer) AS PARAMETER_SIZE,\r\n\t\t\t\t\tCAST(fld.rdb$field_precision AS integer) AS NUMERIC_PRECISION,\r\n\t\t\t\t\tCAST(fld.rdb$field_scale AS integer) AS NUMERIC_SCALE,\r\n\t\t\t\t\tCAST(fld.rdb$character_length AS integer) AS CHARACTER_MAX_LENGTH,\r\n\t\t\t\t\tCAST(fld.rdb$field_length AS integer) AS CHARACTER_OCTET_LENGTH,\r\n\t\t\t\t\tcoalesce(fld.rdb$null_flag, pp.rdb$null_flag) AS COLUMN_NULLABLE,\r\n\t\t\t\t\tnull AS CHARACTER_SET_CATALOG,\r\n\t\t\t\t\tnull AS CHARACTER_SET_SCHEMA,\r\n\t\t\t\t\tcs.rdb$character_set_name AS CHARACTER_SET_NAME,\r\n\t\t\t\t\tnull AS COLLATION_CATALOG,\r\n\t\t\t\t\tnull AS COLLATION_SCHEMA,\r\n\t\t\t\t\tcoll.rdb$collation_name AS COLLATION_NAME,\r\n\t\t\t\t\tnull AS COLLATION_CATALOG,\r\n\t\t\t\t\tnull AS COLLATION_SCHEMA,\r\n\t\t\t\t\tpp.rdb$description AS DESCRIPTION,\r\n\t\t\t\t\tfld.rdb$field_type AS FIELD_TYPE\r\n\t\t\t\tFROM rdb$procedure_parameters pp\r\n\t\t\t\t\tLEFT JOIN rdb$fields fld ON pp.rdb$field_source = fld.rdb$field_name\r\n\t\t\t\t\tLEFT JOIN rdb$character_sets cs ON cs.rdb$character_set_id = fld.rdb$character_set_id\r\n\t\t\t\t\tLEFT JOIN rdb$collations coll ON (coll.rdb$collation_id = fld.rdb$collation_id AND coll.rdb$character_set_id = fld.rdb$character_set_id)");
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
				where.AppendFormat(CultureInfo.CurrentCulture, "pp.rdb$procedure_name = @p{0}", new object[1] { index++ });
			}
			if (restrictions.Length >= 4 && restrictions[3] != null)
			{
				if (where.Length > 0)
				{
					where.Append(" AND ");
				}
				where.AppendFormat(CultureInfo.CurrentCulture, "pp.rdb$parameter_name = @p{0}", new object[1] { index++ });
			}
		}
		if (where.Length > 0)
		{
			sql.AppendFormat(CultureInfo.CurrentCulture, " WHERE {0} ", new object[1] { where.ToString() });
		}
		sql.Append(" ORDER BY pp.rdb$procedure_name, pp.rdb$parameter_type, pp.rdb$parameter_number");
		return sql;
	}

	protected override DataTable ProcessResult(DataTable schema)
	{
		schema.BeginLoadData();
		schema.Columns.Add("IS_NULLABLE", typeof(bool));
		foreach (DataRow row in schema.Rows)
		{
			int type = Convert.ToInt32(row["FIELD_TYPE"], CultureInfo.InvariantCulture);
			int subType = 0;
			if (row["PARAMETER_SUB_TYPE"] != DBNull.Value)
			{
				subType = Convert.ToInt32(row["PARAMETER_SUB_TYPE"], CultureInfo.InvariantCulture);
			}
			int scale = 0;
			if (row["NUMERIC_SCALE"] != DBNull.Value)
			{
				scale = Convert.ToInt32(row["NUMERIC_SCALE"], CultureInfo.InvariantCulture);
			}
			row["IS_NULLABLE"] = row["COLUMN_NULLABLE"] == DBNull.Value;
			FbDbType dbType = (FbDbType)TypeHelper.GetDbDataTypeFromBlrType(type, subType, scale);
			row["PARAMETER_DATA_TYPE"] = TypeHelper.GetDataTypeName((DbDataType)dbType).ToLower(CultureInfo.InvariantCulture);
			if (dbType == FbDbType.Char || dbType == FbDbType.VarChar)
			{
				row["PARAMETER_SIZE"] = row["CHARACTER_MAX_LENGTH"];
			}
			else
			{
				row["CHARACTER_OCTET_LENGTH"] = 0;
			}
			if (dbType == FbDbType.Binary || dbType == FbDbType.Text)
			{
				row["PARAMETER_SIZE"] = int.MaxValue;
			}
			if (row["NUMERIC_PRECISION"] == DBNull.Value)
			{
				row["NUMERIC_PRECISION"] = 0;
			}
			if ((dbType == FbDbType.Decimal || dbType == FbDbType.Numeric) && (row["NUMERIC_PRECISION"] == DBNull.Value || Convert.ToInt32(row["NUMERIC_PRECISION"]) == 0))
			{
				row["NUMERIC_PRECISION"] = row["PARAMETER_SIZE"];
			}
			row["NUMERIC_SCALE"] = -1 * scale;
			switch (Convert.ToInt32(row["PARAMETER_DIRECTION"], CultureInfo.InvariantCulture))
			{
			case 0:
				row["PARAMETER_DIRECTION"] = ParameterDirection.Input;
				break;
			case 1:
				row["PARAMETER_DIRECTION"] = ParameterDirection.Output;
				break;
			}
		}
		schema.EndLoadData();
		schema.AcceptChanges();
		schema.Columns.Remove("COLUMN_NULLABLE");
		schema.Columns.Remove("FIELD_TYPE");
		schema.Columns.Remove("CHARACTER_MAX_LENGTH");
		return schema;
	}
}
