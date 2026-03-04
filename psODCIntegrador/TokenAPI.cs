using System;

namespace psODCIntegrador;

public class TokenAPI
{
	public string AccountId { get; set; }

	public string ReferenceId { get; set; }

	public string ApiName { get; set; }

	public string Token { get; set; }

	public DateTime? ExpiredAt { get; set; }
}
