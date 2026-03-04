using System;

namespace FirebirdSql.Data.Common;

internal static class TimeoutHelper
{
	public static readonly TimeSpan InfiniteTimeSpan = new TimeSpan(0, 0, 0, 0, -1);
}
