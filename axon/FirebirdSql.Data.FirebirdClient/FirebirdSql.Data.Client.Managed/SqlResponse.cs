namespace FirebirdSql.Data.Client.Managed;

internal class SqlResponse : IResponse
{
	public int Count { get; }

	public SqlResponse(int count)
	{
		Count = count;
	}
}
