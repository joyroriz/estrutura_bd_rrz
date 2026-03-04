using System;
using System.Linq;
using System.Text;

namespace RestSharp.Authenticators;

public class HttpBasicAuthenticator : IAuthenticator
{
	private readonly string authHeader;

	public HttpBasicAuthenticator(string username, string password)
	{
		string arg = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{username}:{password}"));
		authHeader = $"Basic {arg}";
	}

	public void Authenticate(IRestClient client, IRestRequest request)
	{
		if (!request.Parameters.Any((Parameter p) => p.Name.Equals("Authorization", StringComparison.OrdinalIgnoreCase)))
		{
			request.AddParameter("Authorization", authHeader, ParameterType.HttpHeader);
		}
	}
}
