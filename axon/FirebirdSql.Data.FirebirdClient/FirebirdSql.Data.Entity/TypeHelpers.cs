using System.Data.Metadata.Edm;

namespace FirebirdSql.Data.Entity;

internal static class TypeHelpers
{
	public static bool TryGetPrecision(TypeUsage tu, out byte precision)
	{
		precision = 0;
		if (tu.Facets.TryGetValue("Precision", ignoreCase: false, out var f) && !f.IsUnbounded && f.Value != null)
		{
			precision = (byte)f.Value;
			return true;
		}
		return false;
	}

	public static bool TryGetMaxLength(TypeUsage tu, out int maxLength)
	{
		maxLength = 0;
		if (tu.Facets.TryGetValue("MaxLength", ignoreCase: false, out var f) && !f.IsUnbounded && f.Value != null)
		{
			maxLength = (int)f.Value;
			return true;
		}
		return false;
	}

	public static bool TryGetScale(TypeUsage tu, out byte scale)
	{
		scale = 0;
		if (tu.Facets.TryGetValue("Scale", ignoreCase: false, out var f) && !f.IsUnbounded && f.Value != null)
		{
			scale = (byte)f.Value;
			return true;
		}
		return false;
	}
}
