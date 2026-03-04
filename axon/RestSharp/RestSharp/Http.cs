using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Cache;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using RestSharp.Extensions;

namespace RestSharp;

/// <summary>
/// HttpWebRequest wrapper (async methods)
/// </summary>
/// <summary>
/// HttpWebRequest wrapper
/// </summary>
/// <summary>
/// HttpWebRequest wrapper (sync methods)
/// </summary>
public class Http : IHttp, IHttpFactory
{
	private class TimeOutState
	{
		public bool TimedOut { get; set; }

		public HttpWebRequest Request { get; set; }
	}

	private const string LINE_BREAK = "\r\n";

	private const string FORM_BOUNDARY = "-----------------------------28947758029299";

	private TimeOutState timeoutState;

	private Encoding encoding = Encoding.UTF8;

	private readonly IDictionary<string, Action<HttpWebRequest, string>> restrictedHeaderActions;

	/// <summary>
	/// True if this HTTP request has any HTTP parameters
	/// </summary>
	protected bool HasParameters => Parameters.Any();

	/// <summary>
	/// True if this HTTP request has any HTTP cookies
	/// </summary>
	protected bool HasCookies => Cookies.Any();

	/// <summary>
	/// True if a request body has been specified
	/// </summary>
	protected bool HasBody
	{
		get
		{
			if (RequestBodyBytes == null)
			{
				return !string.IsNullOrEmpty(RequestBody);
			}
			return true;
		}
	}

	/// <summary>
	/// True if files have been set to be uploaded
	/// </summary>
	protected bool HasFiles => Files.Any();

	/// <summary>
	/// Always send a multipart/form-data request - even when no Files are present.
	/// </summary>
	public bool AlwaysMultipartFormData { get; set; }

	/// <summary>
	/// UserAgent to be sent with request
	/// </summary>
	public string UserAgent { get; set; }

	/// <summary>
	/// Timeout in milliseconds to be used for the request
	/// </summary>
	public int Timeout { get; set; }

	/// <summary>
	/// The number of milliseconds before the writing or reading times out.
	/// </summary>
	public int ReadWriteTimeout { get; set; }

	/// <summary>
	/// System.Net.ICredentials to be sent with request
	/// </summary>
	public ICredentials Credentials { get; set; }

	/// <summary>
	/// The System.Net.CookieContainer to be used for the request
	/// </summary>
	public CookieContainer CookieContainer { get; set; }

	/// <summary>
	/// The method to use to write the response instead of reading into RawBytes
	/// </summary>
	public Action<Stream> ResponseWriter { get; set; }

	/// <summary>
	/// Collection of files to be sent with request
	/// </summary>
	public IList<HttpFile> Files { get; private set; }

	/// <summary>
	/// Whether or not HTTP 3xx response redirects should be automatically followed
	/// </summary>
	public bool FollowRedirects { get; set; }

	/// <summary>
	/// X509CertificateCollection to be sent with request
	/// </summary>
	public X509CertificateCollection ClientCertificates { get; set; }

	/// <summary>
	/// Maximum number of automatic redirects to follow if FollowRedirects is true
	/// </summary>
	public int? MaxRedirects { get; set; }

	/// <summary>
	/// Determine whether or not the "default credentials" (e.g. the user account under which the current process is running)
	/// will be sent along to the server.
	/// </summary>
	public bool UseDefaultCredentials { get; set; }

	public Encoding Encoding
	{
		get
		{
			return encoding;
		}
		set
		{
			encoding = value;
		}
	}

	/// <summary>
	/// HTTP headers to be sent with request
	/// </summary>
	public IList<HttpHeader> Headers { get; private set; }

	/// <summary>
	/// HTTP parameters (QueryString or Form values) to be sent with request
	/// </summary>
	public IList<HttpParameter> Parameters { get; private set; }

	/// <summary>
	/// HTTP cookies to be sent with request
	/// </summary>
	public IList<HttpCookie> Cookies { get; private set; }

	/// <summary>
	/// Request body to be sent with request
	/// </summary>
	public string RequestBody { get; set; }

	/// <summary>
	/// Content type of the request body.
	/// </summary>
	public string RequestContentType { get; set; }

	/// <summary>
	/// An alternative to RequestBody, for when the caller already has the byte array.
	/// </summary>
	public byte[] RequestBodyBytes { get; set; }

	/// <summary>
	/// URL to call for this request
	/// </summary>
	public Uri Url { get; set; }

	/// <summary>
	/// Flag to send authorisation header with the HttpWebRequest
	/// </summary>
	public bool PreAuthenticate { get; set; }

	/// <summary>
	/// Proxy info to be sent with request
	/// </summary>
	public IWebProxy Proxy { get; set; }

	/// <summary>
	/// Caching policy for requests created with this wrapper.
	/// </summary>
	public RequestCachePolicy CachePolicy { get; set; }

	public HttpWebRequest DeleteAsync(Action<HttpResponse> action)
	{
		return GetStyleMethodInternalAsync("DELETE", action);
	}

	public HttpWebRequest GetAsync(Action<HttpResponse> action)
	{
		return GetStyleMethodInternalAsync("GET", action);
	}

	public HttpWebRequest HeadAsync(Action<HttpResponse> action)
	{
		return GetStyleMethodInternalAsync("HEAD", action);
	}

	public HttpWebRequest OptionsAsync(Action<HttpResponse> action)
	{
		return GetStyleMethodInternalAsync("OPTIONS", action);
	}

	public HttpWebRequest PostAsync(Action<HttpResponse> action)
	{
		return PutPostInternalAsync("POST", action);
	}

	public HttpWebRequest PutAsync(Action<HttpResponse> action)
	{
		return PutPostInternalAsync("PUT", action);
	}

	public HttpWebRequest PatchAsync(Action<HttpResponse> action)
	{
		return PutPostInternalAsync("PATCH", action);
	}

	public HttpWebRequest MergeAsync(Action<HttpResponse> action)
	{
		return PutPostInternalAsync("MERGE", action);
	}

	/// <summary>
	/// Execute an async POST-style request with the specified HTTP Method.  
	/// </summary>
	/// <param name="action"></param>
	/// <param name="httpMethod">The HTTP method to execute.</param>
	/// <returns></returns>
	public HttpWebRequest AsPostAsync(Action<HttpResponse> action, string httpMethod)
	{
		return PutPostInternalAsync(httpMethod.ToUpperInvariant(), action);
	}

	/// <summary>
	/// Execute an async GET-style request with the specified HTTP Method.  
	/// </summary>
	/// <param name="action"></param>
	/// <param name="httpMethod">The HTTP method to execute.</param>
	/// <returns></returns>
	public HttpWebRequest AsGetAsync(Action<HttpResponse> action, string httpMethod)
	{
		return GetStyleMethodInternalAsync(httpMethod.ToUpperInvariant(), action);
	}

	private HttpWebRequest GetStyleMethodInternalAsync(string method, Action<HttpResponse> callback)
	{
		HttpWebRequest httpWebRequest = null;
		try
		{
			Uri url = Url;
			httpWebRequest = ConfigureAsyncWebRequest(method, url);
			if (HasBody && (method == "DELETE" || method == "OPTIONS"))
			{
				httpWebRequest.ContentType = RequestContentType;
				WriteRequestBodyAsync(httpWebRequest, callback);
				return httpWebRequest;
			}
			timeoutState = new TimeOutState
			{
				Request = httpWebRequest
			};
			IAsyncResult asyncResult = httpWebRequest.BeginGetResponse(delegate(IAsyncResult result)
			{
				ResponseCallback(result, callback);
			}, httpWebRequest);
			SetTimeout(asyncResult, timeoutState);
			return httpWebRequest;
		}
		catch (Exception ex)
		{
			ExecuteCallback(CreateErrorResponse(ex), callback);
			return httpWebRequest;
		}
	}

	private HttpResponse CreateErrorResponse(Exception ex)
	{
		HttpResponse httpResponse = new HttpResponse();
		if (ex is WebException ex2 && ex2.Status == WebExceptionStatus.RequestCanceled)
		{
			httpResponse.ResponseStatus = (timeoutState.TimedOut ? ResponseStatus.TimedOut : ResponseStatus.Aborted);
			return httpResponse;
		}
		httpResponse.ErrorMessage = ex.Message;
		httpResponse.ErrorException = ex;
		httpResponse.ResponseStatus = ResponseStatus.Error;
		return httpResponse;
	}

	private HttpWebRequest PutPostInternalAsync(string method, Action<HttpResponse> callback)
	{
		HttpWebRequest httpWebRequest = null;
		try
		{
			httpWebRequest = ConfigureAsyncWebRequest(method, Url);
			PreparePostBody(httpWebRequest);
			WriteRequestBodyAsync(httpWebRequest, callback);
			return httpWebRequest;
		}
		catch (Exception ex)
		{
			ExecuteCallback(CreateErrorResponse(ex), callback);
			return httpWebRequest;
		}
	}

	private void WriteRequestBodyAsync(HttpWebRequest webRequest, Action<HttpResponse> callback)
	{
		timeoutState = new TimeOutState
		{
			Request = webRequest
		};
		IAsyncResult asyncResult;
		if (HasBody || HasFiles || AlwaysMultipartFormData)
		{
			webRequest.ContentLength = CalculateContentLength();
			asyncResult = webRequest.BeginGetRequestStream(delegate(IAsyncResult result)
			{
				RequestStreamCallback(result, callback);
			}, webRequest);
		}
		else
		{
			asyncResult = webRequest.BeginGetResponse(delegate(IAsyncResult r)
			{
				ResponseCallback(r, callback);
			}, webRequest);
		}
		SetTimeout(asyncResult, timeoutState);
	}

	private long CalculateContentLength()
	{
		if (RequestBodyBytes != null)
		{
			return RequestBodyBytes.Length;
		}
		if (!HasFiles && !AlwaysMultipartFormData)
		{
			return encoding.GetByteCount(RequestBody);
		}
		long num = 0L;
		foreach (HttpFile file in Files)
		{
			num += Encoding.GetByteCount(GetMultipartFileHeader(file));
			num += file.ContentLength;
			num += Encoding.GetByteCount("\r\n");
		}
		num = Parameters.Aggregate(num, (long current, HttpParameter param) => current + Encoding.GetByteCount(GetMultipartFormData(param)));
		return num + Encoding.GetByteCount(GetMultipartFooter());
	}

	private void RequestStreamCallback(IAsyncResult result, Action<HttpResponse> callback)
	{
		HttpWebRequest httpWebRequest = (HttpWebRequest)result.AsyncState;
		if (timeoutState.TimedOut)
		{
			HttpResponse httpResponse = new HttpResponse();
			httpResponse.ResponseStatus = ResponseStatus.TimedOut;
			HttpResponse response = httpResponse;
			ExecuteCallback(response, callback);
			return;
		}
		try
		{
			using Stream stream = httpWebRequest.EndGetRequestStream(result);
			if (HasFiles || AlwaysMultipartFormData)
			{
				WriteMultipartFormData(stream);
			}
			else if (RequestBodyBytes != null)
			{
				stream.Write(RequestBodyBytes, 0, RequestBodyBytes.Length);
			}
			else if (RequestBody != null)
			{
				WriteStringTo(stream, RequestBody);
			}
		}
		catch (Exception ex)
		{
			ExecuteCallback(CreateErrorResponse(ex), callback);
			return;
		}
		IAsyncResult asyncResult = httpWebRequest.BeginGetResponse(delegate(IAsyncResult r)
		{
			ResponseCallback(r, callback);
		}, httpWebRequest);
		SetTimeout(asyncResult, timeoutState);
	}

	private void SetTimeout(IAsyncResult asyncResult, TimeOutState timeOutState)
	{
		if (Timeout != 0)
		{
			ThreadPool.RegisterWaitForSingleObject(asyncResult.AsyncWaitHandle, TimeoutCallback, timeOutState, Timeout, executeOnlyOnce: true);
		}
	}

	private static void TimeoutCallback(object state, bool timedOut)
	{
		if (timedOut && state is TimeOutState timeOutState)
		{
			lock (timeOutState)
			{
				timeOutState.TimedOut = true;
			}
			if (timeOutState.Request != null)
			{
				timeOutState.Request.Abort();
			}
		}
	}

	private static void GetRawResponseAsync(IAsyncResult result, Action<HttpWebResponse> callback)
	{
		HttpWebResponse httpWebResponse;
		try
		{
			HttpWebRequest httpWebRequest = (HttpWebRequest)result.AsyncState;
			httpWebResponse = httpWebRequest.EndGetResponse(result) as HttpWebResponse;
		}
		catch (WebException ex)
		{
			if (ex.Status == WebExceptionStatus.RequestCanceled)
			{
				throw;
			}
			if (!(ex.Response is HttpWebResponse))
			{
				throw;
			}
			httpWebResponse = ex.Response as HttpWebResponse;
		}
		callback(httpWebResponse);
		httpWebResponse?.Close();
	}

	private void ResponseCallback(IAsyncResult result, Action<HttpResponse> callback)
	{
		HttpResponse response = new HttpResponse
		{
			ResponseStatus = ResponseStatus.None
		};
		try
		{
			if (timeoutState.TimedOut)
			{
				response.ResponseStatus = ResponseStatus.TimedOut;
				ExecuteCallback(response, callback);
				return;
			}
			GetRawResponseAsync(result, delegate(HttpWebResponse webResponse)
			{
				ExtractResponseData(response, webResponse);
				ExecuteCallback(response, callback);
			});
		}
		catch (Exception ex)
		{
			ExecuteCallback(CreateErrorResponse(ex), callback);
		}
	}

	private static void ExecuteCallback(HttpResponse response, Action<HttpResponse> callback)
	{
		PopulateErrorForIncompleteResponse(response);
		callback(response);
	}

	private static void PopulateErrorForIncompleteResponse(HttpResponse response)
	{
		if (response.ResponseStatus != ResponseStatus.Completed && response.ErrorException == null)
		{
			response.ErrorException = response.ResponseStatus.ToWebException();
			response.ErrorMessage = response.ErrorException.Message;
		}
	}

	private HttpWebRequest ConfigureAsyncWebRequest(string method, Uri url)
	{
		HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(url);
		httpWebRequest.UseDefaultCredentials = UseDefaultCredentials;
		httpWebRequest.PreAuthenticate = PreAuthenticate;
		AppendHeaders(httpWebRequest);
		AppendCookies(httpWebRequest);
		httpWebRequest.Method = method;
		if (!HasFiles && !AlwaysMultipartFormData)
		{
			httpWebRequest.ContentLength = 0L;
		}
		if (Credentials != null)
		{
			httpWebRequest.Credentials = Credentials;
		}
		if (UserAgent.HasValue())
		{
			httpWebRequest.UserAgent = UserAgent;
		}
		if (ClientCertificates != null)
		{
			httpWebRequest.ClientCertificates.AddRange(ClientCertificates);
		}
		httpWebRequest.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;
		httpWebRequest.ServicePoint.Expect100Continue = false;
		if (Timeout != 0)
		{
			httpWebRequest.Timeout = Timeout;
		}
		if (ReadWriteTimeout != 0)
		{
			httpWebRequest.ReadWriteTimeout = ReadWriteTimeout;
		}
		if (Proxy != null)
		{
			httpWebRequest.Proxy = Proxy;
		}
		if (CachePolicy != null)
		{
			httpWebRequest.CachePolicy = CachePolicy;
		}
		if (FollowRedirects && MaxRedirects.HasValue)
		{
			httpWebRequest.MaximumAutomaticRedirections = MaxRedirects.Value;
		}
		httpWebRequest.AllowAutoRedirect = FollowRedirects;
		return httpWebRequest;
	}

	/// <summary>
	///  Creates an IHttp
	/// </summary>
	/// <returns></returns>
	public IHttp Create()
	{
		return new Http();
	}

	/// <summary>
	/// Default constructor
	/// </summary>
	public Http()
	{
		Headers = new List<HttpHeader>();
		Files = new List<HttpFile>();
		Parameters = new List<HttpParameter>();
		Cookies = new List<HttpCookie>();
		restrictedHeaderActions = new Dictionary<string, Action<HttpWebRequest, string>>(StringComparer.OrdinalIgnoreCase);
		AddSharedHeaderActions();
		AddSyncHeaderActions();
	}

	private void AddSharedHeaderActions()
	{
		restrictedHeaderActions.Add("Accept", delegate(HttpWebRequest r, string v)
		{
			r.Accept = v;
		});
		restrictedHeaderActions.Add("Content-Type", delegate(HttpWebRequest r, string v)
		{
			r.ContentType = v;
		});
		restrictedHeaderActions.Add("Date", delegate(HttpWebRequest r, string v)
		{
			if (DateTime.TryParse(v, out var result))
			{
				r.Date = result;
			}
		});
		restrictedHeaderActions.Add("Host", delegate(HttpWebRequest r, string v)
		{
			r.Host = v;
		});
		restrictedHeaderActions.Add("Range", AddRange);
	}

	private static string GetMultipartFormContentType()
	{
		return string.Format("multipart/form-data; boundary={0}", "-----------------------------28947758029299");
	}

	private static string GetMultipartFileHeader(HttpFile file)
	{
		return string.Format("--{0}{4}Content-Disposition: form-data; name=\"{1}\"; filename=\"{2}\"{4}Content-Type: {3}{4}{4}", "-----------------------------28947758029299", file.Name, file.FileName, file.ContentType ?? "application/octet-stream", "\r\n");
	}

	private string GetMultipartFormData(HttpParameter param)
	{
		string format = ((param.Name == RequestContentType) ? "--{0}{3}Content-Type: {4}{3}Content-Disposition: form-data; name=\"{1}\"{3}{3}{2}{3}" : "--{0}{3}Content-Disposition: form-data; name=\"{1}\"{3}{3}{2}{3}");
		return string.Format(format, "-----------------------------28947758029299", param.Name, param.Value, "\r\n", param.ContentType);
	}

	private static string GetMultipartFooter()
	{
		return string.Format("--{0}--{1}", "-----------------------------28947758029299", "\r\n");
	}

	private void AppendHeaders(HttpWebRequest webRequest)
	{
		foreach (HttpHeader header in Headers)
		{
			if (restrictedHeaderActions.ContainsKey(header.Name))
			{
				restrictedHeaderActions[header.Name](webRequest, header.Value);
			}
			else
			{
				webRequest.Headers.Add(header.Name, header.Value);
			}
		}
	}

	private void AppendCookies(HttpWebRequest webRequest)
	{
		webRequest.CookieContainer = CookieContainer ?? new CookieContainer();
		foreach (HttpCookie cookie3 in Cookies)
		{
			Cookie cookie = new Cookie();
			cookie.Name = cookie3.Name;
			cookie.Value = cookie3.Value;
			cookie.Domain = webRequest.RequestUri.Host;
			Cookie cookie2 = cookie;
			webRequest.CookieContainer.Add(cookie2);
		}
	}

	private string EncodeParameters()
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (HttpParameter parameter in Parameters)
		{
			if (stringBuilder.Length > 1)
			{
				stringBuilder.Append("&");
			}
			stringBuilder.AppendFormat("{0}={1}", parameter.Name.UrlEncode(), parameter.Value.UrlEncode());
		}
		return stringBuilder.ToString();
	}

	private void PreparePostBody(HttpWebRequest webRequest)
	{
		if (HasFiles || AlwaysMultipartFormData)
		{
			webRequest.ContentType = GetMultipartFormContentType();
		}
		else if (HasParameters)
		{
			webRequest.ContentType = "application/x-www-form-urlencoded";
			RequestBody = EncodeParameters();
		}
		else if (HasBody)
		{
			webRequest.ContentType = RequestContentType;
		}
	}

	private void WriteStringTo(Stream stream, string toWrite)
	{
		byte[] bytes = Encoding.GetBytes(toWrite);
		stream.Write(bytes, 0, bytes.Length);
	}

	private void WriteMultipartFormData(Stream requestStream)
	{
		foreach (HttpParameter parameter in Parameters)
		{
			WriteStringTo(requestStream, GetMultipartFormData(parameter));
		}
		foreach (HttpFile file in Files)
		{
			WriteStringTo(requestStream, GetMultipartFileHeader(file));
			file.Writer(requestStream);
			WriteStringTo(requestStream, "\r\n");
		}
		WriteStringTo(requestStream, GetMultipartFooter());
	}

	private void ExtractResponseData(HttpResponse response, HttpWebResponse webResponse)
	{
		using (webResponse)
		{
			response.ContentEncoding = webResponse.ContentEncoding;
			response.Server = webResponse.Server;
			response.ContentType = webResponse.ContentType;
			response.ContentLength = webResponse.ContentLength;
			Stream responseStream = webResponse.GetResponseStream();
			ProcessResponseStream(responseStream, response);
			response.StatusCode = webResponse.StatusCode;
			response.StatusDescription = webResponse.StatusDescription;
			response.ResponseUri = webResponse.ResponseUri;
			response.ResponseStatus = ResponseStatus.Completed;
			if (webResponse.Cookies != null)
			{
				foreach (Cookie cookie in webResponse.Cookies)
				{
					response.Cookies.Add(new HttpCookie
					{
						Comment = cookie.Comment,
						CommentUri = cookie.CommentUri,
						Discard = cookie.Discard,
						Domain = cookie.Domain,
						Expired = cookie.Expired,
						Expires = cookie.Expires,
						HttpOnly = cookie.HttpOnly,
						Name = cookie.Name,
						Path = cookie.Path,
						Port = cookie.Port,
						Secure = cookie.Secure,
						TimeStamp = cookie.TimeStamp,
						Value = cookie.Value,
						Version = cookie.Version
					});
				}
			}
			string[] allKeys = webResponse.Headers.AllKeys;
			foreach (string name in allKeys)
			{
				string value = webResponse.Headers[name];
				response.Headers.Add(new HttpHeader
				{
					Name = name,
					Value = value
				});
			}
			webResponse.Close();
		}
	}

	private void ProcessResponseStream(Stream webResponseStream, HttpResponse response)
	{
		if (ResponseWriter == null)
		{
			response.RawBytes = webResponseStream.ReadAsBytes();
		}
		else
		{
			ResponseWriter(webResponseStream);
		}
	}

	private static void AddRange(HttpWebRequest r, string range)
	{
		Match match = Regex.Match(range, "(\\w+)=(\\d+)-(\\d+)$");
		if (match.Success)
		{
			string value = match.Groups[1].Value;
			int from = Convert.ToInt32(match.Groups[2].Value);
			int to = Convert.ToInt32(match.Groups[3].Value);
			r.AddRange(value, from, to);
		}
	}

	/// <summary>
	/// Execute a POST request
	/// </summary>
	public HttpResponse Post()
	{
		return PostPutInternal("POST");
	}

	/// <summary>
	/// Execute a PUT request
	/// </summary>
	public HttpResponse Put()
	{
		return PostPutInternal("PUT");
	}

	/// <summary>
	/// Execute a GET request
	/// </summary>
	public HttpResponse Get()
	{
		return GetStyleMethodInternal("GET");
	}

	/// <summary>
	/// Execute a HEAD request
	/// </summary>
	public HttpResponse Head()
	{
		return GetStyleMethodInternal("HEAD");
	}

	/// <summary>
	/// Execute an OPTIONS request
	/// </summary>
	public HttpResponse Options()
	{
		return GetStyleMethodInternal("OPTIONS");
	}

	/// <summary>
	/// Execute a DELETE request
	/// </summary>
	public HttpResponse Delete()
	{
		return GetStyleMethodInternal("DELETE");
	}

	/// <summary>
	/// Execute a PATCH request
	/// </summary>
	public HttpResponse Patch()
	{
		return PostPutInternal("PATCH");
	}

	/// <summary>
	/// Execute a MERGE request
	/// </summary>
	public HttpResponse Merge()
	{
		return PostPutInternal("MERGE");
	}

	/// <summary>
	/// Execute a GET-style request with the specified HTTP Method.  
	/// </summary>
	/// <param name="httpMethod">The HTTP method to execute.</param>
	/// <returns></returns>
	public HttpResponse AsGet(string httpMethod)
	{
		return GetStyleMethodInternal(httpMethod.ToUpperInvariant());
	}

	/// <summary>
	/// Execute a POST-style request with the specified HTTP Method.  
	/// </summary>
	/// <param name="httpMethod">The HTTP method to execute.</param>
	/// <returns></returns>
	public HttpResponse AsPost(string httpMethod)
	{
		return PostPutInternal(httpMethod.ToUpperInvariant());
	}

	private HttpResponse GetStyleMethodInternal(string method)
	{
		HttpWebRequest httpWebRequest = ConfigureWebRequest(method, Url);
		if (HasBody && (method == "DELETE" || method == "OPTIONS"))
		{
			httpWebRequest.ContentType = RequestContentType;
			WriteRequestBody(httpWebRequest);
		}
		return GetResponse(httpWebRequest);
	}

	private HttpResponse PostPutInternal(string method)
	{
		HttpWebRequest httpWebRequest = ConfigureWebRequest(method, Url);
		PreparePostBody(httpWebRequest);
		WriteRequestBody(httpWebRequest);
		return GetResponse(httpWebRequest);
	}

	private void AddSyncHeaderActions()
	{
		restrictedHeaderActions.Add("Connection", delegate(HttpWebRequest r, string v)
		{
			r.Connection = v;
		});
		restrictedHeaderActions.Add("Content-Length", delegate(HttpWebRequest r, string v)
		{
			r.ContentLength = Convert.ToInt64(v);
		});
		restrictedHeaderActions.Add("Expect", delegate(HttpWebRequest r, string v)
		{
			r.Expect = v;
		});
		restrictedHeaderActions.Add("If-Modified-Since", delegate(HttpWebRequest r, string v)
		{
			r.IfModifiedSince = Convert.ToDateTime(v);
		});
		restrictedHeaderActions.Add("Referer", delegate(HttpWebRequest r, string v)
		{
			r.Referer = v;
		});
		restrictedHeaderActions.Add("Transfer-Encoding", delegate(HttpWebRequest r, string v)
		{
			r.TransferEncoding = v;
			r.SendChunked = true;
		});
		restrictedHeaderActions.Add("User-Agent", delegate(HttpWebRequest r, string v)
		{
			r.UserAgent = v;
		});
	}

	private void ExtractErrorResponse(HttpResponse httpResponse, Exception ex)
	{
		if (ex is WebException ex2 && ex2.Status == WebExceptionStatus.Timeout)
		{
			httpResponse.ResponseStatus = ResponseStatus.TimedOut;
			httpResponse.ErrorMessage = ex.Message;
			httpResponse.ErrorException = ex2;
		}
		else
		{
			httpResponse.ErrorMessage = ex.Message;
			httpResponse.ErrorException = ex;
			httpResponse.ResponseStatus = ResponseStatus.Error;
		}
	}

	private HttpResponse GetResponse(HttpWebRequest request)
	{
		HttpResponse httpResponse = new HttpResponse();
		httpResponse.ResponseStatus = ResponseStatus.None;
		HttpResponse httpResponse2 = httpResponse;
		try
		{
			HttpWebResponse rawResponse = GetRawResponse(request);
			ExtractResponseData(httpResponse2, rawResponse);
			return httpResponse2;
		}
		catch (Exception ex)
		{
			ExtractErrorResponse(httpResponse2, ex);
			return httpResponse2;
		}
	}

	private static HttpWebResponse GetRawResponse(HttpWebRequest request)
	{
		try
		{
			return (HttpWebResponse)request.GetResponse();
		}
		catch (WebException ex)
		{
			if (ex.Response is HttpWebResponse)
			{
				return ex.Response as HttpWebResponse;
			}
			throw;
		}
	}

	private void WriteRequestBody(HttpWebRequest webRequest)
	{
		if (HasBody || HasFiles || AlwaysMultipartFormData)
		{
			webRequest.ContentLength = CalculateContentLength();
		}
		using Stream stream = webRequest.GetRequestStream();
		if (HasFiles || AlwaysMultipartFormData)
		{
			WriteMultipartFormData(stream);
		}
		else if (RequestBodyBytes != null)
		{
			stream.Write(RequestBodyBytes, 0, RequestBodyBytes.Length);
		}
		else if (RequestBody != null)
		{
			WriteStringTo(stream, RequestBody);
		}
	}

	private HttpWebRequest ConfigureWebRequest(string method, Uri url)
	{
		HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(url);
		httpWebRequest.UseDefaultCredentials = UseDefaultCredentials;
		httpWebRequest.PreAuthenticate = PreAuthenticate;
		httpWebRequest.ServicePoint.Expect100Continue = false;
		AppendHeaders(httpWebRequest);
		AppendCookies(httpWebRequest);
		httpWebRequest.Method = method;
		if (!HasFiles && !AlwaysMultipartFormData)
		{
			httpWebRequest.ContentLength = 0L;
		}
		httpWebRequest.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;
		if (ClientCertificates != null)
		{
			httpWebRequest.ClientCertificates.AddRange(ClientCertificates);
		}
		if (UserAgent.HasValue())
		{
			httpWebRequest.UserAgent = UserAgent;
		}
		if (Timeout != 0)
		{
			httpWebRequest.Timeout = Timeout;
		}
		if (ReadWriteTimeout != 0)
		{
			httpWebRequest.ReadWriteTimeout = ReadWriteTimeout;
		}
		if (Credentials != null)
		{
			httpWebRequest.Credentials = Credentials;
		}
		if (Proxy != null)
		{
			httpWebRequest.Proxy = Proxy;
		}
		if (CachePolicy != null)
		{
			httpWebRequest.CachePolicy = CachePolicy;
		}
		httpWebRequest.AllowAutoRedirect = FollowRedirects;
		if (FollowRedirects && MaxRedirects.HasValue)
		{
			httpWebRequest.MaximumAutomaticRedirections = MaxRedirects.Value;
		}
		return httpWebRequest;
	}
}
