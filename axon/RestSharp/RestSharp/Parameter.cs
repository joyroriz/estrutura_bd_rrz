namespace RestSharp;

/// <summary>
/// Parameter container for REST requests
/// </summary>
public class Parameter
{
	/// <summary>
	/// Name of the parameter
	/// </summary>
	public string Name { get; set; }

	/// <summary>
	/// Value of the parameter
	/// </summary>
	public object Value { get; set; }

	/// <summary>
	/// Type of the parameter
	/// </summary>
	public ParameterType Type { get; set; }

	/// <summary>
	/// MIME content type of the parameter
	/// </summary>
	public string ContentType { get; set; }

	/// <summary>
	/// Return a human-readable representation of this parameter
	/// </summary>
	/// <returns>String</returns>
	public override string ToString()
	{
		return $"{Name}={Value}";
	}
}
