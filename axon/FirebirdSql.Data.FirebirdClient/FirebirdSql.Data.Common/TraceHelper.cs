#define TRACE
using System.Diagnostics;

namespace FirebirdSql.Data.Common;

internal static class TraceHelper
{
	public const string Name = "FirebirdSql.Data.FirebirdClient";

	public const string ConditionalSymbol = "TRACE";

	private static TraceSource _instance;

	public static bool HasListeners => _instance.Listeners.Count > 0;

	static TraceHelper()
	{
		_instance = new TraceSource("FirebirdSql.Data.FirebirdClient", SourceLevels.All);
	}

	public static void Trace(TraceEventType eventType, string message)
	{
		_instance.TraceEvent(eventType, 0, message);
		_instance.Flush();
	}
}
