using System.Data;
using System.Data.Common;

namespace FirebirdSql.Data.FirebirdClient;

public sealed class FbRowUpdatedEventArgs : RowUpdatedEventArgs
{
	public new FbCommand Command => (FbCommand)base.Command;

	public FbRowUpdatedEventArgs(DataRow row, IDbCommand command, StatementType statementType, DataTableMapping tableMapping)
		: base(row, command, statementType, tableMapping)
	{
	}
}
