using System.Threading;

namespace FirebirdSql.Data.Common;

internal static class Volatile2
{
	public static int Read(ref int location)
	{
		return Thread.VolatileRead(ref location);
	}

	public static void Write(ref int location, int value)
	{
		Thread.VolatileWrite(ref location, value);
	}
}
