namespace FirebirdSql.Data.Client.Managed;

internal class FetchResponse : IResponse
{
	public int Status { get; }

	public int Count { get; }

	public FetchResponse(int status, int count)
	{
		Status = status;
		Count = count;
	}
}
