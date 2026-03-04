using System;
using System.Runtime.InteropServices;

namespace FirebirdSql.Data.Common;

internal static class Marshal2
{
	public static int SizeOf<T>()
	{
		return Marshal.SizeOf(typeof(T));
	}

	public static T PtrToStructure<T>(IntPtr ptr)
	{
		return (T)Marshal.PtrToStructure(ptr, typeof(T));
	}

	public static void DestroyStructure<T>(IntPtr ptr)
	{
		Marshal.DestroyStructure(ptr, typeof(T));
	}
}
