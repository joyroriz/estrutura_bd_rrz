using System.IO;
using System.Text;
using FirebirdSql.Data.Client.Managed.Version11;
using FirebirdSql.Data.Common;

namespace FirebirdSql.Data.Client.Managed.Version12;

internal class GdsDatabase : FirebirdSql.Data.Client.Managed.Version11.GdsDatabase
{
	public GdsDatabase(GdsConnection connection)
		: base(connection)
	{
	}

	protected override void SendAttachToBuffer(DatabaseParameterBuffer dpb, string database)
	{
		base.XdrStream.Write(19);
		base.XdrStream.Write(0);
		if (!string.IsNullOrEmpty(base.Password))
		{
			dpb.Append(29, base.Password);
		}
		dpb.Append(77, 0);
		base.XdrStream.WriteBuffer(Encoding.UTF8.GetBytes(database));
		base.XdrStream.WriteBuffer(dpb.ToArray());
	}

	protected override void SendCreateToBuffer(DatabaseParameterBuffer dpb, string database)
	{
		base.XdrStream.Write(20);
		base.XdrStream.Write(0);
		if (!string.IsNullOrEmpty(base.Password))
		{
			dpb.Append(29, base.Password);
		}
		dpb.Append(77, 0);
		base.XdrStream.WriteBuffer(Encoding.UTF8.GetBytes(database));
		base.XdrStream.WriteBuffer(dpb.ToArray());
	}

	public override StatementBase CreateStatement()
	{
		return new GdsStatement(this);
	}

	public override StatementBase CreateStatement(TransactionBase transaction)
	{
		return new GdsStatement(this, transaction);
	}

	public override void CancelOperation(int kind)
	{
		try
		{
			SendCancelOperationToBuffer(kind);
			base.XdrStream.Flush();
		}
		catch (IOException ex)
		{
			throw IscException.ForErrorCode(335544721, ex);
		}
	}

	protected void SendCancelOperationToBuffer(int kind)
	{
		base.XdrStream.Write(91);
		base.XdrStream.Write(kind);
	}
}
