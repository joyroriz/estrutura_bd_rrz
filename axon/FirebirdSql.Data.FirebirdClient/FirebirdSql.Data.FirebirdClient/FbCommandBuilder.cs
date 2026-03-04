using System;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Globalization;

namespace FirebirdSql.Data.FirebirdClient;

public sealed class FbCommandBuilder : DbCommandBuilder
{
	private EventHandler<FbRowUpdatingEventArgs> _rowUpdatingHandler;

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string QuotePrefix
	{
		get
		{
			return base.QuotePrefix;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				base.QuotePrefix = value;
			}
			else
			{
				base.QuotePrefix = "\"";
			}
		}
	}

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string QuoteSuffix
	{
		get
		{
			return base.QuoteSuffix;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				base.QuoteSuffix = value;
			}
			else
			{
				base.QuoteSuffix = "\"";
			}
		}
	}

	[DefaultValue(null)]
	public new FbDataAdapter DataAdapter
	{
		get
		{
			return (FbDataAdapter)base.DataAdapter;
		}
		set
		{
			base.DataAdapter = value;
		}
	}

	public static void DeriveParameters(FbCommand command)
	{
		if (command.CommandType != CommandType.StoredProcedure)
		{
			throw new InvalidOperationException("DeriveParameters only supports CommandType.StoredProcedure.");
		}
		string spName = command.CommandText.Trim();
		string quotePrefix = "\"";
		string quoteSuffix = "\"";
		spName = ((!spName.StartsWith(quotePrefix) || !spName.EndsWith(quoteSuffix)) ? spName.ToUpper(CultureInfo.CurrentUICulture) : spName.Substring(1, spName.Length - 2));
		_ = string.Empty;
		command.Parameters.Clear();
		DataView dataTypes = command.Connection.GetSchema("DataTypes").DefaultView;
		DataTable spSchema = command.Connection.GetSchema("ProcedureParameters", new string[3] { null, null, spName });
		if (spSchema.Rows.Count == 0 && command.Connection.GetSchema("Procedures", new string[3] { null, null, spName }).Rows.Count == 0)
		{
			throw new InvalidOperationException("Stored procedure doesn't exist.");
		}
		foreach (DataRow row in spSchema.Rows)
		{
			dataTypes.RowFilter = string.Format(CultureInfo.CurrentUICulture, "TypeName = '{0}'", new object[1] { row["PARAMETER_DATA_TYPE"] });
			FbParameter parameter = command.Parameters.Add("@" + row["PARAMETER_NAME"].ToString().Trim(), FbDbType.VarChar);
			parameter.FbDbType = (FbDbType)dataTypes[0]["ProviderDbType"];
			parameter.Direction = (ParameterDirection)row["PARAMETER_DIRECTION"];
			parameter.Size = Convert.ToInt32(row["PARAMETER_SIZE"], CultureInfo.InvariantCulture);
			if (parameter.FbDbType == FbDbType.Decimal || parameter.FbDbType == FbDbType.Numeric)
			{
				if (row["NUMERIC_PRECISION"] != DBNull.Value)
				{
					parameter.Precision = Convert.ToByte(row["NUMERIC_PRECISION"], CultureInfo.InvariantCulture);
				}
				if (row["NUMERIC_SCALE"] != DBNull.Value)
				{
					parameter.Scale = Convert.ToByte(row["NUMERIC_SCALE"], CultureInfo.InvariantCulture);
				}
			}
		}
	}

	public FbCommandBuilder()
		: this(null)
	{
	}

	public FbCommandBuilder(FbDataAdapter adapter)
	{
		DataAdapter = adapter;
		QuotePrefix = "\"";
		QuoteSuffix = "\"";
		ConflictOption = ConflictOption.OverwriteChanges;
	}

	public new FbCommand GetInsertCommand()
	{
		return base.GetInsertCommand() as FbCommand;
	}

	public new FbCommand GetInsertCommand(bool useColumnsForParameterNames)
	{
		return base.GetInsertCommand(useColumnsForParameterNames) as FbCommand;
	}

	public new FbCommand GetUpdateCommand()
	{
		return base.GetUpdateCommand() as FbCommand;
	}

	public new FbCommand GetUpdateCommand(bool useColumnsForParameterNames)
	{
		return base.GetUpdateCommand(useColumnsForParameterNames) as FbCommand;
	}

	public new FbCommand GetDeleteCommand()
	{
		return base.GetDeleteCommand() as FbCommand;
	}

	public new FbCommand GetDeleteCommand(bool useColumnsForParameterNames)
	{
		return base.GetDeleteCommand(useColumnsForParameterNames) as FbCommand;
	}

	public override string QuoteIdentifier(string unquotedIdentifier)
	{
		if (unquotedIdentifier == null)
		{
			throw new ArgumentNullException("Unquoted identifier parameter cannot be null");
		}
		return $"{QuotePrefix}{unquotedIdentifier}{QuoteSuffix}";
	}

	public override string UnquoteIdentifier(string quotedIdentifier)
	{
		if (quotedIdentifier == null)
		{
			throw new ArgumentNullException("Quoted identifier parameter cannot be null");
		}
		string unquotedIdentifier = quotedIdentifier.Trim();
		if (unquotedIdentifier.StartsWith(QuotePrefix))
		{
			unquotedIdentifier = unquotedIdentifier.Remove(0, 1);
		}
		if (unquotedIdentifier.EndsWith(QuoteSuffix))
		{
			unquotedIdentifier = unquotedIdentifier.Remove(unquotedIdentifier.Length - 1, 1);
		}
		return unquotedIdentifier;
	}

	protected override void ApplyParameterInfo(DbParameter p, DataRow row, StatementType statementType, bool whereClause)
	{
		FbParameter parameter = (FbParameter)p;
		parameter.Size = int.Parse(row["ColumnSize"].ToString());
		if (row["NumericPrecision"] != DBNull.Value)
		{
			parameter.Precision = byte.Parse(row["NumericPrecision"].ToString());
		}
		if (row["NumericScale"] != DBNull.Value)
		{
			parameter.Scale = byte.Parse(row["NumericScale"].ToString());
		}
		parameter.FbDbType = (FbDbType)row["ProviderType"];
	}

	protected override string GetParameterName(int parameterOrdinal)
	{
		return $"@p{parameterOrdinal}";
	}

	protected override string GetParameterName(string parameterName)
	{
		return $"@{parameterName}";
	}

	protected override string GetParameterPlaceholder(int parameterOrdinal)
	{
		return GetParameterName(parameterOrdinal);
	}

	protected override void SetRowUpdatingHandler(DbDataAdapter adapter)
	{
		if (!(adapter is FbDataAdapter))
		{
			throw new InvalidOperationException("adapter needs to be a FbDataAdapter");
		}
		_rowUpdatingHandler = RowUpdatingHandler;
		((FbDataAdapter)adapter).RowUpdating += _rowUpdatingHandler;
	}

	private void RowUpdatingHandler(object sender, FbRowUpdatingEventArgs e)
	{
		RowUpdatingHandler(e);
	}
}
