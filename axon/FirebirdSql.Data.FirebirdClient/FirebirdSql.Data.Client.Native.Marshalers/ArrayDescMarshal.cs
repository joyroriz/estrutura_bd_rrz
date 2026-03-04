using System.Runtime.InteropServices;
using FirebirdSql.Data.Common;

namespace FirebirdSql.Data.Client.Native.Marshalers;

internal struct ArrayDescMarshal
{
	public byte DataType;

	public byte Scale;

	public short Length;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
	public string FieldName;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
	public string RelationName;

	public short Dimensions;

	public short Flags;

	public static int ComputeLength(int n)
	{
		return Marshal2.SizeOf<ArrayDescMarshal>() + n * Marshal2.SizeOf<ArrayBoundMarshal>();
	}
}
