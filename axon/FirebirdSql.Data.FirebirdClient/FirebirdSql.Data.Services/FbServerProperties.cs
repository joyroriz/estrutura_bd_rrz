using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace FirebirdSql.Data.Services;

public sealed class FbServerProperties : FbService
{
	public FbServerProperties(string connectionString = null)
		: base(connectionString)
	{
	}

	public int GetVersion()
	{
		return GetInt32(54);
	}

	public string GetServerVersion()
	{
		return GetString(55);
	}

	public string GetImplementation()
	{
		return GetString(56);
	}

	public string GetRootDirectory()
	{
		return GetString(59);
	}

	public string GetLockManager()
	{
		return GetString(60);
	}

	public string GetMessageFile()
	{
		return GetString(61);
	}

	public FbDatabasesInfo GetDatabasesInfo()
	{
		return ((FbDatabasesInfo)GetInfo(50).FirstOrDefault()) ?? new FbDatabasesInfo();
	}

	public FbServerConfig GetServerConfig()
	{
		return ((FbServerConfig)GetInfo(53).FirstOrDefault()) ?? new FbServerConfig();
	}

	private string GetString(int item)
	{
		return (string)GetInfo(item).FirstOrDefault();
	}

	private int GetInt32(int item)
	{
		return (int)GetInfo(item).FirstOrDefault();
	}

	private IList<object> GetInfo(int item)
	{
		return GetInfo(new byte[1] { (byte)item });
	}

	private IList<object> GetInfo(byte[] items)
	{
		return Query(items);
	}

	public static Version ParseServerVersion(string version)
	{
		Match i = Regex.Match(version, "\\w{2}-\\w(\\d+\\.\\d+\\.\\d+\\.\\d+)");
		if (!i.Success)
		{
			return null;
		}
		return new Version(i.Groups[1].Value);
	}
}
