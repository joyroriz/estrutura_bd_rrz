using System.Collections.Generic;
using System.Data.Common;
using System.Data.Common.CommandTrees;
using System.Data.Metadata.Edm;
using System.Linq;
using System.Text;
using FirebirdSql.Data.FirebirdClient;

namespace FirebirdSql.Data.Entity;

internal static class DmlSqlGenerator
{
	private const int CommandTextBuilderInitialCapacity = 256;

	internal static string GenerateUpdateSql(DbUpdateCommandTree tree, out List<DbParameter> parameters, bool generateParameters = true)
	{
		StringBuilder commandText = new StringBuilder(256);
		ExpressionTranslator translator = new ExpressionTranslator(commandText, tree, tree.Returning != null, generateParameters);
		bool first = true;
		commandText.Append("UPDATE ");
		tree.Target.Expression.Accept(translator);
		commandText.AppendLine();
		commandText.Append("SET ");
		foreach (DbSetClause setClause in tree.SetClauses)
		{
			if (first)
			{
				first = false;
			}
			else
			{
				commandText.Append(", ");
			}
			setClause.Property.Accept(translator);
			commandText.Append(" = ");
			setClause.Value.Accept(translator);
			translator.RegisterMemberValue(setClause.Property, setClause.Value);
		}
		if (first)
		{
			EdmMember someColumn = ((DbScanExpression)tree.Target.Expression).Target.ElementType.Members.Last((EdmMember x) => !MetadataHelpers.IsStoreGenerated(x));
			commandText.AppendFormat("{0} = {0}", GenerateMemberSql(someColumn));
		}
		commandText.AppendLine();
		commandText.Append("WHERE ");
		tree.Predicate.Accept(translator);
		commandText.AppendLine();
		GenerateReturningSql(commandText, tree, translator, tree.Returning);
		parameters = translator.Parameters;
		return commandText.ToString();
	}

	internal static string GenerateDeleteSql(DbDeleteCommandTree tree, out List<DbParameter> parameters, bool generateParameters = true)
	{
		StringBuilder stringBuilder = new StringBuilder(256);
		ExpressionTranslator translator = new ExpressionTranslator(stringBuilder, tree, preserveMemberValues: false, generateParameters);
		stringBuilder.Append("DELETE FROM ");
		tree.Target.Expression.Accept(translator);
		stringBuilder.AppendLine();
		stringBuilder.Append("WHERE ");
		tree.Predicate.Accept(translator);
		parameters = translator.Parameters;
		return stringBuilder.ToString();
	}

	internal static string GenerateInsertSql(DbInsertCommandTree tree, out List<DbParameter> parameters, bool generateParameters = true)
	{
		StringBuilder commandText = new StringBuilder(256);
		ExpressionTranslator translator = new ExpressionTranslator(commandText, tree, tree.Returning != null, generateParameters);
		bool first = true;
		commandText.Append("INSERT INTO ");
		tree.Target.Expression.Accept(translator);
		if (tree.SetClauses.Any())
		{
			commandText.Append("(");
			foreach (DbSetClause setClause2 in tree.SetClauses)
			{
				if (first)
				{
					first = false;
				}
				else
				{
					commandText.Append(", ");
				}
				setClause2.Property.Accept(translator);
			}
			commandText.AppendLine(")");
			first = true;
			commandText.Append("VALUES (");
			foreach (DbSetClause setClause in tree.SetClauses)
			{
				if (first)
				{
					first = false;
				}
				else
				{
					commandText.Append(", ");
				}
				setClause.Value.Accept(translator);
				translator.RegisterMemberValue(setClause.Property, setClause.Value);
			}
			commandText.AppendLine(")");
		}
		else
		{
			commandText.AppendLine("DEFAULT VALUES");
		}
		GenerateReturningSql(commandText, tree, translator, tree.Returning);
		parameters = translator.Parameters;
		return commandText.ToString();
	}

	internal static string GenerateMemberSql(EdmMember member)
	{
		return SqlGenerator.QuoteIdentifier(member.Name);
	}

	private static void GenerateReturningSql(StringBuilder commandText, DbModificationCommandTree tree, ExpressionTranslator translator, DbExpression returning)
	{
		if (returning == null)
		{
			return;
		}
		EntitySetBase table = ((DbScanExpression)tree.Target.Expression).Target;
		IEnumerable<EdmMember> first = table.ElementType.Members.Where((EdmMember m) => MetadataHelpers.IsStoreGenerated(m));
		IEnumerable<EdmMember> second;
		if (tree is DbInsertCommandTree)
		{
			second = Enumerable.Empty<EdmMember>();
		}
		else
		{
			IEnumerable<EdmMember> keyMembers = table.ElementType.KeyMembers;
			second = keyMembers;
		}
		IEnumerable<EdmMember> columnsToFetch = first.Except(second);
		StringBuilder startBlock = new StringBuilder();
		string separator = string.Empty;
		startBlock.Append("EXECUTE BLOCK ");
		if (translator.Parameters.Any())
		{
			startBlock.AppendLine("(");
			separator = string.Empty;
			foreach (FbParameter param in translator.Parameters)
			{
				startBlock.Append(separator);
				startBlock.Append(param.ParameterName.Replace("@", string.Empty));
				startBlock.Append(" ");
				EdmMember member = translator.MemberValues.First((KeyValuePair<EdmMember, List<DbParameter>> m) => m.Value.Contains(param)).Key;
				startBlock.Append(SqlGenerator.GetSqlPrimitiveType(member.TypeUsage));
				if (param.FbDbType == FbDbType.VarChar || param.FbDbType == FbDbType.Char)
				{
					startBlock.Append(" CHARACTER SET UTF8");
				}
				startBlock.Append(" = ");
				startBlock.Append(param.ParameterName);
				separator = ", ";
			}
			startBlock.AppendLine();
			startBlock.Append(") ");
		}
		startBlock.AppendLine("RETURNS (");
		separator = string.Empty;
		foreach (EdmMember k in columnsToFetch)
		{
			startBlock.Append(separator);
			startBlock.Append(GenerateMemberSql(k));
			startBlock.Append(" ");
			startBlock.Append(SqlGenerator.GetSqlPrimitiveType(k.TypeUsage));
			separator = ", ";
		}
		startBlock.AppendLine(")");
		startBlock.AppendLine("AS BEGIN");
		string newCommand = ChangeParamsToPSQLParams(commandText.ToString(), translator.Parameters.Select((DbParameter p) => p.ParameterName).ToArray());
		commandText.Remove(0, commandText.Length);
		commandText.Insert(0, newCommand);
		commandText.Insert(0, startBlock.ToString());
		commandText.Append("RETURNING ");
		separator = string.Empty;
		foreach (EdmMember j in columnsToFetch)
		{
			commandText.Append(separator);
			commandText.Append(GenerateMemberSql(j));
			separator = ", ";
		}
		commandText.Append(" INTO ");
		separator = string.Empty;
		foreach (EdmMember i in columnsToFetch)
		{
			commandText.Append(separator);
			commandText.Append(":" + GenerateMemberSql(i));
			separator = ", ";
		}
		commandText.AppendLine(";");
		commandText.AppendLine("IF (ROW_COUNT > 0) THEN");
		commandText.AppendLine("  SUSPEND;");
		commandText.AppendLine("END");
	}

	private static string ChangeParamsToPSQLParams(string commandText, string[] parametersUsed)
	{
		StringBuilder command = new StringBuilder(commandText);
		foreach (string param in parametersUsed)
		{
			command.Replace(param, ":" + param.Remove(0, 1));
		}
		return command.ToString();
	}
}
