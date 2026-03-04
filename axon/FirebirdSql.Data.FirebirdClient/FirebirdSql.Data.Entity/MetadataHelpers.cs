using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Metadata.Edm;

namespace FirebirdSql.Data.Entity;

internal static class MetadataHelpers
{
	internal const string MaxLengthFacetName = "MaxLength";

	internal const string UnicodeFacetName = "Unicode";

	internal const string FixedLengthFacetName = "FixedLength";

	internal const string PrecisionFacetName = "Precision";

	internal const string ScaleFacetName = "Scale";

	internal const string DefaultValueFacetName = "DefaultValue";

	internal const string NullableFacetName = "Nullable";

	internal const string StoreGeneratedPatternFacetName = "StoreGeneratedPattern";

	internal static TEdmType GetEdmType<TEdmType>(TypeUsage typeUsage) where TEdmType : EdmType
	{
		return (TEdmType)typeUsage.EdmType;
	}

	internal static TypeUsage GetElementTypeUsage(TypeUsage type)
	{
		if (IsCollectionType(type))
		{
			return ((CollectionType)type.EdmType).TypeUsage;
		}
		return null;
	}

	internal static IList<EdmProperty> GetProperties(TypeUsage typeUsage)
	{
		return GetProperties(typeUsage.EdmType);
	}

	internal static IList<EdmProperty> GetProperties(EdmType edmType)
	{
		return edmType.BuiltInTypeKind switch
		{
			BuiltInTypeKind.ComplexType => ((ComplexType)edmType).Properties, 
			BuiltInTypeKind.EntityType => ((EntityType)edmType).Properties, 
			BuiltInTypeKind.RowType => ((RowType)edmType).Properties, 
			_ => new List<EdmProperty>(), 
		};
	}

	internal static bool IsCollectionType(TypeUsage typeUsage)
	{
		return IsCollectionType(typeUsage.EdmType);
	}

	internal static bool IsCollectionType(EdmType type)
	{
		return BuiltInTypeKind.CollectionType == type.BuiltInTypeKind;
	}

	internal static bool IsPrimitiveType(TypeUsage type)
	{
		return IsPrimitiveType(type.EdmType);
	}

	internal static bool IsPrimitiveType(EdmType type)
	{
		return BuiltInTypeKind.PrimitiveType == type.BuiltInTypeKind;
	}

	internal static bool IsRowType(TypeUsage type)
	{
		return IsRowType(type.EdmType);
	}

	internal static bool IsRowType(EdmType type)
	{
		return BuiltInTypeKind.RowType == type.BuiltInTypeKind;
	}

	internal static bool TryGetPrimitiveTypeKind(TypeUsage type, out PrimitiveTypeKind typeKind)
	{
		if (type != null && type.EdmType != null && type.EdmType.BuiltInTypeKind == BuiltInTypeKind.PrimitiveType)
		{
			typeKind = ((PrimitiveType)type.EdmType).PrimitiveTypeKind;
			return true;
		}
		typeKind = PrimitiveTypeKind.Binary;
		return false;
	}

	internal static PrimitiveTypeKind GetPrimitiveTypeKind(TypeUsage type)
	{
		if (!TryGetPrimitiveTypeKind(type, out var returnValue))
		{
			throw new NotSupportedException("Cannot create parameter of non-primitive type");
		}
		return returnValue;
	}

	internal static T TryGetValueForMetadataProperty<T>(MetadataItem item, string propertyName)
	{
		if (!item.MetadataProperties.TryGetValue(propertyName, ignoreCase: true, out var property))
		{
			return default(T);
		}
		return (T)property.Value;
	}

	internal static bool IsPrimitiveType(TypeUsage type, PrimitiveTypeKind primitiveType)
	{
		if (TryGetPrimitiveTypeKind(type, out var typeKind))
		{
			return typeKind == primitiveType;
		}
		return false;
	}

	internal static T GetFacetValueOrDefault<T>(TypeUsage type, string facetName, T defaultValue)
	{
		if (type.Facets.TryGetValue(facetName, ignoreCase: false, out var facet) && facet.Value != null && !facet.IsUnbounded)
		{
			return (T)facet.Value;
		}
		return defaultValue;
	}

	internal static bool IsFacetValueConstant(TypeUsage type, string facetName)
	{
		return GetFacet(((PrimitiveType)type.EdmType).FacetDescriptions, facetName).IsConstant;
	}

	private static FacetDescription GetFacet(IEnumerable<FacetDescription> facetCollection, string facetName)
	{
		foreach (FacetDescription facetDescription in facetCollection)
		{
			if (facetDescription.FacetName == facetName)
			{
				return facetDescription;
			}
		}
		return null;
	}

	internal static bool TryGetTypeFacetDescriptionByName(EdmType edmType, string facetName, out FacetDescription facetDescription)
	{
		facetDescription = null;
		if (IsPrimitiveType(edmType))
		{
			foreach (FacetDescription fd in ((PrimitiveType)edmType).FacetDescriptions)
			{
				if (facetName.Equals(fd.FacetName, StringComparison.OrdinalIgnoreCase))
				{
					facetDescription = fd;
					return true;
				}
			}
		}
		return false;
	}

	internal static bool IsNullable(TypeUsage type)
	{
		if (type.Facets.TryGetValue("Nullable", ignoreCase: false, out var nullableFacet))
		{
			return (bool)nullableFacet.Value;
		}
		return false;
	}

	internal static bool TryGetMaxLength(TypeUsage type, out int? maxLength)
	{
		if (!IsPrimitiveType(type, PrimitiveTypeKind.String) && !IsPrimitiveType(type, PrimitiveTypeKind.Binary))
		{
			maxLength = 0;
			return false;
		}
		return TryGetIntFacetValue(type, "MaxLength", out maxLength);
	}

	internal static bool TryGetIntFacetValue(TypeUsage type, string facetName, out int? intValue)
	{
		intValue = 0;
		if (type.Facets.TryGetValue(facetName, ignoreCase: false, out var intFacet) && intFacet.Value != null)
		{
			if (!intFacet.IsUnbounded)
			{
				intValue = (int)intFacet.Value;
			}
			else
			{
				intValue = null;
			}
			return true;
		}
		return false;
	}

	internal static bool TryGetIsFixedLength(TypeUsage type, out bool isFixedLength)
	{
		if (!IsPrimitiveType(type, PrimitiveTypeKind.String) && !IsPrimitiveType(type, PrimitiveTypeKind.Binary))
		{
			isFixedLength = false;
			return false;
		}
		return TryGetBooleanFacetValue(type, "FixedLength", out isFixedLength);
	}

	internal static bool TryGetBooleanFacetValue(TypeUsage type, string facetName, out bool boolValue)
	{
		boolValue = false;
		if (type.Facets.TryGetValue(facetName, ignoreCase: false, out var boolFacet) && boolFacet.Value != null)
		{
			boolValue = (bool)boolFacet.Value;
			return true;
		}
		return false;
	}

	internal static bool TryGetIsUnicode(TypeUsage type, out bool isUnicode)
	{
		if (!IsPrimitiveType(type, PrimitiveTypeKind.String))
		{
			isUnicode = false;
			return false;
		}
		return TryGetBooleanFacetValue(type, "Unicode", out isUnicode);
	}

	internal static bool IsCanonicalFunction(EdmFunction function)
	{
		return function.NamespaceName == "Edm";
	}

	internal static bool IsStoreFunction(EdmFunction function)
	{
		return !IsCanonicalFunction(function);
	}

	internal static ParameterDirection ParameterModeToParameterDirection(ParameterMode mode)
	{
		return mode switch
		{
			ParameterMode.In => ParameterDirection.Input, 
			ParameterMode.InOut => ParameterDirection.InputOutput, 
			ParameterMode.Out => ParameterDirection.Output, 
			ParameterMode.ReturnValue => ParameterDirection.ReturnValue, 
			_ => (ParameterDirection)0, 
		};
	}

	internal static string GetTableName(EntitySetBase entitySetBase)
	{
		string tableName = TryGetValueForMetadataProperty<string>(entitySetBase, "Table");
		if (string.IsNullOrEmpty(tableName))
		{
			return entitySetBase.Name;
		}
		return tableName;
	}

	private static bool IsStoreGeneratedPattern(EdmMember member, StoreGeneratedPattern pattern)
	{
		if (member.TypeUsage.Facets.TryGetValue("StoreGeneratedPattern", ignoreCase: false, out var item))
		{
			return (StoreGeneratedPattern)item.Value == pattern;
		}
		return false;
	}

	internal static bool IsStoreGeneratedComputed(EdmMember member)
	{
		return IsStoreGeneratedPattern(member, StoreGeneratedPattern.Computed);
	}

	internal static bool IsStoreGeneratedIdentity(EdmMember member)
	{
		return IsStoreGeneratedPattern(member, StoreGeneratedPattern.Identity);
	}

	internal static bool IsStoreGenerated(EdmMember member)
	{
		if (!IsStoreGeneratedComputed(member))
		{
			return IsStoreGeneratedIdentity(member);
		}
		return true;
	}
}
