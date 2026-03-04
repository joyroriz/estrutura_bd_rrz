using System;
using System.Collections.Generic;
using System.Net;
using RestSharp.Extensions;

namespace RestSharp;

/// <summary>
/// HTTP response data
/// </summary>
public class HttpResponse : IHttpResponse
{
	private string content;

	/// <summary>
	/// MIME content type of response
	/// </summary>
	public string ContentType { get; set; }

	/// <summary>
	/// Length in bytes of the response content
	/// </summary>
	public long ContentLength { get; set; }

	/// <summary>
	/// Encoding of the response content
	/// </summary>
	public string ContentEncoding { get; set; }

	/// <summary>
	/// Lazy-loaded string representation of response content
	/// </summary>
	public string Content => content ?? (content = RawBytes.AsString());

	/// <summary>
	/// HTTP response status code
	/// </summary>
	public HttpStatusCode StatusCode { get; set; }

	/// <summary>
	/// Description of HTTP status returned
	/// </summary>
	public string StatusDescription { get; set; }

	/// <summary>
	/// Response content
	/// </summary>
	public byte[] RawBytes { get; set; }

	/// <summary>
	/// The URL that actually responded to the content (different from request if redirected)
	/// </summary>
	public Uri ResponseUri { get; set; }

	/// <summary>
	/// HttpWebResponse.Server
	/// </summary>
	public string Server { get; set; }

	/// <summary>
	/// Headers returned by server with the response
	/// </summary>
	public IList<HttpHeader> Headers { get; private set; }

	/// <summary>
	/// Cookies returned by server with the response
	/// </summary>
	public IList<HttpCookie> Cookies { get; private set; }

	/// <summary>
	/// Status of the request. Will return Error for transport errors.
	/// HTTP errors will still return ResponseStatus.Completed, check StatusCode instead
	/// </summary>
	public ResponseStatus ResponseStatus { get; set; }

	/// <summary>
	/// Transport or other non-HTTP error generated while attempting request
	/// </summary>
	public string ErrorMessage { get; set; }

	/// <summary>
	/// Exception thrown when error is encountered.
	/// </summary>
	public Exception ErrorException { get; set; }

	/// <summary>
	/// Default constructor
	/// </summary>
	public HttpResponse()
	{
		ResponseStatus = ResponseStatus.None;
		Headers = new List<HttpHeader>();
		Cookies = new List<HttpCookie>();
	}
}
