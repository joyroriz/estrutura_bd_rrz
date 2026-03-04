namespace RestSharp;

/// <summary>
/// Status for responses (surprised?)
/// </summary>
public enum ResponseStatus
{
	None,
	Completed,
	Error,
	TimedOut,
	Aborted
}
