using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace FirebirdSql.Data.FirebirdClient;

internal sealed class FbConnectionString
{
	internal const string DefaultValueDataSource = "";

	internal const int DefaultValuePortNumber = 3050;

	internal const string DefaultValueUserId = "";

	internal const string DefaultValuePassword = "";

	internal const string DefaultValueRoleName = "";

	internal const string DefaultValueCatalog = "";

	internal const string DefaultValueCharacterSet = "NONE";

	internal const int DefaultValueDialect = 3;

	internal const int DefaultValuePacketSize = 8192;

	internal const bool DefaultValuePooling = true;

	internal const int DefaultValueConnectionLifetime = 0;

	internal const int DefaultValueMinPoolSize = 0;

	internal const int DefaultValueMaxPoolSize = 100;

	internal const int DefaultValueConnectionTimeout = 15;

	internal const int DefaultValueFetchSize = 200;

	internal const FbServerType DefaultValueServerType = FbServerType.Default;

	internal const IsolationLevel DefaultValueIsolationLevel = IsolationLevel.ReadCommitted;

	internal const bool DefaultValueRecordsAffected = true;

	internal const bool DefaultValueEnlist = false;

	internal const string DefaultValueClientLibrary = "fbembed";

	internal const int DefaultValueDbCachePages = 0;

	internal const bool DefaultValueNoDbTriggers = false;

	internal const bool DefaultValueNoGarbageCollect = false;

	internal const bool DefaultValueCompression = false;

	internal const string DefaultKeyUserId = "user id";

	internal const string DefaultKeyPortNumber = "port number";

	internal const string DefaultKeyDataSource = "data source";

	internal const string DefaultKeyPassword = "password";

	internal const string DefaultKeyRoleName = "role name";

	internal const string DefaultKeyCatalog = "initial catalog";

	internal const string DefaultKeyCharacterSet = "character set";

	internal const string DefaultKeyDialect = "dialect";

	internal const string DefaultKeyPacketSize = "packet size";

	internal const string DefaultKeyPooling = "pooling";

	internal const string DefaultKeyConnectionLifetime = "connection lifetime";

	internal const string DefaultKeyMinPoolSize = "min pool size";

	internal const string DefaultKeyMaxPoolSize = "max pool size";

	internal const string DefaultKeyConnectionTimeout = "connection timeout";

	internal const string DefaultKeyFetchSize = "fetch size";

	internal const string DefaultKeyServerType = "server type";

	internal const string DefaultKeyIsolationLevel = "isolation level";

	internal const string DefaultKeyRecordsAffected = "records affected";

	internal const string DefaultKeyEnlist = "enlist";

	internal const string DefaultKeyClientLibrary = "client library";

	internal const string DefaultKeyDbCachePages = "cache pages";

	internal const string DefaultKeyNoDbTriggers = "no db triggers";

	internal const string DefaultKeyNoGarbageCollect = "no garbage collect";

	internal const string DefaultKeyCompression = "compression";

	internal static readonly IDictionary<string, string> Synonyms = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
	{
		{ "data source", "data source" },
		{ "datasource", "data source" },
		{ "server", "data source" },
		{ "host", "data source" },
		{ "port", "port number" },
		{ "port number", "port number" },
		{ "database", "initial catalog" },
		{ "initial catalog", "initial catalog" },
		{ "user id", "user id" },
		{ "userid", "user id" },
		{ "uid", "user id" },
		{ "user", "user id" },
		{ "user name", "user id" },
		{ "username", "user id" },
		{ "password", "password" },
		{ "user password", "password" },
		{ "userpassword", "password" },
		{ "dialect", "dialect" },
		{ "pooling", "pooling" },
		{ "max pool size", "max pool size" },
		{ "maxpoolsize", "max pool size" },
		{ "min pool size", "min pool size" },
		{ "minpoolsize", "min pool size" },
		{ "character set", "character set" },
		{ "charset", "character set" },
		{ "connection lifetime", "connection lifetime" },
		{ "connectionlifetime", "connection lifetime" },
		{ "timeout", "connection timeout" },
		{ "connection timeout", "connection timeout" },
		{ "connectiontimeout", "connection timeout" },
		{ "packet size", "packet size" },
		{ "packetsize", "packet size" },
		{ "role", "role name" },
		{ "role name", "role name" },
		{ "fetch size", "fetch size" },
		{ "fetchsize", "fetch size" },
		{ "server type", "server type" },
		{ "servertype", "server type" },
		{ "isolation level", "isolation level" },
		{ "isolationlevel", "isolation level" },
		{ "records affected", "records affected" },
		{ "enlist", "enlist" },
		{ "clientlibrary", "client library" },
		{ "client library", "client library" },
		{ "cache pages", "cache pages" },
		{ "cachepages", "cache pages" },
		{ "pagebuffers", "cache pages" },
		{ "page buffers", "cache pages" },
		{ "no db triggers", "no db triggers" },
		{ "nodbtriggers", "no db triggers" },
		{ "no dbtriggers", "no db triggers" },
		{ "no database triggers", "no db triggers" },
		{ "nodatabasetriggers", "no db triggers" },
		{ "no garbage collect", "no garbage collect" },
		{ "nogarbagecollect", "no garbage collect" },
		{ "compression", "compression" },
		{ "wire compression", "compression" }
	};

	internal static readonly IDictionary<string, object> DefaultValues = new Dictionary<string, object>(StringComparer.Ordinal)
	{
		{ "data source", "" },
		{ "port number", 3050 },
		{ "user id", "" },
		{ "password", "" },
		{ "role name", "" },
		{ "initial catalog", "" },
		{ "character set", "NONE" },
		{ "dialect", 3 },
		{ "packet size", 8192 },
		{ "pooling", true },
		{ "connection lifetime", 0 },
		{ "min pool size", 0 },
		{ "max pool size", 100 },
		{ "connection timeout", 15 },
		{ "fetch size", 200 },
		{
			"server type",
			FbServerType.Default
		},
		{
			"isolation level",
			IsolationLevel.ReadCommitted
		},
		{ "records affected", true },
		{ "enlist", false },
		{ "client library", "fbembed" },
		{ "cache pages", 0 },
		{ "no db triggers", false },
		{ "no garbage collect", false },
		{ "compression", false }
	};

	private Dictionary<string, object> _options;

	private bool _isServiceConnectionString;

	public string UserID => GetString("user id");

	public string Password => GetString("password");

	public string DataSource => GetString("data source");

	public int Port => GetInt32("port number");

	public string Database => ExpandDataDirectory(GetString("initial catalog"));

	public short PacketSize => GetInt16("packet size");

	public string Role => GetString("role name");

	public byte Dialect => GetByte("dialect");

	public string Charset => GetString("character set");

	public int ConnectionTimeout => GetInt32("connection timeout");

	public bool Pooling => GetBoolean("pooling");

	public long ConnectionLifeTime => GetInt64("connection lifetime");

	public int MinPoolSize => GetInt32("min pool size");

	public int MaxPoolSize => GetInt32("max pool size");

	public int FetchSize => GetInt32("fetch size");

	public FbServerType ServerType => (FbServerType)GetInt32("server type");

	public IsolationLevel IsolationLevel => GetIsolationLevel("isolation level");

	public bool ReturnRecordsAffected => GetBoolean("records affected");

	public bool Enlist => GetBoolean("enlist");

	public string ClientLibrary => GetString("client library");

	public int DbCachePages => GetInt32("cache pages");

	public bool NoDatabaseTriggers => GetBoolean("no db triggers");

	public bool NoGarbageCollect => GetBoolean("no garbage collect");

	public bool Compression => GetBoolean("compression");

	internal string NormalizedConnectionString => string.Join(";", from key in _options.Keys.OrderBy((string x) => x, StringComparer.Ordinal)
		select $"{key}={WrapValueIfNeeded(_options[key].ToString())}");

	public FbConnectionString()
	{
		SetDefaultOptions();
	}

	public FbConnectionString(string connectionString)
	{
		Load(connectionString);
	}

	internal FbConnectionString(bool isServiceConnectionString)
	{
		_isServiceConnectionString = isServiceConnectionString;
		SetDefaultOptions();
	}

	public void Load(string connectionString)
	{
		SetDefaultOptions();
		if (connectionString == null || connectionString.Length <= 0)
		{
			return;
		}
		foreach (Match keyPair in Regex.Matches(connectionString, "(([\\w\\s\\d]*)\\s*?=\\s*?\"([^\"]*)\"|([\\w\\s\\d]*)\\s*?=\\s*?'([^']*)'|([\\w\\s\\d]*)\\s*?=\\s*?([^\"';][^;]*))"))
		{
			if (keyPair.Groups.Count != 8)
			{
				continue;
			}
			string[] values = new string[2]
			{
				(keyPair.Groups[2].Success ? keyPair.Groups[2].Value : (keyPair.Groups[4].Success ? keyPair.Groups[4].Value : (keyPair.Groups[6].Success ? keyPair.Groups[6].Value : string.Empty))).Trim().ToLowerInvariant(),
				(keyPair.Groups[3].Success ? keyPair.Groups[3].Value : (keyPair.Groups[5].Success ? keyPair.Groups[5].Value : (keyPair.Groups[7].Success ? keyPair.Groups[7].Value : string.Empty))).Trim()
			};
			if (values.Length != 2 || string.IsNullOrEmpty(values[0]) || string.IsNullOrEmpty(values[1]) || !Synonyms.TryGetValue(values[0], out var key))
			{
				continue;
			}
			if (key == "server type")
			{
				FbServerType serverType = FbServerType.Default;
				try
				{
					serverType = (FbServerType)Enum.Parse(typeof(FbServerType), values[1], ignoreCase: true);
				}
				catch
				{
					throw new NotSupportedException("Not supported 'server type'.");
				}
				_options[key] = serverType;
			}
			else
			{
				_options[key] = values[1];
			}
		}
		if (Database != null && Database.Length > 0)
		{
			ParseConnectionInfo(Database);
		}
	}

	public void Validate()
	{
		if ((string.IsNullOrEmpty(Database) && !_isServiceConnectionString) || (string.IsNullOrEmpty(DataSource) && ServerType != FbServerType.Embedded) || string.IsNullOrEmpty(Charset) || Port == 0 || !Enum.IsDefined(typeof(FbServerType), ServerType) || MinPoolSize > MaxPoolSize)
		{
			throw new ArgumentException("An invalid connection string argument has been supplied or a required connection string argument has not been supplied.");
		}
		if (Dialect < 1 || Dialect > 3)
		{
			throw new ArgumentException("Incorrect database dialect it should be 1, 2, or 3.");
		}
		if (PacketSize < 512 || PacketSize > short.MaxValue)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, "'Packet Size' value of {0} is not valid.{1}The value should be an integer >= 512 and <= 32767.", new object[2]
			{
				PacketSize,
				Environment.NewLine
			}));
		}
		if (DbCachePages < 0)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, "'Cache Pages' value of {0} is not valid.{1}The value should be an integer >= 0.", new object[2]
			{
				DbCachePages,
				Environment.NewLine
			}));
		}
		if (Pooling && NoDatabaseTriggers)
		{
			throw new ArgumentException("Cannot use Pooling and NoDBTriggers together.");
		}
		CheckIsolationLevel();
	}

	private void SetDefaultOptions()
	{
		_options = new Dictionary<string, object>(DefaultValues);
	}

	private void ParseConnectionInfo(string connectInfo)
	{
		string database = null;
		string dataSource = null;
		int portNumber = -1;
		connectInfo = connectInfo.Trim();
		char hostSepChar;
		char portSepChar;
		if (connectInfo.StartsWith("//"))
		{
			connectInfo = connectInfo.Substring(2);
			hostSepChar = '/';
			portSepChar = ':';
		}
		else
		{
			hostSepChar = ':';
			portSepChar = '/';
		}
		int sep = connectInfo.IndexOf(hostSepChar);
		if (sep == 0 || sep == connectInfo.Length - 1)
		{
			throw new ArgumentException("An invalid connection string argument has been supplied or a required connection string argument has not been supplied.");
		}
		if (sep > 0)
		{
			dataSource = connectInfo.Substring(0, sep);
			database = connectInfo.Substring(sep + 1);
			int portSep = dataSource.IndexOf(portSepChar);
			if (portSep == 0 || portSep == dataSource.Length - 1)
			{
				throw new ArgumentException("An invalid connection string argument has been supplied or a required connection string argument has not been supplied.");
			}
			if (portSep > 0)
			{
				portNumber = int.Parse(dataSource.Substring(portSep + 1), CultureInfo.InvariantCulture);
				dataSource = dataSource.Substring(0, portSep);
			}
			else if (portSep < 0 && dataSource.Length == 1)
			{
				dataSource = ((!string.IsNullOrEmpty(DataSource)) ? null : "localhost");
				database = connectInfo;
			}
		}
		else if (sep == -1)
		{
			database = connectInfo;
		}
		_options["initial catalog"] = database;
		if (dataSource != null)
		{
			_options["data source"] = dataSource;
		}
		if (portNumber != -1)
		{
			_options["port number"] = portNumber;
		}
	}

	private string ExpandDataDirectory(string s)
	{
		if (s == null)
		{
			return s;
		}
		string dataDirectoryLocation = ((string)AppDomain.CurrentDomain.GetData("DataDirectory")) ?? string.Empty;
		string pattern = string.Format("{0}{1}?", Regex.Escape("|DataDirectory|"), Regex.Escape(Path.DirectorySeparatorChar.ToString()));
		return Regex.Replace(s, pattern, dataDirectoryLocation + Path.DirectorySeparatorChar, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
	}

	private string GetString(string key)
	{
		if (!_options.TryGetValue(key, out var value))
		{
			return null;
		}
		return (string)value;
	}

	private bool GetBoolean(string key)
	{
		if (!_options.TryGetValue(key, out var value))
		{
			return false;
		}
		return bool.Parse(value.ToString());
	}

	private byte GetByte(string key)
	{
		if (!_options.TryGetValue(key, out var value))
		{
			return 0;
		}
		return Convert.ToByte(value, CultureInfo.CurrentCulture);
	}

	private short GetInt16(string key)
	{
		if (!_options.TryGetValue(key, out var value))
		{
			return 0;
		}
		return Convert.ToInt16(value, CultureInfo.InvariantCulture);
	}

	private int GetInt32(string key)
	{
		if (!_options.TryGetValue(key, out var value))
		{
			return 0;
		}
		return Convert.ToInt32(value, CultureInfo.InvariantCulture);
	}

	private long GetInt64(string key)
	{
		if (!_options.TryGetValue(key, out var value))
		{
			return 0L;
		}
		return Convert.ToInt64(value, CultureInfo.InvariantCulture);
	}

	private IsolationLevel GetIsolationLevel(string key)
	{
		if (_options.TryGetValue(key, out var value))
		{
			switch (value.ToString().ToLowerInvariant())
			{
			case "readcommitted":
				return IsolationLevel.ReadCommitted;
			case "readuncommitted":
				return IsolationLevel.ReadUncommitted;
			case "repeatableread":
				return IsolationLevel.RepeatableRead;
			case "serializable":
				return IsolationLevel.Serializable;
			case "chaos":
				return IsolationLevel.Chaos;
			case "snapshot":
				return IsolationLevel.Snapshot;
			case "unspecified":
				return IsolationLevel.Unspecified;
			}
		}
		return IsolationLevel.ReadCommitted;
	}

	private void CheckIsolationLevel()
	{
		switch (_options["isolation level"].ToString().ToLowerInvariant())
		{
		case "readcommitted":
			return;
		case "readuncommitted":
			return;
		case "repeatableread":
			return;
		case "serializable":
			return;
		case "chaos":
			return;
		case "unspecified":
			return;
		case "snapshot":
			return;
		}
		throw new ArgumentException("Specified Isolation Level is not valid.");
	}

	private string WrapValueIfNeeded(string value)
	{
		if (value != null && value.Contains(";"))
		{
			return "'" + value + "'";
		}
		return value;
	}
}
