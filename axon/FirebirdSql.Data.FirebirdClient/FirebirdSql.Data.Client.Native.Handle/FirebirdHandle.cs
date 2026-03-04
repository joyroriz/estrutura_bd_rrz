using System;
using System.Runtime.InteropServices;

namespace FirebirdSql.Data.Client.Native.Handle;

public abstract class FirebirdHandle : SafeHandle, IFirebirdHandle
{
	private IFbClient _fbClient;

	public IFbClient FbClient => _fbClient;

	public override bool IsInvalid => handle == IntPtr.Zero;

	protected FirebirdHandle()
		: base(IntPtr.Zero, ownsHandle: true)
	{
	}

	public void SetClient(IFbClient fbClient)
	{
		_fbClient = fbClient;
	}
}
