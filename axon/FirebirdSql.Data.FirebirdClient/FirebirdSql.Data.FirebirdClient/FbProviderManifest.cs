using System;
using System.Collections.ObjectModel;
using System.Data;
using System.Data.Common;
using System.Data.Metadata.Edm;
using System.Reflection;
using System.Text;
using System.Xml;
using FirebirdSql.Data.Entity;

namespace FirebirdSql.Data.FirebirdClient;

public class FbProviderManifest : DbXmlEnabledProviderManifest
{
	internal const int BinaryMaxSize = int.MaxValue;

	internal const int AsciiVarcharMaxSize = 32765;

	internal const int UnicodeVarcharMaxSize = 8191;

	internal const char LikeEscapeCharacter = '\\';

	private ReadOnlyCollection<PrimitiveType> _primitiveTypes;

	private ReadOnlyCollection<EdmFunction> _functions;

	public FbProviderManifest(string manifestToken)
		: base(GetProviderManifest())
	{
	}

	internal static XmlReader GetProviderManifest()
	{
		return GetXmlResource(GetManifestResourceName());
	}

	protected override XmlReader GetDbInformation(string informationType)
	{
		if (informationType == DbProviderManifest.StoreSchemaDefinition)
		{
			return GetStoreSchemaDescription(informationType);
		}
		if (informationType == DbProviderManifest.StoreSchemaMapping)
		{
			return GetStoreSchemaMapping(informationType);
		}
		throw new ProviderIncompatibleException($"The provider returned null for the informationType '{informationType}'.");
	}

	public override ReadOnlyCollection<PrimitiveType> GetStoreTypes()
	{
		if (_primitiveTypes == null)
		{
			_primitiveTypes = base.GetStoreTypes();
		}
		return _primitiveTypes;
	}

	public override ReadOnlyCollection<EdmFunction> GetStoreFunctions()
	{
		if (_functions == null)
		{
			_functions = base.GetStoreFunctions();
		}
		return _functions;
	}

	public override TypeUsage GetEdmType(TypeUsage storeType)
	{
		if (storeType == null)
		{
			throw new ArgumentNullException("storeType");
		}
		string storeTypeName = storeType.EdmType.Name.ToLowerInvariant();
		if (!base.StoreTypeNameToEdmPrimitiveType.ContainsKey(storeTypeName))
		{
			throw new ArgumentException($"The underlying provider does not support the type '{storeTypeName}'.");
		}
		PrimitiveType edmPrimitiveType = base.StoreTypeNameToEdmPrimitiveType[storeTypeName];
		int maxLength = 0;
		bool isUnicode = true;
		bool isFixedLen = false;
		bool isUnbounded = true;
		PrimitiveTypeKind newPrimitiveTypeKind;
		switch (storeTypeName)
		{
		case "smallint":
		case "int":
		case "bigint":
		case "smallint_bool":
		case "float":
		case "double":
		case "guid":
			return TypeUsage.CreateDefaultTypeUsage(edmPrimitiveType);
		case "decimal":
		case "numeric":
		{
			if (TypeHelpers.TryGetPrecision(storeType, out var precision) && TypeHelpers.TryGetScale(storeType, out var scale))
			{
				return TypeUsage.CreateDecimalTypeUsage(edmPrimitiveType, precision, scale);
			}
			return TypeUsage.CreateDecimalTypeUsage(edmPrimitiveType);
		}
		case "varchar":
			newPrimitiveTypeKind = PrimitiveTypeKind.String;
			isUnbounded = !TypeHelpers.TryGetMaxLength(storeType, out maxLength);
			isUnicode = true;
			isFixedLen = false;
			break;
		case "char":
			newPrimitiveTypeKind = PrimitiveTypeKind.String;
			isUnbounded = !TypeHelpers.TryGetMaxLength(storeType, out maxLength);
			isUnicode = true;
			isFixedLen = true;
			break;
		case "timestamp":
			return TypeUsage.CreateDateTimeTypeUsage(edmPrimitiveType, null);
		case "date":
			return TypeUsage.CreateDateTimeTypeUsage(edmPrimitiveType, null);
		case "time":
			return TypeUsage.CreateTimeTypeUsage(edmPrimitiveType, null);
		case "blob":
			newPrimitiveTypeKind = PrimitiveTypeKind.Binary;
			isUnbounded = true;
			isFixedLen = false;
			break;
		case "clob":
			newPrimitiveTypeKind = PrimitiveTypeKind.String;
			isUnbounded = true;
			isUnicode = true;
			isFixedLen = false;
			break;
		default:
			throw new NotSupportedException($"The underlying provider does not support the type '{storeTypeName}'.");
		}
		switch (newPrimitiveTypeKind)
		{
		case PrimitiveTypeKind.String:
			if (!isUnbounded)
			{
				return TypeUsage.CreateStringTypeUsage(edmPrimitiveType, isUnicode, isFixedLen, maxLength);
			}
			return TypeUsage.CreateStringTypeUsage(edmPrimitiveType, isUnicode, isFixedLen);
		case PrimitiveTypeKind.Binary:
			if (!isUnbounded)
			{
				return TypeUsage.CreateBinaryTypeUsage(edmPrimitiveType, isFixedLen, maxLength);
			}
			return TypeUsage.CreateBinaryTypeUsage(edmPrimitiveType, isFixedLen);
		default:
			throw new NotSupportedException($"The underlying provider does not support the type '{storeTypeName}'.");
		}
	}

	public override TypeUsage GetStoreType(TypeUsage edmType)
	{
		if (edmType == null)
		{
			throw new ArgumentNullException("edmType");
		}
		if (!(edmType.EdmType is PrimitiveType primitiveType))
		{
			throw new ArgumentException($"The underlying provider does not support the type '{edmType}'.");
		}
		ReadOnlyMetadataCollection<Facet> facets = edmType.Facets;
		switch (primitiveType.PrimitiveTypeKind)
		{
		case PrimitiveTypeKind.Boolean:
			return TypeUsage.CreateDefaultTypeUsage(base.StoreTypeNameToStorePrimitiveType["smallint_bool"]);
		case PrimitiveTypeKind.Int16:
			return TypeUsage.CreateDefaultTypeUsage(base.StoreTypeNameToStorePrimitiveType["smallint"]);
		case PrimitiveTypeKind.Int32:
			return TypeUsage.CreateDefaultTypeUsage(base.StoreTypeNameToStorePrimitiveType["int"]);
		case PrimitiveTypeKind.Int64:
			return TypeUsage.CreateDefaultTypeUsage(base.StoreTypeNameToStorePrimitiveType["bigint"]);
		case PrimitiveTypeKind.Double:
			return TypeUsage.CreateDefaultTypeUsage(base.StoreTypeNameToStorePrimitiveType["double"]);
		case PrimitiveTypeKind.Single:
			return TypeUsage.CreateDefaultTypeUsage(base.StoreTypeNameToStorePrimitiveType["float"]);
		case PrimitiveTypeKind.Decimal:
		{
			if (!TypeHelpers.TryGetPrecision(edmType, out var precision2))
			{
				precision2 = 9;
			}
			if (!TypeHelpers.TryGetScale(edmType, out var scale))
			{
				scale = 0;
			}
			return TypeUsage.CreateDecimalTypeUsage(base.StoreTypeNameToStorePrimitiveType["decimal"], precision2, scale);
		}
		case PrimitiveTypeKind.Binary:
		{
			bool num = facets["FixedLength"].Value != null && (bool)facets["FixedLength"].Value;
			Facet f = facets["MaxLength"];
			bool isMaxLength = f.IsUnbounded || f.Value == null || (int)f.Value > int.MaxValue;
			int maxLength = ((!isMaxLength) ? ((int)f.Value) : int.MinValue);
			if (num)
			{
				return TypeUsage.CreateBinaryTypeUsage(base.StoreTypeNameToStorePrimitiveType["blob"], isFixedLength: true, maxLength);
			}
			if (isMaxLength)
			{
				return TypeUsage.CreateBinaryTypeUsage(base.StoreTypeNameToStorePrimitiveType["blob"], isFixedLength: false);
			}
			return TypeUsage.CreateBinaryTypeUsage(base.StoreTypeNameToStorePrimitiveType["blob"], isFixedLength: false, maxLength);
		}
		case PrimitiveTypeKind.String:
		{
			bool isUnicode = facets["Unicode"].Value == null || (bool)facets["Unicode"].Value;
			bool isFixedLength = facets["FixedLength"].Value != null && (bool)facets["FixedLength"].Value;
			Facet f2 = facets["MaxLength"];
			bool isMaxLength2 = f2.IsUnbounded || f2.Value == null || (int)f2.Value > (isUnicode ? 8191 : 32765);
			int maxLength2 = ((!isMaxLength2) ? ((int)f2.Value) : int.MinValue);
			if (isUnicode)
			{
				if (isFixedLength)
				{
					return TypeUsage.CreateStringTypeUsage(base.StoreTypeNameToStorePrimitiveType["char"], isUnicode: true, isFixedLength: true, maxLength2);
				}
				if (isMaxLength2)
				{
					return TypeUsage.CreateStringTypeUsage(base.StoreTypeNameToStorePrimitiveType["clob"], isUnicode: true, isFixedLength: false);
				}
				return TypeUsage.CreateStringTypeUsage(base.StoreTypeNameToStorePrimitiveType["varchar"], isUnicode: true, isFixedLength: false, maxLength2);
			}
			if (isFixedLength)
			{
				return TypeUsage.CreateStringTypeUsage(base.StoreTypeNameToStorePrimitiveType["char"], isUnicode: false, isFixedLength: true, maxLength2);
			}
			if (isMaxLength2)
			{
				return TypeUsage.CreateStringTypeUsage(base.StoreTypeNameToStorePrimitiveType["clob"], isUnicode: false, isFixedLength: false);
			}
			return TypeUsage.CreateStringTypeUsage(base.StoreTypeNameToStorePrimitiveType["varchar"], isUnicode: false, isFixedLength: false, maxLength2);
		}
		case PrimitiveTypeKind.DateTime:
		{
			byte precision;
			bool useTimestamp = !TypeHelpers.TryGetPrecision(edmType, out precision) || ((precision != 0) ? true : false);
			return TypeUsage.CreateDefaultTypeUsage(useTimestamp ? base.StoreTypeNameToStorePrimitiveType["timestamp"] : base.StoreTypeNameToStorePrimitiveType["date"]);
		}
		case PrimitiveTypeKind.Time:
			return TypeUsage.CreateDefaultTypeUsage(base.StoreTypeNameToStorePrimitiveType["time"]);
		case PrimitiveTypeKind.Guid:
			return TypeUsage.CreateDefaultTypeUsage(base.StoreTypeNameToStorePrimitiveType["guid"]);
		default:
			throw new NotSupportedException($"There is no store type corresponding to the EDM type '{edmType}' of primitive type '{primitiveType.PrimitiveTypeKind}'.");
		}
	}

	private XmlReader GetStoreSchemaMapping(string mslName)
	{
		return GetXmlResource(GetStoreSchemaResourceName(mslName, "msl"));
	}

	private XmlReader GetStoreSchemaDescription(string ssdlName)
	{
		return GetXmlResource(GetStoreSchemaResourceName(ssdlName, "ssdl"));
	}

	private static XmlReader GetXmlResource(string resourceName)
	{
		return XmlReader.Create(Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName));
	}

	private static string GetManifestResourceName()
	{
		return "FirebirdSql.Data.Entity.ProviderManifest.xml";
	}

	private static string GetStoreSchemaResourceName(string name, string type)
	{
		return $"FirebirdSql.Data.Entity.{name}.{type}";
	}

	public override bool SupportsEscapingLikeArgument(out char escapeCharacter)
	{
		escapeCharacter = '\\';
		return true;
	}

	public override string EscapeLikeArgument(string argument)
	{
		StringBuilder stringBuilder = new StringBuilder(argument);
		stringBuilder.Replace('\\'.ToString(), '\\'.ToString() + '\\');
		stringBuilder.Replace("%", "\\%");
		stringBuilder.Replace("_", "\\_");
		return stringBuilder.ToString();
	}
}
