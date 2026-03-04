namespace RestSharp.Authenticators;

public class SimpleAuthenticator : IAuthenticator
{
	private readonly string usernameKey;

	private readonly string username;

	private readonly string passwordKey;

	private readonly string password;

	public SimpleAuthenticator(string usernameKey, string username, string passwordKey, string password)
	{
		this.usernameKey = usernameKey;
		this.username = username;
		this.passwordKey = passwordKey;
		this.password = password;
	}

	public void Authenticate(IRestClient client, IRestRequest request)
	{
		request.AddParameter(usernameKey, username);
		request.AddParameter(passwordKey, password);
	}
}
