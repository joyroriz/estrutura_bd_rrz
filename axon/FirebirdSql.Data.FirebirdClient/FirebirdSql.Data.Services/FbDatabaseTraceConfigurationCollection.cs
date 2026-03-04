using System;
using System.Collections.Generic;
using System.Linq;

namespace FirebirdSql.Data.Services;

public class FbDatabaseTraceConfigurationCollection : List<FbDatabaseTraceConfiguration>
{
	public override string ToString()
	{
		return string.Join(Environment.NewLine, this.Select((FbDatabaseTraceConfiguration x) => x.ToString()));
	}
}
