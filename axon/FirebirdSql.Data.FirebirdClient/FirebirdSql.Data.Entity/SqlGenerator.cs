using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.Common.CommandTrees;
using System.Data.Metadata.Edm;
using System.Globalization;
using System.Text;
using FirebirdSql.Data.Common;

namespace FirebirdSql.Data.Entity;

internal sealed class SqlGenerator : DbExpressionVisitor<ISqlFragment>
{
	private delegate ISqlFragment FunctionHandler(SqlGenerator sqlgen, DbFunctionExpression functionExpr);

	private Stack<SqlSelectStatement> _selectStatementStack;

	private Stack<bool> _isParentAJoinStack;

	private Dictionary<string, int> _allExtentNames;

	private Dictionary<string, int> _allColumnNames;

	private SymbolTable _symbolTable = new SymbolTable();

	private bool _isVarRefSingle;

	private bool _shouldHandleBoolComparison = true;

	private bool _shouldCastParameter = true;

	private Dictionary<string, string> _shortenedNames = new Dictionary<string, string>();

	private static readonly Dictionary<string, FunctionHandler> _builtInFunctionHandlers = InitializeBuiltInFunctionHandlers();

	private static readonly Dictionary<string, FunctionHandler> _canonicalFunctionHandlers = InitializeCanonicalFunctionHandlers();

	private static readonly Dictionary<string, string> _functionNameToOperatorDictionary = InitializeFunctionNameToOperatorDictionary();

	private static readonly char[] hexDigits = new char[16]
	{
		'0', '1', '2', '3', '4', '5', '6', '7', '8', '9',
		'A', 'B', 'C', 'D', 'E', 'F'
	};

	private SqlSelectStatement CurrentSelectStatement => _selectStatementStack.Peek();

	private bool IsParentAJoin
	{
		get
		{
			if (_isParentAJoinStack.Count != 0)
			{
				return _isParentAJoinStack.Peek();
			}
			return false;
		}
	}

	internal Dictionary<string, int> AllExtentNames => _allExtentNames;

	internal Dictionary<string, int> AllColumnNames => _allColumnNames;

	private static Dictionary<string, FunctionHandler> InitializeBuiltInFunctionHandlers()
	{
		return new Dictionary<string, FunctionHandler>(0, StringComparer.Ordinal);
	}

	private static Dictionary<string, FunctionHandler> InitializeCanonicalFunctionHandlers()
	{
		return new Dictionary<string, FunctionHandler>(StringComparer.Ordinal)
		{
			{ "NewGuid", HandleCanonicalFunctionNewGuid },
			{ "Abs", HandleCanonicalFunctionAbs },
			{ "Ceiling", HandleCanonicalFunctionCeiling },
			{ "Floor", HandleCanonicalFunctionFloor },
			{ "Power", HandleCanonicalFunctionPower },
			{ "Round", HandleCanonicalFunctionRound },
			{ "Truncate", HandleCanonicalFunctionTruncate },
			{ "Concat", HandleCanonicalConcatFunction },
			{ "Contains", HandleCanonicalContainsFunction },
			{ "EndsWith", HandleCanonicalEndsWithFunction },
			{ "IndexOf", HandleCanonicalFunctionIndexOf },
			{ "Length", HandleCanonicalFunctionLength },
			{ "ToLower", HandleCanonicalFunctionToLower },
			{ "ToUpper", HandleCanonicalFunctionToUpper },
			{ "Trim", HandleCanonicalFunctionTrim },
			{ "LTrim", HandleCanonicalFunctionLTrim },
			{ "RTrim", HandleCanonicalFunctionRTrim },
			{ "Left", HandleCanonicalFunctionLeft },
			{ "Right", HandleCanonicalFunctionRight },
			{ "Reverse", HandleCanonicalFunctionReverse },
			{ "Replace", HandleCanonicalFunctionReplace },
			{ "StartsWith", HandleCanonicalStartsWithFunction },
			{ "Substring", HandleCanonicalFunctionSubstring },
			{
				"AddNanoseconds",
				(SqlGenerator sqlgen, DbFunctionExpression e) => HandleCanonicalFunctionDateTimeAdd(sqlgen, e, null)
			},
			{
				"AddMicroseconds",
				(SqlGenerator sqlgen, DbFunctionExpression e) => HandleCanonicalFunctionDateTimeAdd(sqlgen, e, null)
			},
			{
				"AddMilliseconds",
				(SqlGenerator sqlgen, DbFunctionExpression e) => HandleCanonicalFunctionDateTimeAdd(sqlgen, e, "MILLISECOND")
			},
			{
				"AddSeconds",
				(SqlGenerator sqlgen, DbFunctionExpression e) => HandleCanonicalFunctionDateTimeAdd(sqlgen, e, "SECOND")
			},
			{
				"AddMinutes",
				(SqlGenerator sqlgen, DbFunctionExpression e) => HandleCanonicalFunctionDateTimeAdd(sqlgen, e, "MINUTE")
			},
			{
				"AddHours",
				(SqlGenerator sqlgen, DbFunctionExpression e) => HandleCanonicalFunctionDateTimeAdd(sqlgen, e, "HOUR")
			},
			{
				"AddDays",
				(SqlGenerator sqlgen, DbFunctionExpression e) => HandleCanonicalFunctionDateTimeAdd(sqlgen, e, "DAY")
			},
			{
				"AddMonths",
				(SqlGenerator sqlgen, DbFunctionExpression e) => HandleCanonicalFunctionDateTimeAdd(sqlgen, e, "MONTH")
			},
			{
				"AddYears",
				(SqlGenerator sqlgen, DbFunctionExpression e) => HandleCanonicalFunctionDateTimeAdd(sqlgen, e, "YEAR")
			},
			{ "CreateDateTime", HandleCanonicalFunctionCreateDateTime },
			{ "CreateDateTimeOffset", HandleCanonicalFunctionCreateDateTimeOffset },
			{ "CreateTime", HandleCanonicalFunctionCreateTime },
			{ "CurrentDateTime", HandleCanonicalFunctionCurrentDateTime },
			{ "CurrentDateTimeOffset", HandleCanonicalFunctionCurrentDateTimeOffset },
			{ "CurrentUtcDateTime", HandleCanonicalFunctionCurrentUtcDateTime },
			{
				"Day",
				(SqlGenerator sqlgen, DbFunctionExpression e) => HandleCanonicalFunctionExtract(sqlgen, e, "DAY")
			},
			{
				"DayOfYear",
				(SqlGenerator sqlgen, DbFunctionExpression e) => HandleCanonicalFunctionExtract(sqlgen, e, "YEARDAY")
			},
			{
				"DiffNanoseconds",
				(SqlGenerator sqlgen, DbFunctionExpression e) => HandleCanonicalFunctionDateTimeDiff(sqlgen, e, null)
			},
			{
				"DiffMicroseconds",
				(SqlGenerator sqlgen, DbFunctionExpression e) => HandleCanonicalFunctionDateTimeDiff(sqlgen, e, null)
			},
			{
				"DiffMilliseconds",
				(SqlGenerator sqlgen, DbFunctionExpression e) => HandleCanonicalFunctionDateTimeDiff(sqlgen, e, "MILLISECOND")
			},
			{
				"DiffSeconds",
				(SqlGenerator sqlgen, DbFunctionExpression e) => HandleCanonicalFunctionDateTimeDiff(sqlgen, e, "SECOND")
			},
			{
				"DiffMinutes",
				(SqlGenerator sqlgen, DbFunctionExpression e) => HandleCanonicalFunctionDateTimeDiff(sqlgen, e, "MINUTE")
			},
			{
				"DiffHours",
				(SqlGenerator sqlgen, DbFunctionExpression e) => HandleCanonicalFunctionDateTimeDiff(sqlgen, e, "HOUR")
			},
			{
				"DiffDays",
				(SqlGenerator sqlgen, DbFunctionExpression e) => HandleCanonicalFunctionDateTimeDiff(sqlgen, e, "DAY")
			},
			{
				"DiffMonths",
				(SqlGenerator sqlgen, DbFunctionExpression e) => HandleCanonicalFunctionDateTimeDiff(sqlgen, e, "MONTH")
			},
			{
				"DiffYears",
				(SqlGenerator sqlgen, DbFunctionExpression e) => HandleCanonicalFunctionDateTimeDiff(sqlgen, e, "YEAR")
			},
			{ "GetTotalOffsetMinutes", HandleCanonicalFunctionGetTotalOffsetMinutes },
			{
				"Hour",
				(SqlGenerator sqlgen, DbFunctionExpression e) => HandleCanonicalFunctionExtract(sqlgen, e, "HOUR")
			},
			{
				"Millisecond",
				(SqlGenerator sqlgen, DbFunctionExpression e) => HandleCanonicalFunctionExtract(sqlgen, e, "MILLISECOND")
			},
			{
				"Minute",
				(SqlGenerator sqlgen, DbFunctionExpression e) => HandleCanonicalFunctionExtract(sqlgen, e, "MINUTE")
			},
			{
				"Month",
				(SqlGenerator sqlgen, DbFunctionExpression e) => HandleCanonicalFunctionExtract(sqlgen, e, "MONTH")
			},
			{
				"Second",
				(SqlGenerator sqlgen, DbFunctionExpression e) => HandleCanonicalFunctionExtract(sqlgen, e, "SECOND")
			},
			{ "TruncateTime", HandleCanonicalFunctionTruncateTime },
			{
				"Year",
				(SqlGenerator sqlgen, DbFunctionExpression e) => HandleCanonicalFunctionExtract(sqlgen, e, "YEAR")
			},
			{ "BitwiseAnd", HandleCanonicalFunctionBitwiseAnd },
			{ "BitwiseNot", HandleCanonicalFunctionBitwiseNot },
			{ "BitwiseOr", HandleCanonicalFunctionBitwiseOr },
			{ "BitwiseXor", HandleCanonicalFunctionBitwiseXor }
		};
	}

	private static Dictionary<string, string> InitializeFunctionNameToOperatorDictionary()
	{
		return new Dictionary<string, string>(StringComparer.Ordinal)
		{
			{ "Concat", "||" },
			{ "Contains", "CONTAINING" },
			{ "StartsWith", "STARTING WITH" }
		};
	}

	internal SqlGenerator()
	{
	}

	internal static string GenerateSql(DbCommandTree tree, out List<DbParameter> parameters, out CommandType commandType)
	{
		commandType = CommandType.Text;
		if (tree is DbQueryCommandTree)
		{
			SqlGenerator sqlGenerator = new SqlGenerator();
			parameters = null;
			return sqlGenerator.GenerateSql((DbQueryCommandTree)tree);
		}
		if (tree is DbFunctionCommandTree DbFunctionCommandTree)
		{
			SqlGenerator sqlGenerator2 = new SqlGenerator();
			parameters = null;
			return sqlGenerator2.GenerateFunctionSql(DbFunctionCommandTree, out commandType);
		}
		if (tree is DbInsertCommandTree insertCommandTree)
		{
			return DmlSqlGenerator.GenerateInsertSql(insertCommandTree, out parameters);
		}
		if (tree is DbDeleteCommandTree deleteCommandTree)
		{
			return DmlSqlGenerator.GenerateDeleteSql(deleteCommandTree, out parameters);
		}
		if (tree is DbUpdateCommandTree updateCommandTree)
		{
			return DmlSqlGenerator.GenerateUpdateSql(updateCommandTree, out parameters);
		}
		throw new NotSupportedException("Unrecognized command tree type");
	}

	private string GenerateSql(DbQueryCommandTree tree)
	{
		_selectStatementStack = new Stack<SqlSelectStatement>();
		_isParentAJoinStack = new Stack<bool>();
		_allExtentNames = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
		_allColumnNames = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
		ISqlFragment result;
		if (MetadataHelpers.IsCollectionType(tree.Query.ResultType))
		{
			SqlSelectStatement sqlSelectStatement = VisitExpressionEnsureSqlStatement(tree.Query);
			sqlSelectStatement.IsTopMost = true;
			result = sqlSelectStatement;
		}
		else
		{
			SqlBuilder sqlBuilder = new SqlBuilder();
			sqlBuilder.Append("SELECT ");
			sqlBuilder.Append(tree.Query.Accept(this));
			result = sqlBuilder;
		}
		if (_isVarRefSingle)
		{
			throw new NotSupportedException();
		}
		return WriteSql(result);
	}

	private string GenerateFunctionSql(DbFunctionCommandTree tree, out CommandType commandType)
	{
		EdmFunction function = tree.EdmFunction;
		string userCommandText = (string)function.MetadataProperties["CommandTextAttribute"].Value;
		string userFuncName = (string)function.MetadataProperties["StoreFunctionNameAttribute"].Value;
		if (string.IsNullOrEmpty(userCommandText))
		{
			commandType = CommandType.StoredProcedure;
			return QuoteIdentifier(string.IsNullOrEmpty(userFuncName) ? function.Name : userFuncName);
		}
		commandType = CommandType.Text;
		return userCommandText;
	}

	private string WriteSql(ISqlFragment sqlStatement)
	{
		StringBuilder builder = new StringBuilder(1024);
		using (SqlWriter writer = new SqlWriter(builder))
		{
			WriteSql(writer, sqlStatement);
		}
		return builder.ToString();
	}

	internal SqlWriter WriteSql(SqlWriter writer, ISqlFragment sqlStatement)
	{
		sqlStatement.WriteSql(writer, this);
		return writer;
	}

	public override ISqlFragment Visit(DbAndExpression e)
	{
		return VisitBinaryExpression(" AND ", e.Left, e.Right);
	}

	public override ISqlFragment Visit(DbApplyExpression e)
	{
		new List<DbExpressionBinding> { e.Input, e.Apply };
		throw new NotSupportedException(string.Format("{0} statement is not supported in Firebird.", e.ExpressionKind switch
		{
			DbExpressionKind.CrossApply => "CROSS APPLY", 
			DbExpressionKind.OuterApply => "OUTER APPLY", 
			_ => throw new InvalidOperationException(), 
		}));
	}

	public override ISqlFragment Visit(DbArithmeticExpression e)
	{
		SqlBuilder result;
		switch (e.ExpressionKind)
		{
		case DbExpressionKind.Divide:
			result = VisitBinaryExpression(" / ", e.Arguments[0], e.Arguments[1]);
			break;
		case DbExpressionKind.Minus:
			result = VisitBinaryExpression(" - ", e.Arguments[0], e.Arguments[1]);
			break;
		case DbExpressionKind.Modulo:
			result = new SqlBuilder();
			result.Append(" MOD(");
			result.Append(e.Arguments[0].Accept(this));
			result.Append(", ");
			result.Append(e.Arguments[1].Accept(this));
			result.Append(")");
			break;
		case DbExpressionKind.Multiply:
			result = VisitBinaryExpression(" * ", e.Arguments[0], e.Arguments[1]);
			break;
		case DbExpressionKind.Plus:
			result = VisitBinaryExpression(" + ", e.Arguments[0], e.Arguments[1]);
			break;
		case DbExpressionKind.UnaryMinus:
			result = new SqlBuilder();
			result.Append(" -(");
			result.Append(e.Arguments[0].Accept(this));
			result.Append(")");
			break;
		default:
			throw new InvalidOperationException();
		}
		return result;
	}

	public override ISqlFragment Visit(DbCaseExpression e)
	{
		SqlBuilder result = new SqlBuilder();
		result.Append("CASE");
		for (int i = 0; i < e.When.Count; i++)
		{
			result.Append(" WHEN (");
			result.Append(e.When[i].Accept(this));
			result.Append(") THEN ");
			result.Append(e.Then[i].Accept(this));
		}
		if (e.Else != null && !(e.Else is DbNullExpression))
		{
			result.Append(" ELSE ");
			result.Append(e.Else.Accept(this));
		}
		result.Append(" END");
		return result;
	}

	public override ISqlFragment Visit(DbCastExpression e)
	{
		SqlBuilder result = new SqlBuilder();
		string sqlPrimitiveType = GetSqlPrimitiveType(e.ResultType);
		sqlPrimitiveType.ToLowerInvariant();
		result.Append("CAST(");
		result.Append(e.Argument.Accept(this));
		result.Append(" AS ");
		result.Append(sqlPrimitiveType);
		result.Append(")");
		return result;
	}

	public override ISqlFragment Visit(DbComparisonExpression e)
	{
		return e.ExpressionKind switch
		{
			DbExpressionKind.Equals => VisitBinaryExpression(" = ", e.Left, e.Right), 
			DbExpressionKind.LessThan => VisitBinaryExpression(" < ", e.Left, e.Right), 
			DbExpressionKind.LessThanOrEquals => VisitBinaryExpression(" <= ", e.Left, e.Right), 
			DbExpressionKind.GreaterThan => VisitBinaryExpression(" > ", e.Left, e.Right), 
			DbExpressionKind.GreaterThanOrEquals => VisitBinaryExpression(" >= ", e.Left, e.Right), 
			DbExpressionKind.NotEquals => VisitBinaryExpression(" <> ", e.Left, e.Right), 
			_ => throw new InvalidOperationException(string.Empty), 
		};
	}

	public override ISqlFragment Visit(DbConstantExpression e)
	{
		SqlBuilder result = new SqlBuilder();
		if (MetadataHelpers.TryGetPrimitiveTypeKind(e.ResultType, out var typeKind))
		{
			switch (typeKind)
			{
			case PrimitiveTypeKind.Boolean:
				result.Append(FormatBoolean((bool)e.Value));
				break;
			case PrimitiveTypeKind.Int16:
				result.Append("CAST(");
				result.Append(e.Value.ToString());
				result.Append(" AS ");
				result.Append(GetSqlPrimitiveType(e.ResultType));
				result.Append(")");
				break;
			case PrimitiveTypeKind.Int32:
				result.Append(e.Value.ToString());
				break;
			case PrimitiveTypeKind.Int64:
				result.Append("CAST(");
				result.Append(e.Value.ToString());
				result.Append(" AS ");
				result.Append(GetSqlPrimitiveType(e.ResultType));
				result.Append(")");
				break;
			case PrimitiveTypeKind.Double:
				result.Append("CAST(");
				result.Append(((double)e.Value).ToString(CultureInfo.InvariantCulture));
				result.Append(" AS ");
				result.Append(GetSqlPrimitiveType(e.ResultType));
				result.Append(")");
				break;
			case PrimitiveTypeKind.Single:
				result.Append("CAST(");
				result.Append(((float)e.Value).ToString(CultureInfo.InvariantCulture));
				result.Append(" AS ");
				result.Append(GetSqlPrimitiveType(e.ResultType));
				result.Append(")");
				break;
			case PrimitiveTypeKind.Decimal:
			{
				string sqlPrimitiveType = GetSqlPrimitiveType(e.ResultType);
				string strDecimal = ((decimal)e.Value).ToString(CultureInfo.InvariantCulture);
				int pointPosition = strDecimal.IndexOf('.');
				int precision = 9;
				if (MetadataHelpers.TryGetTypeFacetDescriptionByName(e.ResultType.EdmType, "Precision", out var precisionFacetDescription) && precisionFacetDescription.DefaultValue != null)
				{
					precision = (int)precisionFacetDescription.DefaultValue;
				}
				int maxScale = ((pointPosition != -1) ? (precision - pointPosition + 1) : 0);
				result.Append("CAST(");
				result.Append(strDecimal);
				result.Append(" AS ");
				result.Append(sqlPrimitiveType.Substring(0, sqlPrimitiveType.IndexOf('(')));
				result.Append("(");
				result.Append(precision.ToString(CultureInfo.InvariantCulture));
				result.Append(",");
				result.Append(maxScale.ToString(CultureInfo.InvariantCulture));
				result.Append("))");
				break;
			}
			case PrimitiveTypeKind.Binary:
				result.Append(FormatBinary((byte[])e.Value));
				break;
			case PrimitiveTypeKind.String:
			{
				bool isUnicode = MetadataHelpers.GetFacetValueOrDefault(e.ResultType, "Unicode", defaultValue: true);
				isUnicode = true;
				int length = MetadataHelpers.GetFacetValueOrDefault<int?>(e.ResultType, "MaxLength", null) ?? (isUnicode ? 8191 : 32765);
				result.Append(FormatString((string)e.Value, isUnicode, length));
				break;
			}
			case PrimitiveTypeKind.DateTime:
				result.Append(FormatDateTime((DateTime)e.Value));
				break;
			case PrimitiveTypeKind.Time:
				result.Append(FormatTime((DateTime)e.Value));
				break;
			case PrimitiveTypeKind.Guid:
				result.Append(FormatGuid((Guid)e.Value));
				break;
			default:
				throw new NotSupportedException();
			}
			return result;
		}
		throw new NotSupportedException();
	}

	public override ISqlFragment Visit(DbDerefExpression e)
	{
		throw new NotSupportedException();
	}

	public override ISqlFragment Visit(DbDistinctExpression e)
	{
		SqlSelectStatement result = VisitExpressionEnsureSqlStatement(e.Argument);
		if (!IsCompatible(result, e.ExpressionKind))
		{
			TypeUsage inputType = MetadataHelpers.GetElementTypeUsage(e.Argument.ResultType);
			result = CreateNewSelectStatement(result, "DISTINCT", inputType, out var fromSymbol);
			AddFromSymbol(result, "DISTINCT", fromSymbol, addToSymbolTable: false);
		}
		result.IsDistinct = true;
		return result;
	}

	public override ISqlFragment Visit(DbElementExpression e)
	{
		SqlBuilder sqlBuilder = new SqlBuilder();
		sqlBuilder.Append("(");
		sqlBuilder.Append(VisitExpressionEnsureSqlStatement(e.Argument));
		sqlBuilder.Append(")");
		return sqlBuilder;
	}

	public override ISqlFragment Visit(DbExceptExpression e)
	{
		throw new NotSupportedException("The EXCEPT statement is not supported in Firebird.");
	}

	public override ISqlFragment Visit(DbExpression e)
	{
		throw new InvalidOperationException();
	}

	public override ISqlFragment Visit(DbScanExpression e)
	{
		EntitySetBase target = e.Target;
		if (IsParentAJoin)
		{
			SqlBuilder sqlBuilder = new SqlBuilder();
			sqlBuilder.Append(GetTargetSql(target));
			return sqlBuilder;
		}
		SqlSelectStatement sqlSelectStatement = new SqlSelectStatement();
		sqlSelectStatement.From.Append(GetTargetSql(target));
		return sqlSelectStatement;
	}

	internal static string GetTargetSql(EntitySetBase entitySetBase)
	{
		StringBuilder builder = new StringBuilder();
		string definingQuery = MetadataHelpers.TryGetValueForMetadataProperty<string>(entitySetBase, "DefiningQuery");
		if (!string.IsNullOrEmpty(definingQuery))
		{
			builder.Append("(");
			builder.Append(definingQuery);
			builder.Append(")");
		}
		else
		{
			builder.Append(QuoteIdentifier(MetadataHelpers.GetTableName(entitySetBase)));
		}
		return builder.ToString();
	}

	public override ISqlFragment Visit(DbFilterExpression e)
	{
		return VisitFilterExpression(e.Input, e.Predicate, negatePredicate: false);
	}

	public override ISqlFragment Visit(DbFunctionExpression e)
	{
		if (IsSpecialBuiltInFunction(e))
		{
			return HandleSpecialBuiltInFunction(e);
		}
		if (IsSpecialCanonicalFunction(e))
		{
			return HandleSpecialCanonicalFunction(e);
		}
		return HandleFunctionDefault(e);
	}

	public override ISqlFragment Visit(DbEntityRefExpression e)
	{
		throw new NotSupportedException();
	}

	public override ISqlFragment Visit(DbRefKeyExpression e)
	{
		throw new NotSupportedException();
	}

	public override ISqlFragment Visit(DbGroupByExpression e)
	{
		string varName = GetShortenedName(e.Input.VariableName);
		Symbol fromSymbol;
		SqlSelectStatement innerQuery = VisitInputExpression(e.Input.Expression, varName, e.Input.VariableType, out fromSymbol);
		if (!IsCompatible(innerQuery, e.ExpressionKind))
		{
			innerQuery = CreateNewSelectStatement(innerQuery, varName, e.Input.VariableType, out fromSymbol);
		}
		_selectStatementStack.Push(innerQuery);
		_symbolTable.EnterScope();
		AddFromSymbol(innerQuery, varName, fromSymbol);
		_symbolTable.Add(GetShortenedName(e.Input.GroupVariableName), fromSymbol);
		RowType edmType = MetadataHelpers.GetEdmType<RowType>(MetadataHelpers.GetEdmType<CollectionType>(e.ResultType).TypeUsage);
		bool needsInnerQuery = NeedsInnerQuery(e.Aggregates);
		SqlSelectStatement result;
		if (needsInnerQuery)
		{
			result = CreateNewSelectStatement(innerQuery, varName, e.Input.VariableType, finalizeOldStatement: false, out fromSymbol);
			AddFromSymbol(result, varName, fromSymbol, addToSymbolTable: false);
		}
		else
		{
			result = innerQuery;
		}
		using (IEnumerator<EdmProperty> members = (object)edmType.Properties.GetEnumerator())
		{
			members.MoveNext();
			string separator = string.Empty;
			foreach (DbExpression key in e.Keys)
			{
				string alias2 = QuoteIdentifier(members.Current.Name);
				result.GroupBy.Append(separator);
				ISqlFragment keySql = key.Accept(this);
				if (!needsInnerQuery)
				{
					result.Select.Append(separator);
					result.Select.AppendLine();
					result.Select.Append(keySql);
					result.Select.Append(" AS ");
					result.Select.Append(alias2);
					result.GroupBy.Append(keySql);
				}
				else
				{
					innerQuery.Select.Append(separator);
					innerQuery.Select.AppendLine();
					innerQuery.Select.Append(keySql);
					innerQuery.Select.Append(" AS ");
					innerQuery.Select.Append(alias2);
					result.Select.Append(separator);
					result.Select.AppendLine();
					result.Select.Append(fromSymbol);
					result.Select.Append(".");
					result.Select.Append(alias2);
					result.Select.Append(" AS ");
					result.Select.Append(alias2);
					result.GroupBy.Append(alias2);
				}
				separator = ", ";
				members.MoveNext();
			}
			foreach (DbAggregate aggregate in e.Aggregates)
			{
				string alias = QuoteIdentifier(members.Current.Name);
				ISqlFragment translatedAggregateArgument = aggregate.Arguments[0].Accept(this);
				object aggregateArgument;
				if (needsInnerQuery)
				{
					SqlBuilder sqlBuilder = new SqlBuilder();
					sqlBuilder.Append(fromSymbol);
					sqlBuilder.Append(".");
					sqlBuilder.Append(alias);
					aggregateArgument = sqlBuilder;
					innerQuery.Select.Append(separator);
					innerQuery.Select.AppendLine();
					innerQuery.Select.Append(translatedAggregateArgument);
					innerQuery.Select.Append(" AS ");
					innerQuery.Select.Append(alias);
				}
				else
				{
					aggregateArgument = translatedAggregateArgument;
				}
				ISqlFragment aggregateResult = VisitAggregate(aggregate, aggregateArgument);
				result.Select.Append(separator);
				result.Select.AppendLine();
				result.Select.Append(aggregateResult);
				result.Select.Append(" AS ");
				result.Select.Append(alias);
				separator = ", ";
				members.MoveNext();
			}
		}
		_symbolTable.ExitScope();
		_selectStatementStack.Pop();
		return result;
	}

	public override ISqlFragment Visit(DbIntersectExpression e)
	{
		throw new NotSupportedException("The INTERSECT statement is not supported in Firebird.");
	}

	public override ISqlFragment Visit(DbIsEmptyExpression e)
	{
		return VisitIsEmptyExpression(e, negate: false);
	}

	public override ISqlFragment Visit(DbIsNullExpression e)
	{
		return VisitIsNullExpression(e, negate: false);
	}

	public override ISqlFragment Visit(DbIsOfExpression e)
	{
		throw new NotSupportedException();
	}

	public override ISqlFragment Visit(DbCrossJoinExpression e)
	{
		return VisitJoinExpression(e.Inputs, e.ExpressionKind, "CROSS JOIN", null);
	}

	public override ISqlFragment Visit(DbJoinExpression e)
	{
		string joinString = e.ExpressionKind switch
		{
			DbExpressionKind.FullOuterJoin => "FULL OUTER JOIN", 
			DbExpressionKind.InnerJoin => "INNER JOIN", 
			DbExpressionKind.LeftOuterJoin => "LEFT OUTER JOIN", 
			_ => null, 
		};
		List<DbExpressionBinding> inputs = new List<DbExpressionBinding>(2);
		inputs.Add(e.Left);
		inputs.Add(e.Right);
		return VisitJoinExpression(inputs, e.ExpressionKind, joinString, e.JoinCondition);
	}

	public override ISqlFragment Visit(DbLikeExpression e)
	{
		SqlBuilder result = new SqlBuilder();
		if (!(e.Argument is DbParameterReferenceExpression) || !(e.Pattern is DbParameterReferenceExpression))
		{
			_shouldCastParameter = false;
		}
		result.Append(e.Argument.Accept(this));
		result.Append(" LIKE ");
		result.Append(e.Pattern.Accept(this));
		if (e.Escape.ExpressionKind != DbExpressionKind.Null)
		{
			result.Append(" ESCAPE ");
			result.Append(e.Escape.Accept(this));
		}
		_shouldCastParameter = true;
		return result;
	}

	public override ISqlFragment Visit(DbLimitExpression e)
	{
		SqlSelectStatement result = VisitExpressionEnsureSqlStatement(e.Argument, addDefaultColumns: false);
		if (!IsCompatible(result, e.ExpressionKind))
		{
			TypeUsage inputType = MetadataHelpers.GetElementTypeUsage(e.Argument.ResultType);
			result = CreateNewSelectStatement(result, "top", inputType, out var fromSymbol);
			AddFromSymbol(result, "top", fromSymbol, addToSymbolTable: false);
		}
		ISqlFragment topCount = HandleCountExpression(e.Limit);
		result.First = new FirstClause(topCount);
		return result;
	}

	public override ISqlFragment Visit(DbNewInstanceExpression e)
	{
		if (MetadataHelpers.IsCollectionType(e.ResultType))
		{
			return VisitCollectionConstructor(e);
		}
		throw new NotSupportedException();
	}

	public override ISqlFragment Visit(DbNotExpression e)
	{
		if (e.Argument is DbNotExpression notExpression)
		{
			return notExpression.Argument.Accept(this);
		}
		if (e.Argument is DbIsEmptyExpression isEmptyExpression)
		{
			return VisitIsEmptyExpression(isEmptyExpression, negate: true);
		}
		if (e.Argument is DbIsNullExpression isNullExpression)
		{
			return VisitIsNullExpression(isNullExpression, negate: true);
		}
		if (e.Argument is DbComparisonExpression comparisonExpression && comparisonExpression.ExpressionKind == DbExpressionKind.Equals)
		{
			return VisitBinaryExpression(" <> ", comparisonExpression.Left, comparisonExpression.Right);
		}
		SqlBuilder sqlBuilder = new SqlBuilder();
		sqlBuilder.Append(" NOT (");
		sqlBuilder.Append(e.Argument.Accept(this));
		sqlBuilder.Append(")");
		return sqlBuilder;
	}

	public override ISqlFragment Visit(DbNullExpression e)
	{
		SqlBuilder sqlBuilder = new SqlBuilder();
		sqlBuilder.Append("NULL");
		return sqlBuilder;
	}

	public override ISqlFragment Visit(DbOfTypeExpression e)
	{
		throw new NotSupportedException();
	}

	public override ISqlFragment Visit(DbOrExpression e)
	{
		return VisitBinaryExpression(" OR ", e.Left, e.Right);
	}

	public override ISqlFragment Visit(DbParameterReferenceExpression e)
	{
		SqlBuilder result = new SqlBuilder();
		string sqlPrimitiveType = null;
		if (_shouldCastParameter)
		{
			sqlPrimitiveType = GetSqlPrimitiveType(e.ResultType);
			result.Append("CAST(");
		}
		result.Append("@" + e.ParameterName);
		if (_shouldCastParameter)
		{
			result.Append(" AS ");
			result.Append(sqlPrimitiveType);
			result.Append(")");
		}
		return result;
	}

	public override ISqlFragment Visit(DbProjectExpression e)
	{
		string varName = GetShortenedName(e.Input.VariableName);
		Symbol fromSymbol;
		SqlSelectStatement result = VisitInputExpression(e.Input.Expression, varName, e.Input.VariableType, out fromSymbol);
		if (!IsCompatible(result, e.ExpressionKind))
		{
			result = CreateNewSelectStatement(result, varName, e.Input.VariableType, out fromSymbol);
		}
		_selectStatementStack.Push(result);
		_symbolTable.EnterScope();
		AddFromSymbol(result, varName, fromSymbol);
		if (e.Projection is DbNewInstanceExpression newInstanceExpression)
		{
			result.Select.Append(VisitNewInstanceExpression(newInstanceExpression));
		}
		else
		{
			result.Select.Append(e.Projection.Accept(this));
		}
		_symbolTable.ExitScope();
		_selectStatementStack.Pop();
		return result;
	}

	public override ISqlFragment Visit(DbPropertyExpression e)
	{
		string varName = e.Property.Name;
		ISqlFragment instanceSql = e.Instance.Accept(this);
		if (e.Instance is DbVariableReferenceExpression)
		{
			_isVarRefSingle = false;
		}
		if (instanceSql is JoinSymbol joinSymbol)
		{
			varName = GetShortenedName(varName);
			if (joinSymbol.IsNestedJoin)
			{
				return new SymbolPair(joinSymbol, joinSymbol.NameToExtent[varName]);
			}
			return joinSymbol.NameToExtent[varName];
		}
		if (instanceSql is SymbolPair symbolPair)
		{
			varName = GetShortenedName(varName);
			if (symbolPair.Column is JoinSymbol columnJoinSymbol)
			{
				symbolPair.Column = columnJoinSymbol.NameToExtent[varName];
				return symbolPair;
			}
			if (symbolPair.Column.Columns.ContainsKey(e.Property.Name))
			{
				SqlBuilder sqlBuilder = new SqlBuilder();
				sqlBuilder.Append(symbolPair.Source);
				sqlBuilder.Append(".");
				sqlBuilder.Append(symbolPair.Column.Columns[e.Property.Name]);
				return sqlBuilder;
			}
		}
		SqlBuilder sqlBuilder2 = new SqlBuilder();
		sqlBuilder2.Append(instanceSql);
		sqlBuilder2.Append(".");
		sqlBuilder2.Append(QuoteIdentifier(varName));
		return sqlBuilder2;
	}

	public override ISqlFragment Visit(DbQuantifierExpression e)
	{
		SqlBuilder result = new SqlBuilder();
		bool negatePredicate = e.ExpressionKind == DbExpressionKind.All;
		if (e.ExpressionKind == DbExpressionKind.Any)
		{
			result.Append("EXISTS (");
		}
		else
		{
			result.Append("NOT EXISTS (");
		}
		SqlSelectStatement filter = VisitFilterExpression(e.Input, e.Predicate, negatePredicate);
		if (filter.Select.IsEmpty)
		{
			AddDefaultColumns(filter);
		}
		result.Append(filter);
		result.Append(")");
		return result;
	}

	public override ISqlFragment Visit(DbRefExpression e)
	{
		throw new NotSupportedException();
	}

	public override ISqlFragment Visit(DbRelationshipNavigationExpression e)
	{
		throw new NotSupportedException();
	}

	public override ISqlFragment Visit(DbSkipExpression e)
	{
		string varName = GetShortenedName(e.Input.VariableName);
		Symbol fromSymbol;
		SqlSelectStatement result = VisitInputExpression(e.Input.Expression, varName, e.Input.VariableType, out fromSymbol);
		if (!IsCompatible(result, e.ExpressionKind))
		{
			TypeUsage inputType = MetadataHelpers.GetElementTypeUsage(e.ResultType);
			result = CreateNewSelectStatement(result, varName, inputType, out fromSymbol);
			AddFromSymbol(result, varName, fromSymbol, addToSymbolTable: false);
		}
		ISqlFragment skipCount = HandleCountExpression(e.Count);
		result.Skip = new SkipClause(skipCount);
		_selectStatementStack.Push(result);
		_symbolTable.EnterScope();
		AddFromSymbol(result, varName, fromSymbol);
		AddSortKeys(result.OrderBy, e.SortOrder);
		_symbolTable.ExitScope();
		_selectStatementStack.Pop();
		return result;
	}

	public override ISqlFragment Visit(DbSortExpression e)
	{
		string varName = GetShortenedName(e.Input.VariableName);
		Symbol fromSymbol;
		SqlSelectStatement result = VisitInputExpression(e.Input.Expression, varName, e.Input.VariableType, out fromSymbol);
		if (!IsCompatible(result, e.ExpressionKind))
		{
			result = CreateNewSelectStatement(result, varName, e.Input.VariableType, out fromSymbol);
		}
		_selectStatementStack.Push(result);
		_symbolTable.EnterScope();
		AddFromSymbol(result, varName, fromSymbol);
		AddSortKeys(result.OrderBy, e.SortOrder);
		_symbolTable.ExitScope();
		_selectStatementStack.Pop();
		return result;
	}

	public override ISqlFragment Visit(DbTreatExpression e)
	{
		throw new NotSupportedException();
	}

	public override ISqlFragment Visit(DbUnionAllExpression e)
	{
		return VisitSetOpExpression(e.Left, e.Right, "UNION ALL");
	}

	public override ISqlFragment Visit(DbVariableReferenceExpression e)
	{
		if (_isVarRefSingle)
		{
			throw new NotSupportedException();
		}
		_isVarRefSingle = true;
		string varName = GetShortenedName(e.VariableName);
		Symbol result = _symbolTable.Lookup(varName);
		if (!CurrentSelectStatement.FromExtents.Contains(result))
		{
			CurrentSelectStatement.OuterExtents[result] = true;
		}
		return result;
	}

	private SqlBuilder VisitAggregate(DbAggregate aggregate, object aggregateArgument)
	{
		SqlBuilder aggregateResult = new SqlBuilder();
		if (!(aggregate is DbFunctionAggregate functionAggregate))
		{
			throw new NotSupportedException();
		}
		if (MetadataHelpers.IsCanonicalFunction(functionAggregate.Function) && (string.Equals(functionAggregate.Function.Name, "StDev", StringComparison.Ordinal) || string.Equals(functionAggregate.Function.Name, "StDevP", StringComparison.Ordinal) || string.Equals(functionAggregate.Function.Name, "Var", StringComparison.Ordinal) || string.Equals(functionAggregate.Function.Name, "VarP", StringComparison.Ordinal)))
		{
			throw new NotSupportedException();
		}
		WriteFunctionName(aggregateResult, functionAggregate.Function);
		aggregateResult.Append("(");
		if (functionAggregate.Distinct)
		{
			aggregateResult.Append("DISTINCT ");
		}
		aggregateResult.Append(aggregateArgument);
		aggregateResult.Append(")");
		return aggregateResult;
	}

	private SqlBuilder VisitBinaryExpression(string op, DbExpression left, DbExpression right)
	{
		SqlBuilder result = new SqlBuilder();
		if (!(left is DbParameterReferenceExpression) || !(right is DbParameterReferenceExpression))
		{
			_shouldCastParameter = false;
		}
		if (IsComplexExpression(left))
		{
			result.Append("(");
		}
		result.Append(left.Accept(this));
		if (IsComplexExpression(left))
		{
			result.Append(")");
		}
		if (_shouldHandleBoolComparison)
		{
			result.Append(op);
			if (IsComplexExpression(right))
			{
				result.Append("(");
			}
			result.Append(right.Accept(this));
			if (IsComplexExpression(right))
			{
				result.Append(")");
			}
		}
		else
		{
			_shouldHandleBoolComparison = true;
		}
		_shouldCastParameter = true;
		return result;
	}

	private SqlSelectStatement VisitInputExpression(DbExpression inputExpression, string inputVarName, TypeUsage inputVarType, out Symbol fromSymbol)
	{
		ISqlFragment sqlFragment = inputExpression.Accept(this);
		SqlSelectStatement result = sqlFragment as SqlSelectStatement;
		if (result == null)
		{
			result = new SqlSelectStatement();
			WrapNonQueryExtent(result, sqlFragment, inputExpression.ExpressionKind);
		}
		if (result.FromExtents.Count == 0)
		{
			fromSymbol = new Symbol(inputVarName, inputVarType);
		}
		else if (result.FromExtents.Count == 1)
		{
			fromSymbol = result.FromExtents[0];
		}
		else
		{
			JoinSymbol joinSymbol = new JoinSymbol(inputVarName, inputVarType, result.FromExtents);
			joinSymbol.FlattenedExtentList = result.AllJoinExtents;
			fromSymbol = joinSymbol;
			result.FromExtents.Clear();
			result.FromExtents.Add(fromSymbol);
		}
		return result;
	}

	private SqlBuilder VisitIsEmptyExpression(DbIsEmptyExpression e, bool negate)
	{
		SqlBuilder result = new SqlBuilder();
		if (!negate)
		{
			result.Append(" NOT");
		}
		result.Append(" EXISTS (");
		result.Append(VisitExpressionEnsureSqlStatement(e.Argument));
		result.AppendLine();
		result.Append(")");
		return result;
	}

	private ISqlFragment VisitCollectionConstructor(DbNewInstanceExpression e)
	{
		if (e.Arguments.Count == 1 && e.Arguments[0].ExpressionKind == DbExpressionKind.Element)
		{
			DbElementExpression elementExpr = e.Arguments[0] as DbElementExpression;
			SqlSelectStatement result = VisitExpressionEnsureSqlStatement(elementExpr.Argument);
			if (!IsCompatible(result, DbExpressionKind.Element))
			{
				TypeUsage inputType = MetadataHelpers.GetElementTypeUsage(elementExpr.Argument.ResultType);
				result = CreateNewSelectStatement(result, "element", inputType, out var fromSymbol);
				AddFromSymbol(result, "element", fromSymbol, addToSymbolTable: false);
			}
			result.First = new FirstClause(1);
			return result;
		}
		CollectionType collectionType = MetadataHelpers.GetEdmType<CollectionType>(e.ResultType);
		bool isScalarElement = MetadataHelpers.IsPrimitiveType(collectionType.TypeUsage);
		SqlBuilder resultSql = new SqlBuilder();
		string separator = string.Empty;
		if (e.Arguments.Count == 0)
		{
			resultSql.Append(" SELECT CAST(NULL AS ");
			resultSql.Append(GetSqlPrimitiveType(collectionType.TypeUsage));
			resultSql.Append(") AS X FROM (SELECT 1 FROM RDB$DATABASE) WHERE 1=0");
		}
		foreach (DbExpression arg in e.Arguments)
		{
			resultSql.Append(separator);
			resultSql.Append(" SELECT ");
			resultSql.Append(arg.Accept(this));
			if (isScalarElement)
			{
				resultSql.Append(" AS X FROM RDB$DATABASE");
			}
			separator = " UNION ALL ";
		}
		return resultSql;
	}

	private SqlBuilder VisitIsNullExpression(DbIsNullExpression e, bool negate)
	{
		SqlBuilder result = new SqlBuilder();
		_shouldCastParameter = false;
		result.Append(e.Argument.Accept(this));
		if (!negate)
		{
			result.Append(" IS NULL");
		}
		else
		{
			result.Append(" IS NOT NULL");
		}
		_shouldCastParameter = true;
		return result;
	}

	private ISqlFragment VisitJoinExpression(IList<DbExpressionBinding> inputs, DbExpressionKind joinKind, string joinString, DbExpression joinCondition)
	{
		SqlSelectStatement result;
		if (!IsParentAJoin)
		{
			result = new SqlSelectStatement();
			result.AllJoinExtents = new List<Symbol>();
			_selectStatementStack.Push(result);
		}
		else
		{
			result = CurrentSelectStatement;
		}
		_symbolTable.EnterScope();
		string separator = string.Empty;
		bool isLeftMostInput = true;
		int inputCount = inputs.Count;
		for (int idx = 0; idx < inputCount; idx++)
		{
			DbExpressionBinding input = inputs[idx];
			if (separator != string.Empty)
			{
				result.From.AppendLine();
			}
			result.From.Append(separator + " ");
			bool needsJoinContext = input.Expression.ExpressionKind == DbExpressionKind.Scan || (isLeftMostInput && (IsJoinExpression(input.Expression) || IsApplyExpression(input.Expression)));
			_isParentAJoinStack.Push(needsJoinContext ? true : false);
			int fromSymbolStart = result.FromExtents.Count;
			ISqlFragment fromExtentFragment = input.Expression.Accept(this);
			_isParentAJoinStack.Pop();
			ProcessJoinInputResult(fromExtentFragment, result, input, fromSymbolStart);
			separator = joinString;
			isLeftMostInput = false;
		}
		if (joinKind == DbExpressionKind.FullOuterJoin || joinKind == DbExpressionKind.InnerJoin || joinKind == DbExpressionKind.LeftOuterJoin)
		{
			result.From.Append(" ON ");
			_isParentAJoinStack.Push(item: false);
			result.From.Append(joinCondition.Accept(this));
			_isParentAJoinStack.Pop();
		}
		_symbolTable.ExitScope();
		if (!IsParentAJoin)
		{
			_selectStatementStack.Pop();
		}
		return result;
	}

	private void ProcessJoinInputResult(ISqlFragment fromExtentFragment, SqlSelectStatement result, DbExpressionBinding input, int fromSymbolStart)
	{
		Symbol fromSymbol = null;
		string varName = GetShortenedName(input.VariableName);
		if (result != fromExtentFragment)
		{
			if (fromExtentFragment is SqlSelectStatement sqlSelectStatement)
			{
				if (sqlSelectStatement.Select.IsEmpty)
				{
					List<Symbol> columns = AddDefaultColumns(sqlSelectStatement);
					if (IsJoinExpression(input.Expression) || IsApplyExpression(input.Expression))
					{
						List<Symbol> extents2 = sqlSelectStatement.FromExtents;
						fromSymbol = new JoinSymbol(varName, input.VariableType, extents2)
						{
							IsNestedJoin = true,
							ColumnList = columns
						};
					}
					else if (sqlSelectStatement.FromExtents[0] is JoinSymbol oldJoinSymbol)
					{
						fromSymbol = new JoinSymbol(varName, input.VariableType, oldJoinSymbol.ExtentList)
						{
							IsNestedJoin = true,
							ColumnList = columns,
							FlattenedExtentList = oldJoinSymbol.FlattenedExtentList
						};
					}
				}
				result.From.Append(" (");
				result.From.Append(sqlSelectStatement);
				result.From.Append(" )");
			}
			else if (input.Expression is DbScanExpression)
			{
				result.From.Append(fromExtentFragment);
			}
			else
			{
				WrapNonQueryExtent(result, fromExtentFragment, input.Expression.ExpressionKind);
			}
			if (fromSymbol == null)
			{
				fromSymbol = new Symbol(varName, input.VariableType);
			}
			AddFromSymbol(result, varName, fromSymbol);
			result.AllJoinExtents.Add(fromSymbol);
		}
		else
		{
			List<Symbol> extents = new List<Symbol>();
			for (int i = fromSymbolStart; i < result.FromExtents.Count; i++)
			{
				extents.Add(result.FromExtents[i]);
			}
			result.FromExtents.RemoveRange(fromSymbolStart, result.FromExtents.Count - fromSymbolStart);
			fromSymbol = new JoinSymbol(varName, input.VariableType, extents);
			result.FromExtents.Add(fromSymbol);
			_symbolTable.Add(varName, fromSymbol);
		}
	}

	private ISqlFragment VisitNewInstanceExpression(DbNewInstanceExpression e)
	{
		SqlBuilder result = new SqlBuilder();
		if (e.ResultType.EdmType is RowType rowType)
		{
			ReadOnlyMetadataCollection<EdmProperty> members = rowType.Properties;
			string separator = string.Empty;
			for (int i = 0; i < e.Arguments.Count; i++)
			{
				DbExpression argument = e.Arguments[i];
				if (MetadataHelpers.IsRowType(argument.ResultType))
				{
					throw new NotSupportedException();
				}
				EdmProperty member = members[i];
				result.Append(separator);
				result.AppendLine();
				result.Append(argument.Accept(this));
				result.Append(" AS ");
				result.Append(QuoteIdentifier(member.Name));
				separator = ", ";
			}
			return result;
		}
		throw new NotSupportedException();
	}

	private ISqlFragment VisitSetOpExpression(DbExpression left, DbExpression right, string separator)
	{
		SqlSelectStatement leftSelectStatement = VisitExpressionEnsureSqlStatement(left);
		SqlSelectStatement rightSelectStatement = VisitExpressionEnsureSqlStatement(right);
		SqlBuilder sqlBuilder = new SqlBuilder();
		sqlBuilder.Append(leftSelectStatement);
		sqlBuilder.AppendLine();
		sqlBuilder.Append(separator);
		sqlBuilder.AppendLine();
		sqlBuilder.Append(rightSelectStatement);
		return sqlBuilder;
	}

	private bool IsSpecialBuiltInFunction(DbFunctionExpression e)
	{
		if (IsBuiltInFunction(e.Function))
		{
			return _builtInFunctionHandlers.ContainsKey(e.Function.Name);
		}
		return false;
	}

	private bool IsSpecialCanonicalFunction(DbFunctionExpression e)
	{
		if (MetadataHelpers.IsCanonicalFunction(e.Function))
		{
			return _canonicalFunctionHandlers.ContainsKey(e.Function.Name);
		}
		return false;
	}

	private ISqlFragment HandleFunctionDefault(DbFunctionExpression e)
	{
		SqlBuilder result = new SqlBuilder();
		WriteFunctionName(result, e.Function);
		HandleFunctionArgumentsDefault(e, result);
		return result;
	}

	private ISqlFragment HandleFunctionDefaultGivenName(DbFunctionExpression e, string functionName)
	{
		SqlBuilder result = new SqlBuilder();
		result.Append(functionName);
		HandleFunctionArgumentsDefault(e, result);
		return result;
	}

	private void HandleFunctionArgumentsDefault(DbFunctionExpression e, SqlBuilder result)
	{
		bool num = MetadataHelpers.TryGetValueForMetadataProperty<bool>(e.Function, "NiladicFunctionAttribute");
		if (num && e.Arguments.Count > 0)
		{
			throw new InvalidOperationException("Niladic functions cannot have parameters");
		}
		if (num)
		{
			return;
		}
		result.Append("(");
		string separator = string.Empty;
		foreach (DbExpression arg in e.Arguments)
		{
			result.Append(separator);
			result.Append(arg.Accept(this));
			separator = ", ";
		}
		result.Append(")");
	}

	private ISqlFragment HandleSpecialBuiltInFunction(DbFunctionExpression e)
	{
		return HandleSpecialFunction(_builtInFunctionHandlers, e);
	}

	private ISqlFragment HandleSpecialCanonicalFunction(DbFunctionExpression e)
	{
		return HandleSpecialFunction(_canonicalFunctionHandlers, e);
	}

	private ISqlFragment HandleSpecialFunction(Dictionary<string, FunctionHandler> handlers, DbFunctionExpression e)
	{
		if (!handlers.ContainsKey(e.Function.Name))
		{
			throw new InvalidOperationException("Special handling should be called only for functions in the list of special functions");
		}
		return handlers[e.Function.Name](this, e);
	}

	private ISqlFragment HandleSpecialFunctionToOperator(DbFunctionExpression e, bool parenthesiseArguments)
	{
		SqlBuilder result = new SqlBuilder();
		if (e.Arguments.Count > 1)
		{
			if (parenthesiseArguments)
			{
				result.Append("(");
			}
			result.Append(e.Arguments[0].Accept(this));
			if (parenthesiseArguments)
			{
				result.Append(")");
			}
		}
		result.Append(" ");
		result.Append(_functionNameToOperatorDictionary[e.Function.Name]);
		result.Append(" ");
		if (parenthesiseArguments)
		{
			result.Append("(");
		}
		result.Append(e.Arguments[e.Arguments.Count - 1].Accept(this));
		if (parenthesiseArguments)
		{
			result.Append(")");
		}
		return result;
	}

	private static ISqlFragment HandleCanonicalConcatFunction(SqlGenerator sqlgen, DbFunctionExpression e)
	{
		return sqlgen.HandleSpecialFunctionToOperator(e, parenthesiseArguments: false);
	}

	private static ISqlFragment HandleCanonicalContainsFunction(SqlGenerator sqlgen, DbFunctionExpression e)
	{
		sqlgen._shouldHandleBoolComparison = false;
		return sqlgen.HandleSpecialFunctionToOperator(e, parenthesiseArguments: false);
	}

	private static ISqlFragment HandleCanonicalEndsWithFunction(SqlGenerator sqlgen, DbFunctionExpression e)
	{
		sqlgen._shouldHandleBoolComparison = false;
		SqlBuilder sqlBuilder = new SqlBuilder();
		sqlBuilder.Append("REVERSE(");
		sqlBuilder.Append(e.Arguments[0].Accept(sqlgen));
		sqlBuilder.Append(") STARTING WITH REVERSE(");
		sqlBuilder.Append(e.Arguments[1].Accept(sqlgen));
		sqlBuilder.Append(")");
		return sqlBuilder;
	}

	private static ISqlFragment HandleCanonicalFunctionIndexOf(SqlGenerator sqlgen, DbFunctionExpression e)
	{
		return sqlgen.HandleFunctionDefaultGivenName(e, "POSITION");
	}

	private static ISqlFragment HandleCanonicalFunctionLength(SqlGenerator sqlgen, DbFunctionExpression e)
	{
		return sqlgen.HandleFunctionDefaultGivenName(e, "CHAR_LENGTH");
	}

	private static ISqlFragment HandleCanonicalFunctionTrim(SqlGenerator sqlgen, DbFunctionExpression e)
	{
		return TrimHelper(sqlgen, e, "BOTH");
	}

	private static ISqlFragment HandleCanonicalFunctionLTrim(SqlGenerator sqlgen, DbFunctionExpression e)
	{
		return TrimHelper(sqlgen, e, "LEADING");
	}

	private static ISqlFragment HandleCanonicalFunctionRTrim(SqlGenerator sqlgen, DbFunctionExpression e)
	{
		return TrimHelper(sqlgen, e, "TRAILING");
	}

	private static ISqlFragment TrimHelper(SqlGenerator sqlgen, DbFunctionExpression e, string what)
	{
		SqlBuilder sqlBuilder = new SqlBuilder();
		sqlBuilder.Append("TRIM(");
		sqlBuilder.Append(what);
		sqlBuilder.Append(" FROM ");
		sqlBuilder.Append(e.Arguments[0].Accept(sqlgen));
		sqlBuilder.Append(")");
		return sqlBuilder;
	}

	private static ISqlFragment HandleCanonicalFunctionLeft(SqlGenerator sqlgen, DbFunctionExpression e)
	{
		return sqlgen.HandleFunctionDefaultGivenName(e, "LEFT");
	}

	private static ISqlFragment HandleCanonicalFunctionRight(SqlGenerator sqlgen, DbFunctionExpression e)
	{
		return sqlgen.HandleFunctionDefaultGivenName(e, "RIGHT");
	}

	private static ISqlFragment HandleCanonicalFunctionReverse(SqlGenerator sqlgen, DbFunctionExpression e)
	{
		return sqlgen.HandleFunctionDefaultGivenName(e, "REVERSE");
	}

	private static ISqlFragment HandleCanonicalFunctionReplace(SqlGenerator sqlgen, DbFunctionExpression e)
	{
		return sqlgen.HandleFunctionDefaultGivenName(e, "REPLACE");
	}

	private static ISqlFragment HandleCanonicalStartsWithFunction(SqlGenerator sqlgen, DbFunctionExpression e)
	{
		sqlgen._shouldHandleBoolComparison = false;
		return sqlgen.HandleSpecialFunctionToOperator(e, parenthesiseArguments: false);
	}

	private static ISqlFragment HandleCanonicalFunctionSubstring(SqlGenerator sqlgen, DbFunctionExpression e)
	{
		SqlBuilder sqlBuilder = new SqlBuilder();
		sqlBuilder.Append("SUBSTRING(");
		sqlBuilder.Append(e.Arguments[0].Accept(sqlgen));
		sqlBuilder.Append(" FROM ");
		sqlBuilder.Append(e.Arguments[1].Accept(sqlgen));
		sqlBuilder.Append(" FOR ");
		sqlBuilder.Append(e.Arguments[2].Accept(sqlgen));
		sqlBuilder.Append(")");
		return sqlBuilder;
	}

	private static ISqlFragment HandleCanonicalFunctionToLower(SqlGenerator sqlgen, DbFunctionExpression e)
	{
		return sqlgen.HandleFunctionDefaultGivenName(e, "LOWER");
	}

	private static ISqlFragment HandleCanonicalFunctionToUpper(SqlGenerator sqlgen, DbFunctionExpression e)
	{
		return sqlgen.HandleFunctionDefaultGivenName(e, "UPPER");
	}

	private static ISqlFragment HandleCanonicalFunctionBitwiseAnd(SqlGenerator sqlgen, DbFunctionExpression e)
	{
		return sqlgen.HandleFunctionDefaultGivenName(e, "BIN_AND");
	}

	private static ISqlFragment HandleCanonicalFunctionBitwiseNot(SqlGenerator sqlgen, DbFunctionExpression e)
	{
		throw new NotSupportedException("BitwiseNot is not supported by Firebird.");
	}

	private static ISqlFragment HandleCanonicalFunctionBitwiseOr(SqlGenerator sqlgen, DbFunctionExpression e)
	{
		return sqlgen.HandleFunctionDefaultGivenName(e, "BIN_OR");
	}

	private static ISqlFragment HandleCanonicalFunctionBitwiseXor(SqlGenerator sqlgen, DbFunctionExpression e)
	{
		return sqlgen.HandleFunctionDefaultGivenName(e, "BIN_XOR");
	}

	private static ISqlFragment HandleCanonicalFunctionCurrentUtcDateTime(SqlGenerator sqlgen, DbFunctionExpression e)
	{
		throw new NotSupportedException("CurrentUtcDateTime is not supported by Firebird.");
	}

	private static ISqlFragment HandleCanonicalFunctionCurrentDateTimeOffset(SqlGenerator sqlgen, DbFunctionExpression e)
	{
		throw new NotSupportedException("CurrentDateTimeOffset is not supported by Firebird.");
	}

	private static ISqlFragment HandleCanonicalFunctionGetTotalOffsetMinutes(SqlGenerator sqlgen, DbFunctionExpression e)
	{
		throw new NotSupportedException("GetTotalOffsetMinutes is not supported by Firebird.");
	}

	private static ISqlFragment HandleCanonicalFunctionCurrentDateTime(SqlGenerator sqlgen, DbFunctionExpression e)
	{
		SqlBuilder sqlBuilder = new SqlBuilder();
		sqlBuilder.Append("CURRENT_TIMESTAMP");
		return sqlBuilder;
	}

	private static ISqlFragment HandleCanonicalFunctionExtract(SqlGenerator sqlgen, DbFunctionExpression e, string extractPart)
	{
		if (extractPart == null)
		{
			throw new NotSupportedException();
		}
		SqlBuilder sqlBuilder = new SqlBuilder();
		sqlBuilder.Append("EXTRACT(");
		sqlBuilder.Append(extractPart);
		sqlBuilder.Append(" FROM ");
		sqlBuilder.Append(e.Arguments[0].Accept(sqlgen));
		sqlBuilder.Append(")");
		return sqlBuilder;
	}

	private static ISqlFragment HandleCanonicalFunctionDateTimeAdd(SqlGenerator sqlgen, DbFunctionExpression e, string addPart)
	{
		if (addPart == null)
		{
			throw new NotSupportedException();
		}
		SqlBuilder sqlBuilder = new SqlBuilder();
		sqlBuilder.Append("DATEADD(");
		sqlBuilder.Append(addPart);
		sqlBuilder.Append(", ");
		sqlBuilder.Append(e.Arguments[1].Accept(sqlgen));
		sqlBuilder.Append(", ");
		sqlBuilder.Append(e.Arguments[0].Accept(sqlgen));
		sqlBuilder.Append(")");
		return sqlBuilder;
	}

	private static ISqlFragment HandleCanonicalFunctionDateTimeDiff(SqlGenerator sqlgen, DbFunctionExpression e, string diffPart)
	{
		if (diffPart == null)
		{
			throw new NotSupportedException();
		}
		SqlBuilder sqlBuilder = new SqlBuilder();
		sqlBuilder.Append("DATEDIFF(");
		sqlBuilder.Append(diffPart);
		sqlBuilder.Append(", ");
		sqlBuilder.Append(e.Arguments[1].Accept(sqlgen));
		sqlBuilder.Append(", ");
		sqlBuilder.Append(e.Arguments[0].Accept(sqlgen));
		sqlBuilder.Append(")");
		return sqlBuilder;
	}

	private static ISqlFragment HandleCanonicalFunctionCreateDateTime(SqlGenerator sqlgen, DbFunctionExpression e)
	{
		SqlBuilder sqlBuilder = new SqlBuilder();
		sqlBuilder.Append("CAST('");
		sqlBuilder.Append(e.Arguments[0].Accept(sqlgen));
		sqlBuilder.Append("-");
		sqlBuilder.Append(e.Arguments[1].Accept(sqlgen));
		sqlBuilder.Append("-");
		sqlBuilder.Append(e.Arguments[2].Accept(sqlgen));
		sqlBuilder.Append(" ");
		sqlBuilder.Append(e.Arguments[3].Accept(sqlgen));
		sqlBuilder.Append(":");
		sqlBuilder.Append(e.Arguments[4].Accept(sqlgen));
		sqlBuilder.Append(":");
		sqlBuilder.Append(e.Arguments[5].Accept(sqlgen));
		sqlBuilder.Append("' AS TIMESTAMP)");
		return sqlBuilder;
	}

	private static ISqlFragment HandleCanonicalFunctionCreateDateTimeOffset(SqlGenerator sqlgen, DbFunctionExpression e)
	{
		throw new NotSupportedException("CreateDateTimeOffset is not supported by Firebird.");
	}

	private static ISqlFragment HandleCanonicalFunctionCreateTime(SqlGenerator sqlgen, DbFunctionExpression e)
	{
		SqlBuilder sqlBuilder = new SqlBuilder();
		sqlBuilder.Append("CAST('");
		sqlBuilder.Append(e.Arguments[0].Accept(sqlgen));
		sqlBuilder.Append(":");
		sqlBuilder.Append(e.Arguments[1].Accept(sqlgen));
		sqlBuilder.Append(":");
		sqlBuilder.Append(e.Arguments[2].Accept(sqlgen));
		sqlBuilder.Append("' AS TIME)");
		return sqlBuilder;
	}

	private static ISqlFragment HandleCanonicalFunctionTruncateTime(SqlGenerator sqlgen, DbFunctionExpression e)
	{
		SqlBuilder sqlBuilder = new SqlBuilder();
		sqlBuilder.Append("CAST(CAST(");
		sqlBuilder.Append(e.Arguments[0].Accept(sqlgen));
		sqlBuilder.Append(" as DATE) as TIMESTAMP)");
		return sqlBuilder;
	}

	private static ISqlFragment HandleCanonicalFunctionNewGuid(SqlGenerator sqlgen, DbFunctionExpression e)
	{
		return sqlgen.HandleFunctionDefaultGivenName(e, "GEN_UUID");
	}

	private static ISqlFragment HandleCanonicalFunctionAbs(SqlGenerator sqlgen, DbFunctionExpression e)
	{
		return sqlgen.HandleFunctionDefaultGivenName(e, "ABS");
	}

	private static ISqlFragment HandleCanonicalFunctionCeiling(SqlGenerator sqlgen, DbFunctionExpression e)
	{
		return sqlgen.HandleFunctionDefaultGivenName(e, "CEILING");
	}

	private static ISqlFragment HandleCanonicalFunctionFloor(SqlGenerator sqlgen, DbFunctionExpression e)
	{
		return sqlgen.HandleFunctionDefaultGivenName(e, "FLOOR");
	}

	private static ISqlFragment HandleCanonicalFunctionPower(SqlGenerator sqlgen, DbFunctionExpression e)
	{
		return sqlgen.HandleFunctionDefaultGivenName(e, "POWER");
	}

	private static ISqlFragment HandleCanonicalFunctionRound(SqlGenerator sqlgen, DbFunctionExpression e)
	{
		return sqlgen.HandleFunctionDefaultGivenName(e, "ROUND");
	}

	private static ISqlFragment HandleCanonicalFunctionTruncate(SqlGenerator sqlgen, DbFunctionExpression e)
	{
		return sqlgen.HandleFunctionDefaultGivenName(e, "TRUNC");
	}

	private void AddColumns(SqlSelectStatement selectStatement, Symbol symbol, List<Symbol> columnList, Dictionary<string, Symbol> columnDictionary, ref string separator)
	{
		if (symbol is JoinSymbol joinSymbol)
		{
			if (!joinSymbol.IsNestedJoin)
			{
				foreach (Symbol sym in joinSymbol.ExtentList)
				{
					if (!MetadataHelpers.IsPrimitiveType(sym.Type))
					{
						AddColumns(selectStatement, sym, columnList, columnDictionary, ref separator);
					}
				}
				return;
			}
			{
				foreach (Symbol joinColumn in joinSymbol.ColumnList)
				{
					selectStatement.Select.Append(separator);
					selectStatement.Select.Append(symbol);
					selectStatement.Select.Append(".");
					selectStatement.Select.Append(joinColumn);
					if (columnDictionary.ContainsKey(joinColumn.Name))
					{
						columnDictionary[joinColumn.Name].NeedsRenaming = true;
						joinColumn.NeedsRenaming = true;
					}
					else
					{
						columnDictionary[joinColumn.Name] = joinColumn;
					}
					columnList.Add(joinColumn);
					separator = ", ";
				}
				return;
			}
		}
		foreach (EdmProperty property in MetadataHelpers.GetProperties(symbol.Type))
		{
			string recordMemberName = property.Name;
			_allColumnNames[recordMemberName] = 0;
			if (!symbol.Columns.TryGetValue(recordMemberName, out var columnSymbol))
			{
				columnSymbol = new Symbol(recordMemberName, null);
				symbol.Columns.Add(recordMemberName, columnSymbol);
			}
			selectStatement.Select.Append(separator);
			selectStatement.Select.Append(symbol);
			selectStatement.Select.Append(".");
			selectStatement.Select.Append(QuoteIdentifier(recordMemberName));
			selectStatement.Select.Append(" AS ");
			selectStatement.Select.Append(columnSymbol);
			if (columnDictionary.ContainsKey(recordMemberName))
			{
				columnDictionary[recordMemberName].NeedsRenaming = true;
				columnSymbol.NeedsRenaming = true;
			}
			else
			{
				columnDictionary[recordMemberName] = symbol.Columns[recordMemberName];
			}
			columnList.Add(columnSymbol);
			separator = ", ";
		}
	}

	private List<Symbol> AddDefaultColumns(SqlSelectStatement selectStatement)
	{
		List<Symbol> columnList = new List<Symbol>();
		Dictionary<string, Symbol> columnDictionary = new Dictionary<string, Symbol>(StringComparer.OrdinalIgnoreCase);
		string separator = string.Empty;
		if (!selectStatement.Select.IsEmpty)
		{
			separator = ", ";
		}
		foreach (Symbol symbol in selectStatement.FromExtents)
		{
			AddColumns(selectStatement, symbol, columnList, columnDictionary, ref separator);
		}
		return columnList;
	}

	private void AddFromSymbol(SqlSelectStatement selectStatement, string inputVarName, Symbol fromSymbol)
	{
		AddFromSymbol(selectStatement, inputVarName, fromSymbol, addToSymbolTable: true);
	}

	private void AddFromSymbol(SqlSelectStatement selectStatement, string inputVarName, Symbol fromSymbol, bool addToSymbolTable)
	{
		if (selectStatement.FromExtents.Count == 0 || fromSymbol != selectStatement.FromExtents[0])
		{
			selectStatement.FromExtents.Add(fromSymbol);
			selectStatement.From.Append(" AS ");
			selectStatement.From.Append(fromSymbol);
			_allExtentNames[fromSymbol.Name] = 0;
		}
		if (addToSymbolTable)
		{
			_symbolTable.Add(inputVarName, fromSymbol);
		}
	}

	private void AddSortKeys(SqlBuilder orderByClause, IList<DbSortClause> sortKeys)
	{
		string separator = string.Empty;
		foreach (DbSortClause sortClause in sortKeys)
		{
			orderByClause.Append(separator);
			orderByClause.Append(sortClause.Expression.Accept(this));
			if (!string.IsNullOrEmpty(sortClause.Collation))
			{
				orderByClause.Append(" COLLATE ");
				orderByClause.Append(sortClause.Collation);
			}
			orderByClause.Append(sortClause.Ascending ? " ASC" : " DESC");
			separator = ", ";
		}
	}

	private SqlSelectStatement CreateNewSelectStatement(SqlSelectStatement oldStatement, string inputVarName, TypeUsage inputVarType, out Symbol fromSymbol)
	{
		return CreateNewSelectStatement(oldStatement, inputVarName, inputVarType, finalizeOldStatement: true, out fromSymbol);
	}

	private SqlSelectStatement CreateNewSelectStatement(SqlSelectStatement oldStatement, string inputVarName, TypeUsage inputVarType, bool finalizeOldStatement, out Symbol fromSymbol)
	{
		fromSymbol = null;
		if (finalizeOldStatement && oldStatement.Select.IsEmpty)
		{
			List<Symbol> columns = AddDefaultColumns(oldStatement);
			if (oldStatement.FromExtents[0] is JoinSymbol oldJoinSymbol)
			{
				JoinSymbol newJoinSymbol = new JoinSymbol(inputVarName, inputVarType, oldJoinSymbol.ExtentList);
				newJoinSymbol.IsNestedJoin = true;
				newJoinSymbol.ColumnList = columns;
				newJoinSymbol.FlattenedExtentList = oldJoinSymbol.FlattenedExtentList;
				fromSymbol = newJoinSymbol;
			}
		}
		if (fromSymbol == null)
		{
			fromSymbol = new Symbol(inputVarName, inputVarType);
		}
		SqlSelectStatement sqlSelectStatement = new SqlSelectStatement();
		sqlSelectStatement.From.Append("( ");
		sqlSelectStatement.From.Append(oldStatement);
		sqlSelectStatement.From.AppendLine();
		sqlSelectStatement.From.Append(") ");
		return sqlSelectStatement;
	}

	internal static string FormatBoolean(bool value)
	{
		if (!value)
		{
			return "CAST(0 AS SMALLINT)";
		}
		return "CAST(1 AS SMALLINT)";
	}

	internal static string FormatBinary(byte[] value)
	{
		return $"x'{value.ToHexString()}'";
	}

	internal static string FormatString(string value, bool isUnicode, int? explicitLength = null)
	{
		StringBuilder result = new StringBuilder();
		result.Append("CAST(");
		if (isUnicode)
		{
			result.Append("_UTF8");
		}
		result.Append("'");
		result.Append(value.Replace("'", "''"));
		result.Append("' AS VARCHAR(");
		result.Append(explicitLength ?? value.Length);
		result.Append("))");
		return result.ToString();
	}

	internal static string FormatDateTime(DateTime value)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("'");
		stringBuilder.Append(value.ToString("yyyy-MM-dd HH:mm:ss.ffff", CultureInfo.InvariantCulture));
		stringBuilder.Append("'");
		return stringBuilder.ToString();
	}

	internal static string FormatTime(DateTime value)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("'");
		stringBuilder.Append(value.ToString("HH:mm:ss.ffff", CultureInfo.InvariantCulture));
		stringBuilder.Append("'");
		return stringBuilder.ToString();
	}

	internal static string FormatTime(TimeSpan value)
	{
		return FormatTime(DateTime.Today.Add(value));
	}

	internal static string FormatGuid(Guid value)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("CHAR_TO_UUID('");
		stringBuilder.Append(value.ToString());
		stringBuilder.Append("')");
		return stringBuilder.ToString();
	}

	internal static string GetSqlPrimitiveType(TypeUsage type)
	{
		PrimitiveType primitiveType = MetadataHelpers.GetEdmType<PrimitiveType>(type);
		string typeName = primitiveType.Name;
		bool isUnicode = true;
		int length = 0;
		byte precision = 0;
		byte scale = 0;
		switch (primitiveType.PrimitiveTypeKind)
		{
		case PrimitiveTypeKind.Boolean:
			return "SMALLINT";
		case PrimitiveTypeKind.Int16:
			return "SMALLINT";
		case PrimitiveTypeKind.Int32:
			return "INT";
		case PrimitiveTypeKind.Int64:
			return "BIGINT";
		case PrimitiveTypeKind.Double:
			return "DOUBLE PRECISION";
		case PrimitiveTypeKind.Single:
			return "FLOAT";
		case PrimitiveTypeKind.Decimal:
			precision = MetadataHelpers.GetFacetValueOrDefault(type, "Precision", (byte)9);
			scale = MetadataHelpers.GetFacetValueOrDefault(type, "Scale", (byte)0);
			return $"DECIMAL({precision},{scale})";
		case PrimitiveTypeKind.Binary:
			return "BLOB SUB_TYPE BINARY";
		case PrimitiveTypeKind.String:
		{
			isUnicode = MetadataHelpers.GetFacetValueOrDefault(type, "Unicode", defaultValue: true);
			bool facetValueOrDefault = MetadataHelpers.GetFacetValueOrDefault(type, "FixedLength", defaultValue: false);
			length = MetadataHelpers.GetFacetValueOrDefault<int?>(type, "MaxLength", null) ?? (isUnicode ? 8191 : 32765);
			if (facetValueOrDefault)
			{
				return (isUnicode ? "CHAR(" : "CHAR(") + length + ")";
			}
			if (length > (isUnicode ? 8191 : 32765))
			{
				return "BLOB SUB_TYPE TEXT";
			}
			return (isUnicode ? "VARCHAR(" : "VARCHAR(") + length + ")";
		}
		case PrimitiveTypeKind.DateTime:
			precision = MetadataHelpers.GetFacetValueOrDefault(type, "Precision", (byte)4);
			return (precision > 0) ? "TIMESTAMP" : "DATE";
		case PrimitiveTypeKind.Time:
			return "TIME";
		case PrimitiveTypeKind.Guid:
			return "CHAR(16) CHARACTER SET OCTETS";
		default:
			throw new NotSupportedException("Unsupported EdmType: " + primitiveType.PrimitiveTypeKind);
		}
	}

	private ISqlFragment HandleCountExpression(DbExpression e)
	{
		if (e.ExpressionKind == DbExpressionKind.Constant)
		{
			SqlBuilder sqlBuilder = new SqlBuilder();
			sqlBuilder.Append(((DbConstantExpression)e).Value.ToString());
			return sqlBuilder;
		}
		return e.Accept(this);
	}

	private bool IsApplyExpression(DbExpression e)
	{
		if (DbExpressionKind.CrossApply != e.ExpressionKind)
		{
			return DbExpressionKind.OuterApply == e.ExpressionKind;
		}
		return true;
	}

	private bool IsJoinExpression(DbExpression e)
	{
		if (DbExpressionKind.CrossJoin != e.ExpressionKind && DbExpressionKind.FullOuterJoin != e.ExpressionKind && DbExpressionKind.InnerJoin != e.ExpressionKind)
		{
			return DbExpressionKind.LeftOuterJoin == e.ExpressionKind;
		}
		return true;
	}

	private bool IsComplexExpression(DbExpression e)
	{
		switch (e.ExpressionKind)
		{
		case DbExpressionKind.Constant:
		case DbExpressionKind.ParameterReference:
		case DbExpressionKind.Property:
			return false;
		case DbExpressionKind.Function:
			return !_functionNameToOperatorDictionary.ContainsKey((e as DbFunctionExpression).Function.Name);
		default:
			return true;
		}
	}

	private bool IsCompatible(SqlSelectStatement result, DbExpressionKind expressionKind)
	{
		switch (expressionKind)
		{
		case DbExpressionKind.Distinct:
			if (result.First == null)
			{
				return result.OrderBy.IsEmpty;
			}
			return false;
		case DbExpressionKind.Filter:
			if (result.Select.IsEmpty && result.Where.IsEmpty && result.GroupBy.IsEmpty)
			{
				return result.First == null;
			}
			return false;
		case DbExpressionKind.GroupBy:
			if (result.Select.IsEmpty && result.GroupBy.IsEmpty && result.OrderBy.IsEmpty)
			{
				return result.First == null;
			}
			return false;
		case DbExpressionKind.Element:
		case DbExpressionKind.Limit:
			return result.First == null;
		case DbExpressionKind.Project:
			if (result.Select.IsEmpty)
			{
				return result.GroupBy.IsEmpty;
			}
			return false;
		case DbExpressionKind.Skip:
			if (result.Select.IsEmpty && result.GroupBy.IsEmpty && result.OrderBy.IsEmpty)
			{
				return !result.IsDistinct;
			}
			return false;
		case DbExpressionKind.Sort:
			if (result.Select.IsEmpty && result.GroupBy.IsEmpty)
			{
				return result.OrderBy.IsEmpty;
			}
			return false;
		default:
			throw new InvalidOperationException();
		}
	}

	internal static string QuoteIdentifier(string name)
	{
		return "\"" + name.Replace("\"", "\"\"") + "\"";
	}

	private SqlSelectStatement VisitExpressionEnsureSqlStatement(DbExpression e)
	{
		return VisitExpressionEnsureSqlStatement(e, addDefaultColumns: true);
	}

	private SqlSelectStatement VisitExpressionEnsureSqlStatement(DbExpression e, bool addDefaultColumns)
	{
		SqlSelectStatement result;
		switch (e.ExpressionKind)
		{
		case DbExpressionKind.Filter:
		case DbExpressionKind.GroupBy:
		case DbExpressionKind.Project:
		case DbExpressionKind.Sort:
			result = e.Accept(this) as SqlSelectStatement;
			break;
		default:
		{
			string inputVarName = "c";
			_symbolTable.EnterScope();
			TypeUsage type = null;
			switch (e.ExpressionKind)
			{
			case DbExpressionKind.CrossApply:
			case DbExpressionKind.CrossJoin:
			case DbExpressionKind.FullOuterJoin:
			case DbExpressionKind.InnerJoin:
			case DbExpressionKind.LeftOuterJoin:
			case DbExpressionKind.OuterApply:
			case DbExpressionKind.Scan:
				type = MetadataHelpers.GetElementTypeUsage(e.ResultType);
				break;
			default:
				type = MetadataHelpers.GetEdmType<CollectionType>(e.ResultType).TypeUsage;
				break;
			}
			result = VisitInputExpression(e, inputVarName, type, out var fromSymbol);
			AddFromSymbol(result, inputVarName, fromSymbol);
			_symbolTable.ExitScope();
			break;
		}
		}
		if (addDefaultColumns && result.Select.IsEmpty)
		{
			AddDefaultColumns(result);
		}
		return result;
	}

	private SqlSelectStatement VisitFilterExpression(DbExpressionBinding input, DbExpression predicate, bool negatePredicate)
	{
		string varName = GetShortenedName(input.VariableName);
		Symbol fromSymbol;
		SqlSelectStatement result = VisitInputExpression(input.Expression, varName, input.VariableType, out fromSymbol);
		if (!IsCompatible(result, DbExpressionKind.Filter))
		{
			result = CreateNewSelectStatement(result, varName, input.VariableType, out fromSymbol);
		}
		_selectStatementStack.Push(result);
		_symbolTable.EnterScope();
		AddFromSymbol(result, varName, fromSymbol);
		if (negatePredicate)
		{
			result.Where.Append("NOT (");
		}
		result.Where.Append(predicate.Accept(this));
		if (negatePredicate)
		{
			result.Where.Append(")");
		}
		_symbolTable.ExitScope();
		_selectStatementStack.Pop();
		return result;
	}

	private void WrapNonQueryExtent(SqlSelectStatement result, ISqlFragment sqlFragment, DbExpressionKind expressionKind)
	{
		if (expressionKind == DbExpressionKind.Function)
		{
			result.From.Append(sqlFragment);
			return;
		}
		result.From.Append(" (");
		result.From.Append(sqlFragment);
		result.From.Append(")");
	}

	private static bool IsBuiltInFunction(EdmFunction function)
	{
		return MetadataHelpers.TryGetValueForMetadataProperty<bool>(function, "BuiltInAttribute");
	}

	private void WriteFunctionName(SqlBuilder result, EdmFunction function)
	{
		string storeFunctionName = MetadataHelpers.TryGetValueForMetadataProperty<string>(function, "StoreFunctionNameAttribute");
		if (string.IsNullOrEmpty(storeFunctionName))
		{
			storeFunctionName = function.Name;
		}
		if (IsBuiltInFunction(function))
		{
			if (MetadataHelpers.IsCanonicalFunction(function))
			{
				if (storeFunctionName == "BigCount")
				{
					result.Append("COUNT");
				}
				else
				{
					result.Append(storeFunctionName.ToUpperInvariant());
				}
			}
			else
			{
				result.Append(storeFunctionName);
			}
		}
		else
		{
			result.Append(QuoteIdentifier(storeFunctionName));
		}
	}

	private static string ByteArrayToBinaryString(byte[] binaryArray)
	{
		StringBuilder sb = new StringBuilder(binaryArray.Length * 2);
		for (int i = 0; i < binaryArray.Length; i++)
		{
			sb.Append(hexDigits[(binaryArray[i] & 0xF0) >> 4]).Append(hexDigits[binaryArray[i] & 0xF]);
		}
		return sb.ToString();
	}

	private static bool NeedsInnerQuery(IList<DbAggregate> aggregates)
	{
		foreach (DbAggregate aggregate in aggregates)
		{
			if (!IsPropertyOverVarRef(aggregate.Arguments[0]))
			{
				return true;
			}
		}
		return false;
	}

	private static bool IsPropertyOverVarRef(DbExpression expression)
	{
		if (!(expression is DbPropertyExpression propertyExpression))
		{
			return false;
		}
		if (!(propertyExpression.Instance is DbVariableReferenceExpression))
		{
			return false;
		}
		return true;
	}

	internal string GetShortenedName(string name)
	{
		if (!_shortenedNames.TryGetValue(name, out var shortened))
		{
			shortened = BuildName(_shortenedNames.Count);
			_shortenedNames[name] = shortened;
		}
		return shortened;
	}

	internal static string BuildName(int index)
	{
		if (index <= 25)
		{
			return ((char)(65 + index)).ToString();
		}
		return BuildName(index / 25) + BuildName(index % 25);
	}
}
