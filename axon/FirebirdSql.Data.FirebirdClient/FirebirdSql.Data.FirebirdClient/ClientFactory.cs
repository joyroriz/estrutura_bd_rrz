using System;
using FirebirdSql.Data.Client.Managed;
using FirebirdSql.Data.Client.Managed.Version10;
using FirebirdSql.Data.Client.Managed.Version11;
using FirebirdSql.Data.Client.Managed.Version12;
using FirebirdSql.Data.Client.Managed.Version13;
using FirebirdSql.Data.Client.Native;
using FirebirdSql.Data.Common;

namespace FirebirdSql.Data.FirebirdClient;

internal static class ClientFactory
{
	public static IDatabase CreateDatabase(FbConnectionString options)
	{
		return options.ServerType switch
		{
			FbServerType.Default => CreateManagedDatabase(options), 
			FbServerType.Embedded => new FesDatabase(options.ClientLibrary, Charset.GetCharset(options.Charset)), 
			_ => throw IncorrectServerTypeException(), 
		};
	}

	public static IServiceManager CreateServiceManager(FbConnectionString options)
	{
		return options.ServerType switch
		{
			FbServerType.Default => CreateManagedServiceManager(options), 
			FbServerType.Embedded => new FesServiceManager(options.ClientLibrary, Charset.GetCharset(options.Charset)), 
			_ => throw IncorrectServerTypeException(), 
		};
	}

	private static IDatabase CreateManagedDatabase(FbConnectionString options)
	{
		GdsConnection connection = new GdsConnection(options.UserID, options.Password, options.DataSource, options.Port, options.PacketSize, Charset.GetCharset(options.Charset), options.Compression);
		connection.Connect();
		connection.Identify(options.Database);
		return connection.ProtocolVersion switch
		{
			32781 => new FirebirdSql.Data.Client.Managed.Version13.GdsDatabase(connection), 
			32780 => new FirebirdSql.Data.Client.Managed.Version12.GdsDatabase(connection), 
			32779 => new FirebirdSql.Data.Client.Managed.Version11.GdsDatabase(connection), 
			10 => new FirebirdSql.Data.Client.Managed.Version10.GdsDatabase(connection), 
			_ => throw UnsupportedProtocolException(), 
		};
	}

	private static IServiceManager CreateManagedServiceManager(FbConnectionString options)
	{
		GdsConnection connection = new GdsConnection(options.UserID, options.Password, options.DataSource, options.Port, options.PacketSize, Charset.GetCharset(options.Charset), options.Compression);
		connection.Connect();
		connection.Identify((!string.IsNullOrEmpty(options.Database)) ? options.Database : string.Empty);
		int protocolVersion = connection.ProtocolVersion;
		if (protocolVersion == 10 || (uint)(protocolVersion - 32779) <= 2u)
		{
			return new GdsServiceManager(connection);
		}
		throw UnsupportedProtocolException();
	}

	private static NotSupportedException UnsupportedProtocolException()
	{
		return new NotSupportedException("Protocol not supported.");
	}

	private static Exception IncorrectServerTypeException()
	{
		return new NotSupportedException("Specified server type is not correct.");
	}
}
