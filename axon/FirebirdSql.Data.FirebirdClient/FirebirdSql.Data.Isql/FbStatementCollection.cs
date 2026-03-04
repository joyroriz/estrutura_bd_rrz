using System;
using System.Collections.Generic;

namespace FirebirdSql.Data.Isql;

[Serializable]
public class FbStatementCollection : List<FbStatement>
{
	internal FbStatementCollection()
	{
	}
}
