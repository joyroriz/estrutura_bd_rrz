using System;
using System.Collections.Generic;
using System.Data.Metadata.Edm;
using System.Linq;
using System.Text;

namespace FirebirdSql.Data.Entity;

internal static class SsdlToFb
{
	private class GenerateColumnResult
	{
		public string ColumnName { get; set; }

		public IDictionary<string, string> ColumnComments { get; set; }
	}

	public static string Transform(StoreItemCollection storeItems, string providerManifestToken)
	{
		StringBuilder result = new StringBuilder();
		if (storeItems != null)
		{
			result.Append(string.Join(Environment.NewLine, Tables(storeItems)));
			result.AppendLine();
			result.Append(string.Join(Environment.NewLine, ForeignKeyConstraints(storeItems)));
			result.AppendLine();
		}
		return result.ToString();
	}

	private static IEnumerable<string> Tables(StoreItemCollection storeItems)
	{
		foreach (EntitySet entitySet in storeItems.GetItems<EntityContainer>()[0].BaseEntitySets.OfType<EntitySet>())
		{
			StringBuilder result = new StringBuilder();
			Dictionary<string, string> additionalColumnComments = new Dictionary<string, string>();
			result.AppendFormat("RECREATE TABLE {0} (", SqlGenerator.QuoteIdentifier(MetadataHelpers.GetTableName(entitySet)));
			result.AppendLine();
			foreach (EdmProperty property in MetadataHelpers.GetProperties(entitySet.ElementType))
			{
				GenerateColumnResult column = GenerateColumn(property);
				result.Append("\t");
				result.Append(column.ColumnName);
				result.Append(",");
				result.AppendLine();
				foreach (KeyValuePair<string, string> item in column.ColumnComments)
				{
					additionalColumnComments.Add(item.Key, item.Value);
				}
			}
			result.AppendFormat("CONSTRAINT {0} PRIMARY KEY ({1})", SqlGenerator.QuoteIdentifier($"PK_{MetadataHelpers.GetTableName(entitySet)}"), string.Join(", ", entitySet.ElementType.KeyMembers.Select((EdmMember pk) => SqlGenerator.QuoteIdentifier(pk.Name))));
			result.AppendLine();
			result.Append(");");
			result.AppendLine();
			foreach (string identity in from pk in entitySet.ElementType.KeyMembers
				where MetadataHelpers.IsStoreGeneratedIdentity(pk)
				select pk into i
				select i.Name)
			{
				additionalColumnComments.Add(identity, "#PK_GEN#");
			}
			foreach (KeyValuePair<string, string> comment in additionalColumnComments)
			{
				result.AppendFormat("COMMENT ON COLUMN {0}.{1} IS '{2}';", SqlGenerator.QuoteIdentifier(MetadataHelpers.GetTableName(entitySet)), SqlGenerator.QuoteIdentifier(comment.Key), comment.Value);
				result.AppendLine();
			}
			yield return result.ToString();
		}
	}

	private static IEnumerable<string> ForeignKeyConstraints(StoreItemCollection storeItems)
	{
		foreach (AssociationSet associationSet in storeItems.GetItems<EntityContainer>()[0].BaseEntitySets.OfType<AssociationSet>())
		{
			StringBuilder result = new StringBuilder();
			ReferentialConstraint constraint = associationSet.ElementType.ReferentialConstraints.Single();
			AssociationSetEnd end = associationSet.AssociationSetEnds[constraint.FromRole.Name];
			AssociationSetEnd end2 = associationSet.AssociationSetEnds[constraint.ToRole.Name];
			result.AppendFormat("ALTER TABLE {0} ADD CONSTRAINT {1} FOREIGN KEY ({2})", SqlGenerator.QuoteIdentifier(MetadataHelpers.GetTableName(end2.EntitySet)), SqlGenerator.QuoteIdentifier($"FK_{associationSet.Name}"), string.Join(", ", constraint.ToProperties.Select((EdmProperty fk) => SqlGenerator.QuoteIdentifier(fk.Name))));
			result.AppendLine();
			result.AppendFormat("REFERENCES {0}({1})", SqlGenerator.QuoteIdentifier(MetadataHelpers.GetTableName(end.EntitySet)), string.Join(", ", constraint.FromProperties.Select((EdmProperty pk) => SqlGenerator.QuoteIdentifier(pk.Name))));
			result.AppendLine();
			result.AppendFormat("ON DELETE {0}", (end.CorrespondingAssociationEndMember.DeleteBehavior == OperationAction.Cascade) ? "CASCADE" : "NO ACTION");
			result.Append(";");
			yield return result.ToString();
		}
	}

	private static GenerateColumnResult GenerateColumn(EdmProperty property)
	{
		StringBuilder column = new StringBuilder();
		Dictionary<string, string> columnComments = new Dictionary<string, string>();
		column.Append(SqlGenerator.QuoteIdentifier(property.Name));
		column.Append(" ");
		column.Append(SqlGenerator.GetSqlPrimitiveType(property.TypeUsage));
		switch (MetadataHelpers.GetEdmType<PrimitiveType>(property.TypeUsage).PrimitiveTypeKind)
		{
		case PrimitiveTypeKind.Boolean:
			column.AppendFormat(" CHECK ({0} IN (1,0))", SqlGenerator.QuoteIdentifier(property.Name));
			columnComments.Add(property.Name, "#BOOL#");
			break;
		case PrimitiveTypeKind.Guid:
			columnComments.Add(property.Name, "#GUID#");
			break;
		}
		if (!property.Nullable)
		{
			column.Append(" NOT NULL");
		}
		return new GenerateColumnResult
		{
			ColumnName = column.ToString(),
			ColumnComments = columnComments
		};
	}
}
