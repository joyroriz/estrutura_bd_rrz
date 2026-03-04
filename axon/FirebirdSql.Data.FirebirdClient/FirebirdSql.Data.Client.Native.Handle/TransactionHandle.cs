using System;
using FirebirdSql.Data.Common;

namespace FirebirdSql.Data.Client.Native.Handle;

public class TransactionHandle : FirebirdHandle
{
	protected override bool ReleaseHandle()
	{
		if (base.IsClosed)
		{
			return true;
		}
		IntPtr[] statusVector = new IntPtr[20];
		TransactionHandle @ref = this;
		base.FbClient.isc_rollback_transaction(statusVector, ref @ref);
		handle = @ref.handle;
		return FesConnection.ParseStatusVector(statusVector, Charset.DefaultCharset)?.IsWarning ?? true;
	}
}
