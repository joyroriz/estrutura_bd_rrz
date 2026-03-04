using System.Runtime.InteropServices;

namespace FirebirdSql.Data.Client.Native.Marshalers;

internal struct XSQLDA
{
	public short version;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 8)]
	public string sqldaid;

	public int sqldabc;

	public short sqln;

	public short sqld;
}
