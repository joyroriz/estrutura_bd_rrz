using System;
using System.Data;
using System.Data.Common;
using System.Globalization;
using System.Text;
using FirebirdSql.Data.FirebirdClient;

namespace FirebirdSql.Data.Schema;

internal abstract class FbSchema
{
	public FbSchema()
	{
	}

	protected abstract StringBuilder GetCommandText(string[] restrictions);

	public DataTable GetSchema(FbConnection connection, string collectionName, string[] restrictions)
	{
		DataTable dataTable = new DataTable(collectionName);
		using (FbCommand command = BuildCommand(connection, collectionName, ParseRestrictions(restrictions)))
		{
			using FbDataAdapter adapter = new FbDataAdapter(command);
			try
			{
				adapter.Fill(dataTable);
			}
			catch (Exception ex)
			{
				throw new FbException(ex.Message);
			}
		}
		TrimStringFields(dataTable);
		return ProcessResult(dataTable);
	}

	protected FbCommand BuildCommand(FbConnection connection, string collectionName, string[] restrictions)
	{
		string filter = $"CollectionName='{collectionName}'";
		StringBuilder commandText = GetCommandText(restrictions);
		DataRow[] restriction = connection.GetSchema(DbMetaDataCollectionNames.Restrictions).Select(filter);
		FbCommand command = new FbCommand(transaction: connection.InnerConnection.ActiveTransaction, cmdText: commandText.ToString(), connection: connection);
		if (restrictions != null && restrictions.Length != 0)
		{
			int index = 0;
			for (int i = 0; i < restrictions.Length; i++)
			{
				string rname = restriction[i]["RestrictionName"].ToString();
				if (restrictions[i] != null && !rname.EndsWith("Catalog") && !rname.EndsWith("Schema") && rname != "TableType")
				{
					string pname = string.Format(CultureInfo.CurrentUICulture, "@p{0}", new object[1] { index++ });
					command.Parameters.Add(pname, FbDbType.VarChar, 255).Value = restrictions[i];
				}
			}
		}
		return command;
	}

	protected virtual DataTable ProcessResult(DataTable schema)
	{
		return schema;
	}

	protected virtual string[] ParseRestrictions(string[] restrictions)
	{
		return restrictions;
	}

	private static void TrimStringFields(DataTable schema)
	{
		schema.BeginLoadData();
		foreach (DataRow row in schema.Rows)
		{
			for (int i = 0; i < schema.Columns.Count; i++)
			{
				if (!row.IsNull(schema.Columns[i]) && schema.Columns[i].DataType == typeof(string))
				{
					row[schema.Columns[i]] = row[schema.Columns[i]].ToString().Trim();
				}
			}
		}
		schema.EndLoadData();
		schema.AcceptChanges();
	}
}
