using System.Data;
using System.Data.Common;

namespace FirebirdSql.Data.FirebirdClient;

public sealed class FbRowUpdatingEventArgs : RowUpdatingEventArgs
{
	public new FbCommand Command
	{
		get
		{
			return (FbCommand)base.Command;
		}
		set
		{
			base.Command = value;
		}
	}

	public FbRowUpdatingEventArgs(DataRow row, IDbCommand command, StatementType statementType, DataTableMapping tableMapping)
		: base(row, command, statementType, tableMapping)
	{
	}
}
