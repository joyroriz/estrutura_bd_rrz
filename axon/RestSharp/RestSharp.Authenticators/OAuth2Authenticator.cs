namespace RestSharp.Authenticators;

/// <summary>
/// Base class for OAuth 2 Authenticators.
/// </summary>
/// <remarks>
/// Since there are many ways to authenticate in OAuth2,
/// this is used as a base class to differentiate between 
/// other authenticators.
///
/// Any other OAuth2 authenticators must derive from this
/// abstract class.
/// </remarks>
public abstract class OAuth2Authenticator : IAuthenticator
{
	/// <summary>
	/// Access token to be used when authenticating.
	/// </summary>
	private readonly string accessToken;

	/// <summary>
	/// Gets the access token.
	/// </summary>
	public string AccessToken => accessToken;

	/// <summary>
	/// Initializes a new instance of the <see cref="T:RestSharp.Authenticators.OAuth2Authenticator" /> class.
	/// </summary>
	/// <param name="accessToken">
	/// The access token.
	/// </param>
	protected OAuth2Authenticator(string accessToken)
	{
		this.accessToken = accessToken;
	}

	public abstract void Authenticate(IRestClient client, IRestRequest request);
}
