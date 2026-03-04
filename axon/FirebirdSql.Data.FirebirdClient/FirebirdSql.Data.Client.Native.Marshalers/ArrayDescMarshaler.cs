using System;
using System.Runtime.InteropServices;
using FirebirdSql.Data.Common;

namespace FirebirdSql.Data.Client.Native.Marshalers;

internal static class ArrayDescMarshaler
{
	public static void CleanUpNativeData(ref IntPtr pNativeData)
	{
		if (pNativeData != IntPtr.Zero)
		{
			Marshal2.DestroyStructure<ArrayDescMarshal>(pNativeData);
			for (int i = 0; i < 16; i++)
			{
				Marshal2.DestroyStructure<ArrayBoundMarshal>(pNativeData + ArrayDescMarshal.ComputeLength(i));
			}
			Marshal.FreeHGlobal(pNativeData);
			pNativeData = IntPtr.Zero;
		}
	}

	public static IntPtr MarshalManagedToNative(ArrayDesc descriptor)
	{
		ArrayDescMarshal arrayDesc = default(ArrayDescMarshal);
		arrayDesc.DataType = descriptor.DataType;
		arrayDesc.Scale = (byte)descriptor.Scale;
		arrayDesc.Length = descriptor.Length;
		arrayDesc.FieldName = descriptor.FieldName;
		arrayDesc.RelationName = descriptor.RelationName;
		arrayDesc.Dimensions = descriptor.Dimensions;
		arrayDesc.Flags = descriptor.Flags;
		ArrayBoundMarshal[] arrayBounds = new ArrayBoundMarshal[descriptor.Bounds.Length];
		for (int i = 0; i < descriptor.Dimensions; i++)
		{
			arrayBounds[i].LowerBound = (short)descriptor.Bounds[i].LowerBound;
			arrayBounds[i].UpperBound = (short)descriptor.Bounds[i].UpperBound;
		}
		return MarshalManagedToNative(arrayDesc, arrayBounds);
	}

	public static IntPtr MarshalManagedToNative(ArrayDescMarshal arrayDesc, ArrayBoundMarshal[] arrayBounds)
	{
		IntPtr ptr = Marshal.AllocHGlobal(ArrayDescMarshal.ComputeLength(arrayBounds.Length));
		Marshal.StructureToPtr((object)arrayDesc, ptr, fDeleteOld: true);
		for (int i = 0; i < arrayBounds.Length; i++)
		{
			Marshal.StructureToPtr((object)arrayBounds[i], ptr + ArrayDescMarshal.ComputeLength(i), fDeleteOld: true);
		}
		return ptr;
	}
}
