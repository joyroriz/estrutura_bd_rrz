namespace FirebirdSql.Data.Client.Managed.Version11;

internal class AuthResponse : IResponse
{
	public byte[] Data { get; }

	public AuthResponse(byte[] data)
	{
		Data = data;
	}
}
