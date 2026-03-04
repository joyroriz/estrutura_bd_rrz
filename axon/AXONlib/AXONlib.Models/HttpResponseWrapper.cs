using System.Collections.Generic;

namespace AXONlib.Models;

public class HttpResponseWrapper
{
	public string method { get; set; }

	public string result { get; set; }

	public List<object> data { get; set; }

	public List<HttpErrorItem> error { get; set; }
}
