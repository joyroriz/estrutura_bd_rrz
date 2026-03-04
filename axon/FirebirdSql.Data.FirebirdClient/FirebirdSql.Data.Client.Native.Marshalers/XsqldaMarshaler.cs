using System;
using System.IO;
using System.Runtime.InteropServices;
using FirebirdSql.Data.Common;

namespace FirebirdSql.Data.Client.Native.Marshalers;

internal static class XsqldaMarshaler
{
	private static int sizeofXSQLDA = Marshal2.SizeOf<XSQLDA>();

	private static int sizeofXSQLVAR = Marshal2.SizeOf<XSQLVAR>();

	public static void CleanUpNativeData(ref IntPtr pNativeData)
	{
		if (!(pNativeData != IntPtr.Zero))
		{
			return;
		}
		XSQLDA xsqlda = Marshal2.PtrToStructure<XSQLDA>(pNativeData);
		Marshal2.DestroyStructure<XSQLDA>(pNativeData);
		for (int i = 0; i < xsqlda.sqln; i++)
		{
			IntPtr intPtr = GetIntPtr(pNativeData, ComputeLength(i));
			XSQLVAR sqlvar = new XSQLVAR();
			MarshalXSQLVARNativeToManaged(intPtr, sqlvar, onlyPointers: true);
			if (sqlvar.sqldata != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(sqlvar.sqldata);
				sqlvar.sqldata = IntPtr.Zero;
			}
			if (sqlvar.sqlind != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(sqlvar.sqlind);
				sqlvar.sqlind = IntPtr.Zero;
			}
			Marshal2.DestroyStructure<XSQLVAR>(intPtr);
		}
		Marshal.FreeHGlobal(pNativeData);
		pNativeData = IntPtr.Zero;
	}

	public static IntPtr MarshalManagedToNative(Charset charset, Descriptor descriptor)
	{
		XSQLDA xSQLDA = default(XSQLDA);
		xSQLDA.version = descriptor.Version;
		xSQLDA.sqln = descriptor.Count;
		xSQLDA.sqld = descriptor.ActualCount;
		XSQLDA xsqlda = xSQLDA;
		XSQLVAR[] xsqlvar = new XSQLVAR[descriptor.Count];
		for (int i = 0; i < xsqlvar.Length; i++)
		{
			xsqlvar[i] = new XSQLVAR
			{
				sqltype = descriptor[i].DataType,
				sqlscale = descriptor[i].NumericScale,
				sqlsubtype = descriptor[i].SubType,
				sqllen = descriptor[i].Length
			};
			if (descriptor[i].HasDataType() && descriptor[i].DbDataType != DbDataType.Null)
			{
				byte[] buffer = descriptor[i].DbValue.GetBytes();
				xsqlvar[i].sqldata = Marshal.AllocHGlobal(buffer.Length);
				Marshal.Copy(buffer, 0, xsqlvar[i].sqldata, buffer.Length);
			}
			else
			{
				xsqlvar[i].sqldata = Marshal.AllocHGlobal(0);
			}
			xsqlvar[i].sqlind = Marshal.AllocHGlobal(Marshal2.SizeOf<short>());
			Marshal.WriteInt16(xsqlvar[i].sqlind, descriptor[i].NullFlag);
			xsqlvar[i].sqlname = GetStringBuffer(charset, descriptor[i].Name);
			xsqlvar[i].sqlname_length = (short)descriptor[i].Name.Length;
			xsqlvar[i].relname = GetStringBuffer(charset, descriptor[i].Relation);
			xsqlvar[i].relname_length = (short)descriptor[i].Relation.Length;
			xsqlvar[i].ownername = GetStringBuffer(charset, descriptor[i].Owner);
			xsqlvar[i].ownername_length = (short)descriptor[i].Owner.Length;
			xsqlvar[i].aliasname = GetStringBuffer(charset, descriptor[i].Alias);
			xsqlvar[i].aliasname_length = (short)descriptor[i].Alias.Length;
		}
		return MarshalManagedToNative(xsqlda, xsqlvar);
	}

	public static IntPtr MarshalManagedToNative(XSQLDA xsqlda, XSQLVAR[] xsqlvar)
	{
		IntPtr ptr = Marshal.AllocHGlobal(ComputeLength(xsqlda.sqln));
		Marshal.StructureToPtr((object)xsqlda, ptr, fDeleteOld: true);
		for (int i = 0; i < xsqlvar.Length; i++)
		{
			int offset = ComputeLength(i);
			Marshal.StructureToPtr((object)xsqlvar[i], GetIntPtr(ptr, offset), fDeleteOld: true);
		}
		return ptr;
	}

	public static Descriptor MarshalNativeToManaged(Charset charset, IntPtr pNativeData)
	{
		return MarshalNativeToManaged(charset, pNativeData, fetching: false);
	}

	public static Descriptor MarshalNativeToManaged(Charset charset, IntPtr pNativeData, bool fetching)
	{
		XSQLDA xsqlda = Marshal2.PtrToStructure<XSQLDA>(pNativeData);
		Descriptor descriptor = new Descriptor(xsqlda.sqln)
		{
			ActualCount = xsqlda.sqld
		};
		XSQLVAR xsqlvar = new XSQLVAR();
		for (int i = 0; i < xsqlda.sqln; i++)
		{
			MarshalXSQLVARNativeToManaged(GetIntPtr(pNativeData, ComputeLength(i)), xsqlvar);
			descriptor[i].DataType = xsqlvar.sqltype;
			descriptor[i].NumericScale = xsqlvar.sqlscale;
			descriptor[i].SubType = xsqlvar.sqlsubtype;
			descriptor[i].Length = xsqlvar.sqllen;
			descriptor[i].NullFlag = (short)((!(xsqlvar.sqlind == IntPtr.Zero)) ? Marshal.ReadInt16(xsqlvar.sqlind) : 0);
			if (fetching && descriptor[i].NullFlag != -1)
			{
				descriptor[i].SetValue(GetBytes(xsqlvar));
			}
			descriptor[i].Name = GetString(charset, xsqlvar.sqlname, xsqlvar.sqlname_length);
			descriptor[i].Relation = GetString(charset, xsqlvar.relname, xsqlvar.relname_length);
			descriptor[i].Owner = GetString(charset, xsqlvar.ownername, xsqlvar.ownername_length);
			descriptor[i].Alias = GetString(charset, xsqlvar.aliasname, xsqlvar.aliasname_length);
		}
		return descriptor;
	}

	private unsafe static void MarshalXSQLVARNativeToManaged(IntPtr ptr, XSQLVAR xsqlvar, bool onlyPointers = false)
	{
		using BinaryReader reader = new BinaryReader(new UnmanagedMemoryStream((byte*)ptr.ToPointer(), sizeofXSQLVAR));
		if (!onlyPointers)
		{
			xsqlvar.sqltype = reader.ReadInt16();
		}
		else
		{
			reader.BaseStream.Position += 2L;
		}
		if (!onlyPointers)
		{
			xsqlvar.sqlscale = reader.ReadInt16();
		}
		else
		{
			reader.BaseStream.Position += 2L;
		}
		if (!onlyPointers)
		{
			xsqlvar.sqlsubtype = reader.ReadInt16();
		}
		else
		{
			reader.BaseStream.Position += 2L;
		}
		if (!onlyPointers)
		{
			xsqlvar.sqllen = reader.ReadInt16();
		}
		else
		{
			reader.BaseStream.Position += 2L;
		}
		xsqlvar.sqldata = reader.ReadIntPtr();
		xsqlvar.sqlind = reader.ReadIntPtr();
		if (!onlyPointers)
		{
			xsqlvar.sqlname_length = reader.ReadInt16();
		}
		else
		{
			reader.BaseStream.Position += 2L;
		}
		if (!onlyPointers)
		{
			xsqlvar.sqlname = reader.ReadBytes(32);
		}
		else
		{
			reader.BaseStream.Position += 32L;
		}
		if (!onlyPointers)
		{
			xsqlvar.relname_length = reader.ReadInt16();
		}
		else
		{
			reader.BaseStream.Position += 2L;
		}
		if (!onlyPointers)
		{
			xsqlvar.relname = reader.ReadBytes(32);
		}
		else
		{
			reader.BaseStream.Position += 32L;
		}
		if (!onlyPointers)
		{
			xsqlvar.ownername_length = reader.ReadInt16();
		}
		else
		{
			reader.BaseStream.Position += 2L;
		}
		if (!onlyPointers)
		{
			xsqlvar.ownername = reader.ReadBytes(32);
		}
		else
		{
			reader.BaseStream.Position += 32L;
		}
		if (!onlyPointers)
		{
			xsqlvar.aliasname_length = reader.ReadInt16();
		}
		else
		{
			reader.BaseStream.Position += 2L;
		}
		if (!onlyPointers)
		{
			xsqlvar.aliasname = reader.ReadBytes(32);
		}
		else
		{
			reader.BaseStream.Position += 32L;
		}
	}

	private static IntPtr GetIntPtr(IntPtr ptr, int offset)
	{
		return new IntPtr(ptr.ToInt64() + offset);
	}

	private static int ComputeLength(int n)
	{
		int length = sizeofXSQLDA + n * sizeofXSQLVAR;
		if (IntPtr.Size == 8)
		{
			length += 4;
		}
		return length;
	}

	private static byte[] GetBytes(XSQLVAR xsqlvar)
	{
		if (xsqlvar.sqllen == 0 || xsqlvar.sqldata == IntPtr.Zero)
		{
			return null;
		}
		int type = xsqlvar.sqltype & -2;
		switch (type)
		{
		case 448:
		{
			byte[] buffer2 = new byte[Marshal.ReadInt16(xsqlvar.sqldata)];
			Marshal.Copy(GetIntPtr(xsqlvar.sqldata, 2), buffer2, 0, buffer2.Length);
			return buffer2;
		}
		case 452:
		case 480:
		case 482:
		case 496:
		case 500:
		case 510:
		case 520:
		case 530:
		case 540:
		case 550:
		case 560:
		case 570:
		case 580:
		case 32764:
		{
			byte[] buffer = new byte[xsqlvar.sqllen];
			Marshal.Copy(xsqlvar.sqldata, buffer, 0, buffer.Length);
			return buffer;
		}
		default:
			throw TypeHelper.InvalidDataType(type);
		}
	}

	private static byte[] GetStringBuffer(Charset charset, string value)
	{
		byte[] buffer = new byte[32];
		charset.GetBytes(value, 0, value.Length, buffer, 0);
		return buffer;
	}

	private static string GetString(Charset charset, byte[] buffer)
	{
		return charset.GetString(buffer).TrimEnd('\0', ' ');
	}

	private static string GetString(Charset charset, byte[] buffer, short bufferLength)
	{
		return charset.GetString(buffer, 0, bufferLength);
	}
}
