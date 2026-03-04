using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.Common.CommandTrees;
using System.Data.Metadata.Edm;
using System.Linq;
using FirebirdSql.Data.Entity;
using FirebirdSql.Data.Isql;
using FirebirdSql.Data.Services;

namespace FirebirdSql.Data.FirebirdClient;

public class FbProviderServices : DbProviderServices
{
	public const string ProviderInvariantName = "FirebirdSql.Data.FirebirdClient";

	public static readonly FbProviderServices Instance = new FbProviderServices();

	protected override DbCommandDefinition CreateDbCommandDefinition(DbProviderManifest manifest, DbCommandTree commandTree)
	{
		DbCommand prototype = CreateCommand(manifest, commandTree);
		return CreateCommandDefinition(prototype);
	}

	private DbCommand CreateCommand(DbProviderManifest manifest, DbCommandTree commandTree)
	{
		if (manifest == null)
		{
			throw new ArgumentNullException("manifest");
		}
		if (commandTree == null)
		{
			throw new ArgumentNullException("commandTree");
		}
		FbCommand command = FbCommand.CreateWithTypeCoercions(PrepareTypeCoercions(commandTree));
		command.CommandText = SqlGenerator.GenerateSql(commandTree, out var parameters, out var commandType);
		command.CommandType = commandType;
		EdmFunction function = null;
		if (commandTree is DbFunctionCommandTree)
		{
			function = ((DbFunctionCommandTree)commandTree).EdmFunction;
		}
		foreach (KeyValuePair<string, TypeUsage> queryParameter in commandTree.Parameters)
		{
			FunctionParameter functionParameter;
			FbParameter parameter2 = ((function == null || !function.Parameters.TryGetValue(queryParameter.Key, ignoreCase: false, out functionParameter)) ? CreateSqlParameter(queryParameter.Key, queryParameter.Value, ParameterMode.In, DBNull.Value) : CreateSqlParameter(functionParameter.Name, functionParameter.TypeUsage, functionParameter.Mode, DBNull.Value));
			command.Parameters.Add(parameter2);
		}
		if (parameters != null && 0 < parameters.Count)
		{
			if (!(commandTree is DbInsertCommandTree) && !(commandTree is DbUpdateCommandTree) && !(commandTree is DbDeleteCommandTree))
			{
				throw new InvalidOperationException("SqlGenParametersNotPermitted");
			}
			{
				foreach (DbParameter parameter in parameters)
				{
					command.Parameters.Add(parameter);
				}
				return command;
			}
		}
		return command;
	}

	protected override string GetDbProviderManifestToken(DbConnection connection)
	{
		try
		{
			Version serverVersion = null;
			serverVersion = ((connection.State != ConnectionState.Open) ? FbServerProperties.ParseServerVersion(new FbServerProperties
			{
				ConnectionString = connection.ConnectionString
			}.GetServerVersion()) : FbServerProperties.ParseServerVersion(connection.ServerVersion));
			return serverVersion.ToString(2);
		}
		catch (Exception ex)
		{
			throw new InvalidOperationException("Could not retrieve storage version.", ex);
		}
	}

	protected override DbProviderManifest GetDbProviderManifest(string versionHint)
	{
		if (string.IsNullOrEmpty(versionHint))
		{
			throw new ArgumentException("Could not determine store version; a valid store connection or a version hint is required.");
		}
		return new FbProviderManifest(versionHint);
	}

	internal static FbParameter CreateSqlParameter(string name, TypeUsage type, ParameterMode mode, object value)
	{
		FbParameter result = new FbParameter(name, value);
		ParameterDirection direction = MetadataHelpers.ParameterModeToParameterDirection(mode);
		if (result.Direction != direction)
		{
			result.Direction = direction;
		}
		bool isOutParam = mode != ParameterMode.In;
		int? size;
		FbDbType sqlDbType = GetSqlDbType(type, isOutParam, out size);
		if (result.FbDbType != sqlDbType)
		{
			result.FbDbType = sqlDbType;
		}
		if (size.HasValue && (isOutParam || result.Size != size.Value))
		{
			result.Size = size.Value;
		}
		bool isNullable = MetadataHelpers.IsNullable(type);
		if (isOutParam || isNullable != result.IsNullable)
		{
			result.IsNullable = isNullable;
		}
		return result;
	}

	private static FbDbType GetSqlDbType(TypeUsage type, bool isOutParam, out int? size)
	{
		PrimitiveTypeKind primitiveTypeKind = MetadataHelpers.GetPrimitiveTypeKind(type);
		size = null;
		switch (primitiveTypeKind)
		{
		case PrimitiveTypeKind.Boolean:
			return FbDbType.SmallInt;
		case PrimitiveTypeKind.Int16:
			return FbDbType.SmallInt;
		case PrimitiveTypeKind.Int32:
			return FbDbType.Integer;
		case PrimitiveTypeKind.Int64:
			return FbDbType.BigInt;
		case PrimitiveTypeKind.Double:
			return FbDbType.Double;
		case PrimitiveTypeKind.Single:
			return FbDbType.Float;
		case PrimitiveTypeKind.Decimal:
			return FbDbType.Decimal;
		case PrimitiveTypeKind.Binary:
			size = GetParameterSize(type, isOutParam);
			return GetBinaryDbType(type);
		case PrimitiveTypeKind.String:
			size = GetParameterSize(type, isOutParam);
			return GetStringDbType(type);
		case PrimitiveTypeKind.DateTime:
			return FbDbType.TimeStamp;
		case PrimitiveTypeKind.Time:
			return FbDbType.Time;
		case PrimitiveTypeKind.Guid:
			return FbDbType.Guid;
		default:
			throw new InvalidOperationException("unknown PrimitiveTypeKind " + primitiveTypeKind);
		}
	}

	private static int? GetParameterSize(TypeUsage type, bool isOutParam)
	{
		if (MetadataHelpers.TryGetMaxLength(type, out var maxLength))
		{
			return maxLength;
		}
		if (isOutParam)
		{
			return int.MaxValue;
		}
		return null;
	}

	private static FbDbType GetStringDbType(TypeUsage type)
	{
		if (!MetadataHelpers.TryGetIsFixedLength(type, out var fixedLength))
		{
			fixedLength = false;
		}
		if (!MetadataHelpers.TryGetIsUnicode(type, out var unicode))
		{
			unicode = true;
		}
		if (fixedLength)
		{
			return unicode ? FbDbType.Char : FbDbType.Char;
		}
		if (!MetadataHelpers.TryGetMaxLength(type, out var maxLength))
		{
			maxLength = (unicode ? 8191 : 32765);
		}
		if (!maxLength.HasValue || maxLength > (unicode ? 8191 : 32765))
		{
			return FbDbType.Text;
		}
		return unicode ? FbDbType.VarChar : FbDbType.VarChar;
	}

	private static FbDbType GetBinaryDbType(TypeUsage type)
	{
		return FbDbType.Binary;
	}

	private static Type[] PrepareTypeCoercions(DbCommandTree commandTree)
	{
		if (commandTree is DbQueryCommandTree queryTree && queryTree.Query is DbProjectExpression projectExpression && projectExpression.Projection.ResultType.EdmType is StructuralType resultsAsStructuralType)
		{
			return resultsAsStructuralType.Members.Select(ExtractExpectedTypeForCoercion).ToArray();
		}
		if (commandTree is DbFunctionCommandTree functionTree && functionTree.ResultType != null)
		{
			TypeUsage typeUsage = MetadataHelpers.GetElementTypeUsage(functionTree.ResultType);
			EdmType elementType = typeUsage.EdmType;
			if (MetadataHelpers.IsRowType(elementType))
			{
				return ((RowType)elementType).Members.Select(ExtractExpectedTypeForCoercion).ToArray();
			}
			if (MetadataHelpers.IsPrimitiveType(elementType))
			{
				return new Type[1] { MakeTypeCoercion(((PrimitiveType)elementType).ClrEquivalentType, typeUsage) };
			}
		}
		return null;
	}

	private static Type ExtractExpectedTypeForCoercion(EdmMember member)
	{
		return MakeTypeCoercion(((PrimitiveType)member.TypeUsage.EdmType).ClrEquivalentType, member.TypeUsage);
	}

	private static Type MakeTypeCoercion(Type type, TypeUsage typeUsage)
	{
		if (type.IsValueType && MetadataHelpers.IsNullable(typeUsage))
		{
			return typeof(Nullable<>).MakeGenericType(type);
		}
		return type;
	}

	protected override void DbCreateDatabase(DbConnection connection, int? commandTimeout, StoreItemCollection storeItemCollection)
	{
		FbConnection.CreateDatabase(connection.ConnectionString, 16384);
		FbScript fbScript = new FbScript(DbCreateDatabaseScript(GetDbProviderManifestToken(connection), storeItemCollection));
		fbScript.Parse();
		if (fbScript.Results.Any())
		{
			using (FbConnection fbConnection = new FbConnection(connection.ConnectionString))
			{
				FbBatchExecution fbBatchExecution = new FbBatchExecution(fbConnection);
				fbBatchExecution.AppendSqlStatements(fbScript);
				fbBatchExecution.Execute();
			}
		}
	}

	protected override string DbCreateDatabaseScript(string providerManifestToken, StoreItemCollection storeItemCollection)
	{
		return SsdlToFb.Transform(storeItemCollection, providerManifestToken);
	}

	protected override bool DbDatabaseExists(DbConnection connection, int? commandTimeout, StoreItemCollection storeItemCollection)
	{
		if (connection.State == ConnectionState.Open || connection.State == ConnectionState.Executing || connection.State == ConnectionState.Fetching)
		{
			return true;
		}
		try
		{
			connection.Open();
			return true;
		}
		catch
		{
			return false;
		}
		finally
		{
			try
			{
				connection.Close();
			}
			catch
			{
			}
		}
	}

	protected override void DbDeleteDatabase(DbConnection connection, int? commandTimeout, StoreItemCollection storeItemCollection)
	{
		FbConnection.DropDatabase(connection.ConnectionString);
	}
}
