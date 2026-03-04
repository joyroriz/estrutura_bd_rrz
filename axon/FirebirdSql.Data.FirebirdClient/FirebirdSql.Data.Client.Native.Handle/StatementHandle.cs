using System;
using FirebirdSql.Data.Common;

namespace FirebirdSql.Data.Client.Native.Handle;

public class StatementHandle : FirebirdHandle
{
	protected override bool ReleaseHandle()
	{
		if (base.IsClosed)
		{
			return true;
		}
		IntPtr[] statusVector = new IntPtr[20];
		StatementHandle @ref = this;
		base.FbClient.isc_dsql_free_statement(statusVector, ref @ref, 2);
		handle = @ref.handle;
		return FesConnection.ParseStatusVector(statusVector, Charset.DefaultCharset)?.IsWarning ?? true;
	}
}
