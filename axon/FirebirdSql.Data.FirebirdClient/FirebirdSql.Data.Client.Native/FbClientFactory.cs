using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.InteropServices;
using FirebirdSql.Data.Client.Native.Handle;

namespace FirebirdSql.Data.Client.Native;

internal static class FbClientFactory
{
	private static readonly string DefaultDllName;

	private static ConcurrentDictionary<string, IFbClient> cache;

	private static HashSet<Type> injectionTypes;

	static FbClientFactory()
	{
		DefaultDllName = "fbembed";
		cache = new ConcurrentDictionary<string, IFbClient>();
		injectionTypes = new HashSet<Type>(from x in typeof(FbClientFactory).Assembly.GetTypes()
			where !x.IsAbstract && !x.IsInterface
			where typeof(IFirebirdHandle).IsAssignableFrom(x)
			select x.MakeByRefType());
	}

	public static IFbClient GetFbClient(string dllName)
	{
		if (string.IsNullOrEmpty(dllName))
		{
			dllName = DefaultDllName;
		}
		return cache.GetOrAdd(dllName, GenerateFbClient);
	}

	private static IFbClient GenerateFbClient(string dllName)
	{
		TypeBuilder tb = CreateTypeBuilder(dllName);
		tb.AddInterfaceImplementation(typeof(IFbClient));
		MethodInfo[] methods = typeof(IFbClient).GetMethods();
		foreach (MethodInfo mi in methods)
		{
			GenerateMethod(tb, mi, dllName);
		}
		return CreateInstance(tb);
	}

	private static void GenerateMethod(TypeBuilder tb, MethodInfo mi, string dllName)
	{
		List<ParameterInfo> pis = new List<ParameterInfo>(mi.GetParameters());
		Type[] ptypes = new Type[pis.Count];
		ParameterAttributes[] attrs = new ParameterAttributes[pis.Count];
		for (int l = 0; l < pis.Count; l++)
		{
			ptypes[l] = pis[l].ParameterType;
			attrs[l] = pis[l].Attributes;
		}
		MethodBuilder smb = tb.DefineMethod(mi.Name, MethodAttributes.Private | MethodAttributes.Static | MethodAttributes.HideBySig, mi.ReturnType, ptypes);
		CustomAttributeBuilder cab = new CustomAttributeBuilder(typeof(DllImportAttribute).GetConstructor(new Type[1] { typeof(string) }), new object[1] { dllName });
		smb.SetCustomAttribute(cab);
		for (int k = 0; k < attrs.Length; k++)
		{
			smb.DefineParameter(k + 1, attrs[k], pis[k].Name);
		}
		MethodBuilder mb = tb.DefineMethod("IFbClient." + mi.Name, MethodAttributes.Private | MethodAttributes.Final | MethodAttributes.Virtual | MethodAttributes.HideBySig | MethodAttributes.VtableLayoutMask, mi.ReturnType, ptypes);
		for (int j = 0; j < attrs.Length; j++)
		{
			mb.DefineParameter(j + 1, attrs[j], pis[j].Name);
		}
		ILGenerator il = mb.GetILGenerator();
		for (int i = 1; i <= pis.Count; i++)
		{
			EmitLdarg(il, i);
		}
		il.EmitCall(OpCodes.Call, smb, null);
		EmitClientInjectionToFirebirdHandleOjects(mi.ReturnType, pis, il);
		il.Emit(OpCodes.Ret);
		tb.DefineMethodOverride(mb, mi);
	}

	private static void EmitClientInjectionToFirebirdHandleOjects(Type returnType, List<ParameterInfo> pis, ILGenerator il)
	{
		if (!pis.Select((ParameterInfo x) => x.ParameterType).Intersect(injectionTypes).Any())
		{
			return;
		}
		il.DeclareLocal(returnType);
		il.Emit(OpCodes.Stloc_0);
		for (int i = 0; i < pis.Count; i++)
		{
			if (injectionTypes.Contains(pis[i].ParameterType))
			{
				EmitLdarg(il, i + 1);
				il.Emit(OpCodes.Ldind_Ref);
				il.Emit(OpCodes.Ldarg_0);
				il.Emit(OpCodes.Callvirt, typeof(IFirebirdHandle).GetMethod("SetClient"));
				il.Emit(OpCodes.Nop);
			}
		}
		il.Emit(OpCodes.Ldloc_0);
	}

	private static void EmitLdarg(ILGenerator il, int i)
	{
		switch (i)
		{
		case 1:
			il.Emit(OpCodes.Ldarg_1);
			break;
		case 2:
			il.Emit(OpCodes.Ldarg_2);
			break;
		case 3:
			il.Emit(OpCodes.Ldarg_3);
			break;
		default:
			il.Emit(OpCodes.Ldarg_S, (short)i);
			break;
		}
	}

	private static IFbClient CreateInstance(TypeBuilder tb)
	{
		return (IFbClient)Activator.CreateInstance(tb.CreateType());
	}

	private static TypeBuilder CreateTypeBuilder(string baseName)
	{
		baseName = SanitizeBaseName(baseName);
		AssemblyName assemblyName = new AssemblyName();
		assemblyName.Name = baseName + "_Assembly";
		return AppDomain.CurrentDomain.DefineDynamicAssembly(assemblyName, AssemblyBuilderAccess.RunAndSave).DefineDynamicModule(baseName + "_Module", baseName + ".dll").DefineType(baseName + "_Class", TypeAttributes.NotPublic);
	}

	private static string SanitizeBaseName(string baseName)
	{
		return "FB_" + Math.Abs(baseName.GetHashCode());
	}
}
