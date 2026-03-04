using System.Text;
using FirebirdSql.Data.Client.Managed.Version12;
using FirebirdSql.Data.Common;

namespace FirebirdSql.Data.Client.Managed.Version13;

internal class GdsDatabase : FirebirdSql.Data.Client.Managed.Version12.GdsDatabase
{
	public GdsDatabase(GdsConnection connection)
		: base(connection)
	{
	}

	protected override void SendAttachToBuffer(DatabaseParameterBuffer dpb, string database)
	{
		base.XdrStream.Write(19);
		base.XdrStream.Write(0);
		if (base.AuthData != null)
		{
			dpb.Append(84, base.AuthData);
		}
		dpb.Append(77, 0);
		base.XdrStream.WriteBuffer(Encoding.UTF8.GetBytes(database));
		base.XdrStream.WriteBuffer(dpb.ToArray());
	}

	protected override void SendCreateToBuffer(DatabaseParameterBuffer dpb, string database)
	{
		base.XdrStream.Write(20);
		base.XdrStream.Write(0);
		if (base.AuthData != null)
		{
			dpb.Append(84, base.AuthData);
		}
		dpb.Append(77, 0);
		base.XdrStream.WriteBuffer(Encoding.UTF8.GetBytes(database));
		base.XdrStream.WriteBuffer(dpb.ToArray());
	}

	public override void AttachWithTrustedAuth(DatabaseParameterBuffer dpb, string dataSource, int port, string database)
	{
		Attach(dpb, dataSource, port, database);
	}

	public override StatementBase CreateStatement()
	{
		return new GdsStatement(this);
	}

	public override StatementBase CreateStatement(TransactionBase transaction)
	{
		return new GdsStatement(this, transaction);
	}
}
