using System.Runtime.InteropServices;

namespace RestSharp;

/// <summary>
/// Format strings for commonly-used date formats
/// </summary>
[StructLayout(LayoutKind.Sequential, Size = 1)]
public struct DateFormat
{
	/// <summary>
	/// .NET format string for ISO 8601 date format
	/// </summary>
	public const string ISO_8601 = "s";

	/// <summary>
	/// .NET format string for roundtrip date format
	/// </summary>
	public const string ROUND_TRIP = "u";
}
