using System;
using System.Data;
using System.Data.Common;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Threading;
using FirebirdSql.Data.FirebirdClient;

namespace FirebirdSql.Data.Schema;

internal sealed class FbSchemaFactory
{
	private static readonly string ResourceName = "FirebirdSql.Data.Schema.FbMetaData.xml";

	private FbSchemaFactory()
	{
	}

	public static DataTable GetSchema(FbConnection connection, string collectionName, string[] restrictions)
	{
		string filter = $"CollectionName = '{collectionName}'";
		DataSet ds = new DataSet();
		using (Stream xmlStream = Assembly.GetExecutingAssembly().GetManifestResourceStream(ResourceName))
		{
			CultureInfo oldCulture = Thread.CurrentThread.CurrentCulture;
			try
			{
				Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
				ds.ReadXml(xmlStream);
			}
			finally
			{
				Thread.CurrentThread.CurrentCulture = oldCulture;
			}
		}
		DataRow[] collection = ds.Tables[DbMetaDataCollectionNames.MetaDataCollections].Select(filter);
		if (collection.Length != 1)
		{
			throw new NotSupportedException("Unsupported collection name.");
		}
		if (restrictions != null && restrictions.Length > (int)collection[0]["NumberOfRestrictions"])
		{
			throw new InvalidOperationException("The number of specified restrictions is not valid.");
		}
		if (ds.Tables[DbMetaDataCollectionNames.Restrictions].Select(filter).Length != (int)collection[0]["NumberOfRestrictions"])
		{
			throw new InvalidOperationException("Incorrect restriction definition.");
		}
		return collection[0]["PopulationMechanism"].ToString() switch
		{
			"PrepareCollection" => PrepareCollection(connection, collectionName, restrictions), 
			"DataTable" => ds.Tables[collection[0]["PopulationString"].ToString()].Copy(), 
			"SQLCommand" => SqlCommandSchema(connection, collectionName, restrictions), 
			_ => throw new NotSupportedException("Unsupported population mechanism"), 
		};
	}

	private static DataTable PrepareCollection(FbConnection connection, string collectionName, string[] restrictions)
	{
		FbSchema returnSchema = null;
		return (collectionName.ToLower(CultureInfo.InvariantCulture) switch
		{
			"charactersets" => new FbCharacterSets(), 
			"checkconstraints" => new FbCheckConstraints(), 
			"checkconstraintsbytable" => new FbChecksByTable(), 
			"collations" => new FbCollations(), 
			"columns" => new FbColumns(), 
			"columnprivileges" => new FbColumnPrivileges(), 
			"domains" => new FbDomains(), 
			"foreignkeycolumns" => new FbForeignKeyColumns(), 
			"foreignkeys" => new FbForeignKeys(), 
			"functions" => new FbFunctions(), 
			"generators" => new FbGenerators(), 
			"indexcolumns" => new FbIndexColumns(), 
			"indexes" => new FbIndexes(), 
			"primarykeys" => new FbPrimaryKeys(), 
			"procedures" => new FbProcedures(), 
			"procedureparameters" => new FbProcedureParameters(), 
			"procedureprivileges" => new FbProcedurePrivilegesSchema(), 
			"roles" => new FbRoles(), 
			"tables" => new FbTables(), 
			"tableconstraints" => new FbTableConstraints(), 
			"tableprivileges" => new FbTablePrivileges(), 
			"triggers" => new FbTriggers(), 
			"uniquekeys" => new FbUniqueKeys(), 
			"viewcolumns" => new FbViewColumns(), 
			"views" => new FbViews(), 
			"viewprivileges" => new FbViewPrivileges(), 
			_ => throw new NotSupportedException("The specified metadata collection is not supported."), 
		}).GetSchema(connection, collectionName, restrictions);
	}

	private static DataTable SqlCommandSchema(FbConnection connection, string collectionName, string[] restrictions)
	{
		throw new NotImplementedException();
	}
}
