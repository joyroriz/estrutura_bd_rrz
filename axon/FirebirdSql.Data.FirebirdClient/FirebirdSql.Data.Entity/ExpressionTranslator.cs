using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data.Common.CommandTrees;
using System.Data.Metadata.Edm;
using System.Globalization;
using System.Text;
using FirebirdSql.Data.FirebirdClient;

namespace FirebirdSql.Data.Entity;

internal class ExpressionTranslator : DbExpressionVisitor
{
	private readonly StringBuilder _commandText;

	private readonly DbModificationCommandTree _commandTree;

	private readonly List<DbParameter> _parameters;

	private readonly Dictionary<EdmMember, List<DbParameter>> _memberValues;

	private readonly bool generateParameters;

	private int _parameterNameCount;

	internal List<DbParameter> Parameters => _parameters;

	internal Dictionary<EdmMember, List<DbParameter>> MemberValues => _memberValues;

	public override void Visit(DbApplyExpression expression)
	{
		throw new NotSupportedException("Visit(\"ApplyExpression\") is not supported.");
	}

	public override void Visit(DbArithmeticExpression expression)
	{
		throw new NotSupportedException("Visit(\"ArithmeticExpression\") is not supported.");
	}

	public override void Visit(DbCaseExpression expression)
	{
		throw new NotSupportedException("Visit(\"CaseExpression\") is not supported.");
	}

	public override void Visit(DbCastExpression expression)
	{
		throw new NotSupportedException("Visit(\"CastExpression\") is not supported.");
	}

	public override void Visit(DbCrossJoinExpression expression)
	{
		throw new NotSupportedException("Visit(\"CrossJoinExpression\") is not supported.");
	}

	public override void Visit(DbDerefExpression expression)
	{
		throw new NotSupportedException("Visit(\"DerefExpression\") is not supported.");
	}

	public override void Visit(DbDistinctExpression expression)
	{
		throw new NotSupportedException("Visit(\"DistinctExpression\") is not supported.");
	}

	public override void Visit(DbElementExpression expression)
	{
		throw new NotSupportedException("Visit(\"ElementExpression\") is not supported.");
	}

	public override void Visit(DbEntityRefExpression expression)
	{
		throw new NotSupportedException("Visit(\"EntityRefExpression\") is not supported.");
	}

	public override void Visit(DbExceptExpression expression)
	{
		throw new NotSupportedException("Visit(\"ExceptExpression\") is not supported.");
	}

	public override void Visit(DbExpression expression)
	{
		throw new NotSupportedException("Visit(\"Expression\") is not supported.");
	}

	public override void Visit(DbFilterExpression expression)
	{
		throw new NotSupportedException("Visit(\"FilterExpression\") is not supported.");
	}

	public override void Visit(DbFunctionExpression expression)
	{
		throw new NotSupportedException("Visit(\"FunctionExpression\") is not supported.");
	}

	public override void Visit(DbGroupByExpression expression)
	{
		throw new NotSupportedException("Visit(\"GroupByExpression\") is not supported.");
	}

	public override void Visit(DbIntersectExpression expression)
	{
		throw new NotSupportedException("Visit(\"IntersectExpression\") is not supported.");
	}

	public override void Visit(DbIsEmptyExpression expression)
	{
		throw new NotSupportedException("Visit(\"IsEmptyExpression\") is not supported.");
	}

	public override void Visit(DbIsOfExpression expression)
	{
		throw new NotSupportedException("Visit(\"IsOfExpression\") is not supported.");
	}

	public override void Visit(DbJoinExpression expression)
	{
		throw new NotSupportedException("Visit(\"JoinExpression\") is not supported.");
	}

	public override void Visit(DbLikeExpression expression)
	{
		throw new NotSupportedException("Visit(\"LikeExpression\") is not supported.");
	}

	public override void Visit(DbLimitExpression expression)
	{
		throw new NotSupportedException("Visit(\"LimitExpression\") is not supported.");
	}

	public override void Visit(DbOfTypeExpression expression)
	{
		throw new NotSupportedException("Visit(\"OfTypeExpression\") is not supported.");
	}

	public override void Visit(DbParameterReferenceExpression expression)
	{
		throw new NotSupportedException("Visit(\"ParameterReferenceExpression\") is not supported.");
	}

	public override void Visit(DbProjectExpression expression)
	{
		throw new NotSupportedException("Visit(\"ProjectExpression\") is not supported.");
	}

	public override void Visit(DbQuantifierExpression expression)
	{
		throw new NotSupportedException("Visit(\"QuantifierExpression\") is not supported.");
	}

	public override void Visit(DbRefExpression expression)
	{
		throw new NotSupportedException("Visit(\"RefExpression\") is not supported.");
	}

	public override void Visit(DbRefKeyExpression expression)
	{
		throw new NotSupportedException("Visit(\"RefKeyExpression\") is not supported.");
	}

	public override void Visit(DbRelationshipNavigationExpression expression)
	{
		throw new NotSupportedException("Visit(\"RelationshipNavigationExpression\") is not supported.");
	}

	public override void Visit(DbSkipExpression expression)
	{
		throw new NotSupportedException("Visit(\"SkipExpression\") is not supported.");
	}

	public override void Visit(DbSortExpression expression)
	{
		throw new NotSupportedException("Visit(\"SortExpression\") is not supported.");
	}

	public override void Visit(DbTreatExpression expression)
	{
		throw new NotSupportedException("Visit(\"TreatExpression\") is not supported.");
	}

	public override void Visit(DbUnionAllExpression expression)
	{
		throw new NotSupportedException("Visit(\"UnionAllExpression\") is not supported.");
	}

	public override void Visit(DbVariableReferenceExpression expression)
	{
		throw new NotSupportedException("Visit(\"VariableReferenceExpression\") is not supported.");
	}

	public override void Visit(DbAndExpression expression)
	{
		VisitBinary(expression, " AND ");
	}

	public override void Visit(DbOrExpression expression)
	{
		VisitBinary(expression, " OR ");
	}

	public override void Visit(DbComparisonExpression expression)
	{
		VisitBinary(expression, " = ");
		RegisterMemberValue(expression.Left, expression.Right);
	}

	public override void Visit(DbIsNullExpression expression)
	{
		expression.Argument.Accept(this);
		_commandText.Append(" IS NULL");
	}

	public override void Visit(DbNotExpression expression)
	{
		_commandText.Append("NOT (");
		expression.Accept(this);
		_commandText.Append(")");
	}

	public override void Visit(DbConstantExpression expression)
	{
		if (generateParameters)
		{
			FbParameter parameter = CreateParameter(expression.Value, expression.ResultType);
			_commandText.Append(parameter.ParameterName);
			return;
		}
		using SqlWriter writer = new SqlWriter(_commandText);
		SqlGenerator sqlGenerator = new SqlGenerator();
		sqlGenerator.WriteSql(writer, expression.Accept(sqlGenerator));
	}

	public override void Visit(DbScanExpression expression)
	{
		_commandText.Append(SqlGenerator.GetTargetSql(expression.Target));
	}

	public override void Visit(DbPropertyExpression expression)
	{
		_commandText.Append(DmlSqlGenerator.GenerateMemberSql(expression.Property));
	}

	public override void Visit(DbNullExpression expression)
	{
		_commandText.Append("NULL");
	}

	public override void Visit(DbNewInstanceExpression expression)
	{
		bool first = true;
		foreach (DbExpression argument in expression.Arguments)
		{
			if (first)
			{
				first = false;
			}
			else
			{
				_commandText.Append(", ");
			}
			argument.Accept(this);
		}
	}

	internal ExpressionTranslator(StringBuilder commandText, DbModificationCommandTree commandTree, bool preserveMemberValues, bool generateParameters)
	{
		_commandText = commandText;
		_commandTree = commandTree;
		_parameters = new List<DbParameter>();
		_memberValues = (preserveMemberValues ? new Dictionary<EdmMember, List<DbParameter>>() : null);
		this.generateParameters = generateParameters;
	}

	internal FbParameter CreateParameter(object value, TypeUsage type)
	{
		string name = "@p" + _parameterNameCount.ToString(CultureInfo.InvariantCulture);
		_parameterNameCount++;
		FbParameter parameter = FbProviderServices.CreateSqlParameter(name, type, ParameterMode.In, value);
		_parameters.Add(parameter);
		return parameter;
	}

	internal void RegisterMemberValue(DbExpression propertyExpression, DbExpression value)
	{
		if (_memberValues == null)
		{
			return;
		}
		EdmMember property = ((DbPropertyExpression)propertyExpression).Property;
		if (value.ExpressionKind != DbExpressionKind.Null)
		{
			DbParameter p = _parameters[_parameters.Count - 1];
			if (!_memberValues.ContainsKey(property))
			{
				_memberValues.Add(property, new List<DbParameter>(new DbParameter[1] { p }));
			}
			else
			{
				_memberValues[property].Add(p);
			}
		}
	}

	private void VisitBinary(DbBinaryExpression expression, string separator)
	{
		_commandText.Append("(");
		expression.Left.Accept(this);
		_commandText.Append(separator);
		expression.Right.Accept(this);
		_commandText.Append(")");
	}
}
