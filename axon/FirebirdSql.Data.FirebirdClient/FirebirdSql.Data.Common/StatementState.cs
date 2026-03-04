using System;

namespace FirebirdSql.Data.Common;

[Serializable]
internal enum StatementState
{
	Deallocated,
	Allocated,
	Prepared,
	Executed,
	Closed,
	Error
}
