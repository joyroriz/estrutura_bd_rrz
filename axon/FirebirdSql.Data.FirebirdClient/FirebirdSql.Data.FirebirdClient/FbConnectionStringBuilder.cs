using System;
using System.ComponentModel;
using System.Data;
using System.Data.Common;

namespace FirebirdSql.Data.FirebirdClient;

public class FbConnectionStringBuilder : DbConnectionStringBuilder
{
	[Category("Security")]
	[DisplayName("User ID")]
	[Description("Indicates the User ID to be used when connecting to the data source.")]
	[DefaultValue("")]
	public string UserID
	{
		get
		{
			return GetString("user id", "");
		}
		set
		{
			SetValue("user id", value);
		}
	}

	[Category("Security")]
	[DisplayName("Password")]
	[Description("Indicates the password to be used when connecting to the data source.")]
	[PasswordPropertyText(true)]
	[DefaultValue("")]
	public string Password
	{
		get
		{
			return GetString("password", "");
		}
		set
		{
			SetValue("password", value);
		}
	}

	[Category("Source")]
	[DisplayName("DataSource")]
	[Description("The name of the Firebird server to which to connect.")]
	[DefaultValue("")]
	public string DataSource
	{
		get
		{
			return GetString("data source", "");
		}
		set
		{
			SetValue("data source", value);
		}
	}

	[Category("Source")]
	[DisplayName("Database")]
	[Description("The name of the actual database or the database to be used when a connection is open. It is normally the path to an .FDB file or an alias.")]
	[DefaultValue("")]
	public string Database
	{
		get
		{
			return GetString("initial catalog", "");
		}
		set
		{
			SetValue("initial catalog", value);
		}
	}

	[Category("Source")]
	[DisplayName("Port")]
	[Description("Port to use for TCP/IP connections")]
	[DefaultValue(3050)]
	public int Port
	{
		get
		{
			return GetInt32("port number", 3050);
		}
		set
		{
			SetValue("port number", value);
		}
	}

	[Category("Advanced")]
	[DisplayName("PacketSize")]
	[Description("The size (in bytes) of network packets. PacketSize may be in the range 512-32767 bytes.")]
	[DefaultValue(8192)]
	public int PacketSize
	{
		get
		{
			return GetInt32("packet size", 8192);
		}
		set
		{
			SetValue("packet size", value);
		}
	}

	[Category("Security")]
	[DisplayName("Role")]
	[Description("The user role.")]
	[DefaultValue("")]
	public string Role
	{
		get
		{
			return GetString("role name", "");
		}
		set
		{
			SetValue("role name", value);
		}
	}

	[Category("Advanced")]
	[DisplayName("Dialect")]
	[Description("The database SQL dialect.")]
	[DefaultValue(3)]
	public int Dialect
	{
		get
		{
			return GetInt32("dialect", 3);
		}
		set
		{
			SetValue("dialect", value);
		}
	}

	[Category("Advanced")]
	[DisplayName("Character Set")]
	[Description("The connection character set encoding.")]
	[DefaultValue("NONE")]
	public string Charset
	{
		get
		{
			return GetString("character set", "NONE");
		}
		set
		{
			SetValue("character set", value);
		}
	}

	[Category("Connection")]
	[DisplayName("Connection Timeout")]
	[Description("The time (in seconds) to wait for a connection to open.")]
	[DefaultValue(15)]
	public int ConnectionTimeout
	{
		get
		{
			return GetInt32("connection timeout", 15);
		}
		set
		{
			SetValue("connection timeout", value);
		}
	}

	[Category("Pooling")]
	[DisplayName("Pooling")]
	[Description("When true the connection is grabbed from a pool or, if necessary, created and added to the appropriate pool.")]
	[DefaultValue(true)]
	public bool Pooling
	{
		get
		{
			return GetBoolean("pooling", defaultValue: true);
		}
		set
		{
			SetValue("pooling", value);
		}
	}

	[Category("Connection")]
	[DisplayName("Connection LifeTime")]
	[Description("When a connection is returned to the pool, its creation time is compared with the current time, and the connection is destroyed if that time span (in seconds) exceeds the value specified by connection lifetime.")]
	[DefaultValue(0)]
	public int ConnectionLifeTime
	{
		get
		{
			return GetInt32("connection lifetime", 0);
		}
		set
		{
			SetValue("connection lifetime", value);
		}
	}

	[Category("Pooling")]
	[DisplayName("MinPoolSize")]
	[Description("The minimun number of connections allowed in the pool.")]
	[DefaultValue(0)]
	public int MinPoolSize
	{
		get
		{
			return GetInt32("min pool size", 0);
		}
		set
		{
			SetValue("min pool size", value);
		}
	}

	[Category("Pooling")]
	[DisplayName("MaxPoolSize")]
	[Description("The maximum number of connections allowed in the pool.")]
	[DefaultValue(100)]
	public int MaxPoolSize
	{
		get
		{
			return GetInt32("max pool size", 100);
		}
		set
		{
			SetValue("max pool size", value);
		}
	}

	[Category("Advanced")]
	[DisplayName("FetchSize")]
	[Description("The maximum number of rows to be fetched in a single call to read into the internal row buffer.")]
	[DefaultValue(200)]
	public int FetchSize
	{
		get
		{
			return GetInt32("fetch size", 200);
		}
		set
		{
			SetValue("fetch size", value);
		}
	}

	[Category("Source")]
	[DisplayName("ServerType")]
	[Description("The type of server used.")]
	[DefaultValue(FbServerType.Default)]
	public FbServerType ServerType
	{
		get
		{
			return GetServerType("server type", FbServerType.Default);
		}
		set
		{
			SetValue("server type", value);
		}
	}

	[Category("Advanced")]
	[DisplayName("IsolationLevel")]
	[Description("The default Isolation Level for implicit transactions.")]
	[DefaultValue(IsolationLevel.ReadCommitted)]
	public IsolationLevel IsolationLevel
	{
		get
		{
			return GetIsolationLevel("isolation level", IsolationLevel.ReadCommitted);
		}
		set
		{
			SetValue("isolation level", value);
		}
	}

	[Category("Advanced")]
	[DisplayName("Records Affected")]
	[Description("Get the number of rows affected by a command when true.")]
	[DefaultValue(true)]
	public bool ReturnRecordsAffected
	{
		get
		{
			return GetBoolean("records affected", defaultValue: true);
		}
		set
		{
			SetValue("records affected", value);
		}
	}

	[Category("Pooling")]
	[DisplayName("Enlist")]
	[Description("If true, enlists the connections in the current transaction.")]
	[DefaultValue(true)]
	public bool Enlist
	{
		get
		{
			return GetBoolean("enlist", defaultValue: false);
		}
		set
		{
			SetValue("enlist", value);
		}
	}

	[Category("Advanced")]
	[DisplayName("Client Library")]
	[Description("Client library for Firebird Embedded Server.")]
	[DefaultValue("fbembed")]
	public string ClientLibrary
	{
		get
		{
			return GetString("client library", "fbembed");
		}
		set
		{
			SetValue("client library", value);
		}
	}

	[Category("Advanced")]
	[DisplayName("DB Cache Pages")]
	[Description("How many cache buffers to use for this session.")]
	[DefaultValue(0)]
	public int DbCachePages
	{
		get
		{
			return GetInt32("cache pages", 0);
		}
		set
		{
			SetValue("cache pages", value);
		}
	}

	[Category("Advanced")]
	[DisplayName("No Triggers")]
	[Description("Disables database triggers for this connection.")]
	[DefaultValue(false)]
	public bool NoDatabaseTriggers
	{
		get
		{
			return GetBoolean("no db triggers", defaultValue: false);
		}
		set
		{
			SetValue("no db triggers", value);
		}
	}

	[Category("Advanced")]
	[DisplayName("No Garbage Collect")]
	[Description("If true, disables sweeping the database upon attachment.")]
	[DefaultValue(false)]
	public bool NoGarbageCollect
	{
		get
		{
			return GetBoolean("no garbage collect", defaultValue: false);
		}
		set
		{
			SetValue("no garbage collect", value);
		}
	}

	[Category("Advanced")]
	[DisplayName("Compression")]
	[Description("Enables or disables wire compression.")]
	[DefaultValue(false)]
	public bool Compression
	{
		get
		{
			return GetBoolean("compression", defaultValue: false);
		}
		set
		{
			SetValue("compression", value);
		}
	}

	public FbConnectionStringBuilder()
	{
	}

	public FbConnectionStringBuilder(string connectionString)
		: this()
	{
		base.ConnectionString = connectionString;
	}

	private int GetInt32(string keyword, int defaultValue)
	{
		if (!TryGetValue(GetKey(keyword), out var value))
		{
			return defaultValue;
		}
		return Convert.ToInt32(value);
	}

	private FbServerType GetServerType(string keyword, FbServerType defaultValue)
	{
		if (!TryGetValue(GetKey(keyword), out var value))
		{
			return defaultValue;
		}
		if (value is FbServerType)
		{
			return (FbServerType)value;
		}
		if (value is string)
		{
			string text = (string)value;
			if (text == "Default")
			{
				return FbServerType.Default;
			}
			if (text == "Embedded")
			{
				return FbServerType.Embedded;
			}
		}
		return (FbServerType)GetInt32(keyword, (int)defaultValue);
	}

	private IsolationLevel GetIsolationLevel(string keyword, IsolationLevel defaultValue)
	{
		if (!TryGetValue(GetKey(keyword), out var _))
		{
			return defaultValue;
		}
		return (IsolationLevel)GetInt32(keyword, (int)defaultValue);
	}

	private string GetString(string keyword, string defaultValue)
	{
		if (!TryGetValue(GetKey(keyword), out var value))
		{
			return defaultValue;
		}
		return Convert.ToString(value);
	}

	private bool GetBoolean(string keyword, bool defaultValue)
	{
		if (!TryGetValue(GetKey(keyword), out var value))
		{
			return defaultValue;
		}
		return Convert.ToBoolean(value);
	}

	private void SetValue<T>(string keyword, T value)
	{
		this[GetKey(keyword)] = value;
	}

	private string GetKey(string keyword)
	{
		string synonymKey = FbConnectionString.Synonyms[keyword];
		foreach (string key in Keys)
		{
			if (FbConnectionString.Synonyms.ContainsKey(key) && FbConnectionString.Synonyms[key] == synonymKey)
			{
				return key;
			}
		}
		return synonymKey;
	}
}
