using System;

namespace RestSharp.Authenticators.OAuth;

[Serializable]
internal class WebParameter : WebPair
{
	public WebParameter(string name, string value)
		: base(name, value)
	{
	}
}
