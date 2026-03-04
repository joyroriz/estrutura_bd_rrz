namespace FirebirdSql.Data.Common;

internal static class PageSizeHelper
{
	public static bool IsValidPageSize(int value)
	{
		if (value != 1024 && value != 2048 && value != 4096 && value != 8192)
		{
			return value == 16384;
		}
		return true;
	}
}
