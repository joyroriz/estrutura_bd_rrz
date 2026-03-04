using System.Collections.Generic;

namespace FirebirdSql.Data.Services;

public class FbDatabasesInfo
{
	private List<string> _databases;

	public int ConnectionCount { get; internal set; }

	public IList<string> Databases => _databases.AsReadOnly();

	internal FbDatabasesInfo()
	{
		_databases = new List<string>();
	}

	internal void AddDatabase(string database)
	{
		_databases.Add(database);
	}
}
