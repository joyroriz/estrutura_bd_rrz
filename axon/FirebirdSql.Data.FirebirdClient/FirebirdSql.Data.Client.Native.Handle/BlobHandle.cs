using System;
using FirebirdSql.Data.Common;

namespace FirebirdSql.Data.Client.Native.Handle;

public class BlobHandle : FirebirdHandle
{
	protected override bool ReleaseHandle()
	{
		if (base.IsClosed)
		{
			return true;
		}
		IntPtr[] statusVector = new IntPtr[20];
		BlobHandle @ref = this;
		base.FbClient.isc_close_blob(statusVector, ref @ref);
		handle = @ref.handle;
		return FesConnection.ParseStatusVector(statusVector, Charset.DefaultCharset)?.IsWarning ?? true;
	}
}
