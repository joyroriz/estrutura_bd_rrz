using System;
using System.Data.Common;

namespace FirebirdSql.Data.FirebirdClient;

public class FirebirdClientFactory : DbProviderFactory, IServiceProvider
{
	public static readonly FirebirdClientFactory Instance = new FirebirdClientFactory();

	public override bool CanCreateDataSourceEnumerator => false;

	private FirebirdClientFactory()
	{
	}

	public override DbCommand CreateCommand()
	{
		return new FbCommand();
	}

	public override DbCommandBuilder CreateCommandBuilder()
	{
		return new FbCommandBuilder();
	}

	public override DbConnection CreateConnection()
	{
		return new FbConnection();
	}

	public override DbConnectionStringBuilder CreateConnectionStringBuilder()
	{
		return new FbConnectionStringBuilder();
	}

	public override DbDataAdapter CreateDataAdapter()
	{
		return new FbDataAdapter();
	}

	public override DbParameter CreateParameter()
	{
		return new FbParameter();
	}

	object IServiceProvider.GetService(Type serviceType)
	{
		if (serviceType == typeof(DbProviderServices))
		{
			return FbProviderServices.Instance;
		}
		return null;
	}
}
