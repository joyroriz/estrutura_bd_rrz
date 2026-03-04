using System;
using System.Linq;

namespace RestSharp.Authenticators;

/// <summary>
/// JSON WEB TOKEN (JWT) Authenticator class. 
/// <remarks>https://tools.ietf.org/html/draft-ietf-oauth-json-web-token</remarks>
/// </summary>
public class JwtAuthenticator : IAuthenticator
{
	private readonly string authHeader;

	public JwtAuthenticator(string accessToken)
	{
		if (accessToken == null)
		{
			throw new ArgumentNullException("accessToken");
		}
		authHeader = $"Bearer {accessToken}";
	}

	public void Authenticate(IRestClient client, IRestRequest request)
	{
		if (!request.Parameters.Any((Parameter p) => p.Type.Equals(ParameterType.HttpHeader) && p.Name.Equals("Authorization", StringComparison.OrdinalIgnoreCase)))
		{
			request.AddParameter("Authorization", authHeader, ParameterType.HttpHeader);
		}
	}
}
