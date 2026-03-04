using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Cache;
using System.Reflection;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using RestSharp.Authenticators;
using RestSharp.Deserializers;
using RestSharp.Extensions;

namespace RestSharp;

/// <summary>
/// Client to translate RestRequests into Http requests and process response result
/// </summary>
public class RestClient : IRestClient
{
	private static readonly Version version = new AssemblyName(Assembly.GetExecutingAssembly().FullName).Version;

	public IHttpFactory HttpFactory = new SimpleFactory<Http>();

	private readonly Regex structuredSyntaxSuffixRegex = new Regex("\\+\\w+$", RegexOptions.Compiled);

	private readonly Regex structuredSyntaxSuffixWildcardRegex = new Regex("^\\*\\+\\w+$", RegexOptions.Compiled);

	/// <summary>
	/// Maximum number of redirects to follow if FollowRedirects is true
	/// </summary>
	public int? MaxRedirects { get; set; }

	/// <summary>
	/// X509CertificateCollection to be sent with request
	/// </summary>
	public X509CertificateCollection ClientCertificates { get; set; }

	/// <summary>
	/// Proxy to use for requests made by this client instance.
	/// Passed on to underlying WebRequest if set.
	/// </summary>
	public IWebProxy Proxy { get; set; }

	/// <summary>
	/// The cache policy to use for requests initiated by this client instance.
	/// </summary>
	public RequestCachePolicy CachePolicy { get; set; }

	/// <summary>
	/// Default is true. Determine whether or not requests that result in 
	/// HTTP status codes of 3xx should follow returned redirect
	/// </summary>
	public bool FollowRedirects { get; set; }

	/// <summary>
	/// The CookieContainer used for requests made by this client instance
	/// </summary>
	public CookieContainer CookieContainer { get; set; }

	/// <summary>
	/// UserAgent to use for requests made by this client instance
	/// </summary>
	public string UserAgent { get; set; }

	/// <summary>
	/// Timeout in milliseconds to use for requests made by this client instance
	/// </summary>
	public int Timeout { get; set; }

	/// <summary>
	/// The number of milliseconds before the writing or reading times out.
	/// </summary>
	public int ReadWriteTimeout { get; set; }

	/// <summary>
	/// Whether to invoke async callbacks using the SynchronizationContext.Current captured when invoked
	/// </summary>
	public bool UseSynchronizationContext { get; set; }

	/// <summary>
	/// Authenticator to use for requests made by this client instance
	/// </summary>
	public IAuthenticator Authenticator { get; set; }

	/// <summary>
	/// Combined with Request.Resource to construct URL for request
	/// Should include scheme and domain without trailing slash.
	/// </summary>
	/// <example>
	/// client.BaseUrl = new Uri("http://example.com");
	/// </example>
	public virtual Uri BaseUrl { get; set; }

	public Encoding Encoding { get; set; }

	public bool PreAuthenticate { get; set; }

	private IDictionary<string, IDeserializer> ContentHandlers { get; set; }

	private IList<string> AcceptTypes { get; set; }

	/// <summary>
	/// Parameters included with every request made with this instance of RestClient
	/// If specified in both client and request, the request wins
	/// </summary>
	public IList<Parameter> DefaultParameters { get; private set; }

	/// <summary>
	/// Executes the request and callback asynchronously, authenticating if needed
	/// </summary>
	/// <param name="request">Request to be executed</param>
	/// <param name="callback">Callback function to be executed upon completion providing access to the async handle.</param>
	public virtual RestRequestAsyncHandle ExecuteAsync(IRestRequest request, Action<IRestResponse, RestRequestAsyncHandle> callback)
	{
		string name = Enum.GetName(typeof(Method), request.Method);
		switch (request.Method)
		{
		case Method.POST:
		case Method.PUT:
		case Method.PATCH:
		case Method.MERGE:
			return ExecuteAsync(request, callback, name, DoAsPostAsync);
		default:
			return ExecuteAsync(request, callback, name, DoAsGetAsync);
		}
	}

	/// <summary>
	/// Executes a GET-style request and callback asynchronously, authenticating if needed
	/// </summary>
	/// <param name="request">Request to be executed</param>
	/// <param name="callback">Callback function to be executed upon completion providing access to the async handle.</param>
	/// <param name="httpMethod">The HTTP method to execute</param>
	public virtual RestRequestAsyncHandle ExecuteAsyncGet(IRestRequest request, Action<IRestResponse, RestRequestAsyncHandle> callback, string httpMethod)
	{
		return ExecuteAsync(request, callback, httpMethod, DoAsGetAsync);
	}

	/// <summary>
	/// Executes a POST-style request and callback asynchronously, authenticating if needed
	/// </summary>
	/// <param name="request">Request to be executed</param>
	/// <param name="callback">Callback function to be executed upon completion providing access to the async handle.</param>
	/// <param name="httpMethod">The HTTP method to execute</param>
	public virtual RestRequestAsyncHandle ExecuteAsyncPost(IRestRequest request, Action<IRestResponse, RestRequestAsyncHandle> callback, string httpMethod)
	{
		request.Method = Method.POST;
		return ExecuteAsync(request, callback, httpMethod, DoAsPostAsync);
	}

	private RestRequestAsyncHandle ExecuteAsync(IRestRequest request, Action<IRestResponse, RestRequestAsyncHandle> callback, string httpMethod, Func<IHttp, Action<HttpResponse>, string, HttpWebRequest> getWebRequest)
	{
		IHttp http = HttpFactory.Create();
		AuthenticateIfNeeded(this, request);
		ConfigureHttp(request, http);
		RestRequestAsyncHandle asyncHandle = new RestRequestAsyncHandle();
		Action<HttpResponse> action = delegate(HttpResponse r)
		{
			ProcessResponse(request, r, asyncHandle, callback);
		};
		if (UseSynchronizationContext && SynchronizationContext.Current != null)
		{
			SynchronizationContext ctx = SynchronizationContext.Current;
			Action<HttpResponse> cb = action;
			action = delegate(HttpResponse resp)
			{
				ctx.Post(delegate
				{
					cb(resp);
				}, null);
			};
		}
		asyncHandle.WebRequest = getWebRequest(http, action, httpMethod);
		return asyncHandle;
	}

	private static HttpWebRequest DoAsGetAsync(IHttp http, Action<HttpResponse> responseCb, string method)
	{
		return http.AsGetAsync(responseCb, method);
	}

	private static HttpWebRequest DoAsPostAsync(IHttp http, Action<HttpResponse> responseCb, string method)
	{
		return http.AsPostAsync(responseCb, method);
	}

	private static void ProcessResponse(IRestRequest request, HttpResponse httpResponse, RestRequestAsyncHandle asyncHandle, Action<IRestResponse, RestRequestAsyncHandle> callback)
	{
		RestResponse arg = ConvertToRestResponse(request, httpResponse);
		callback(arg, asyncHandle);
	}

	/// <summary>
	/// Executes the request and callback asynchronously, authenticating if needed
	/// </summary>
	/// <typeparam name="T">Target deserialization type</typeparam>
	/// <param name="request">Request to be executed</param>
	/// <param name="callback">Callback function to be executed upon completion</param>
	public virtual RestRequestAsyncHandle ExecuteAsync<T>(IRestRequest request, Action<IRestResponse<T>, RestRequestAsyncHandle> callback)
	{
		return ExecuteAsync(request, delegate(IRestResponse response, RestRequestAsyncHandle asyncHandle)
		{
			DeserializeResponse(request, callback, response, asyncHandle);
		});
	}

	/// <summary>
	/// Executes a GET-style request and callback asynchronously, authenticating if needed
	/// </summary>
	/// <typeparam name="T">Target deserialization type</typeparam>
	/// <param name="request">Request to be executed</param>
	/// <param name="callback">Callback function to be executed upon completion</param>
	/// <param name="httpMethod">The HTTP method to execute</param>
	public virtual RestRequestAsyncHandle ExecuteAsyncGet<T>(IRestRequest request, Action<IRestResponse<T>, RestRequestAsyncHandle> callback, string httpMethod)
	{
		return ExecuteAsyncGet(request, delegate(IRestResponse response, RestRequestAsyncHandle asyncHandle)
		{
			DeserializeResponse(request, callback, response, asyncHandle);
		}, httpMethod);
	}

	/// <summary>
	/// Executes a POST-style request and callback asynchronously, authenticating if needed
	/// </summary>
	/// <typeparam name="T">Target deserialization type</typeparam>
	/// <param name="request">Request to be executed</param>
	/// <param name="callback">Callback function to be executed upon completion</param>
	/// <param name="httpMethod">The HTTP method to execute</param>
	public virtual RestRequestAsyncHandle ExecuteAsyncPost<T>(IRestRequest request, Action<IRestResponse<T>, RestRequestAsyncHandle> callback, string httpMethod)
	{
		return ExecuteAsyncPost(request, delegate(IRestResponse response, RestRequestAsyncHandle asyncHandle)
		{
			DeserializeResponse(request, callback, response, asyncHandle);
		}, httpMethod);
	}

	private void DeserializeResponse<T>(IRestRequest request, Action<IRestResponse<T>, RestRequestAsyncHandle> callback, IRestResponse response, RestRequestAsyncHandle asyncHandle)
	{
		IRestResponse<T> arg;
		try
		{
			arg = Deserialize<T>(request, response);
		}
		catch (Exception ex)
		{
			RestResponse<T> restResponse = new RestResponse<T>();
			restResponse.Request = request;
			restResponse.ResponseStatus = ResponseStatus.Error;
			restResponse.ErrorMessage = ex.Message;
			restResponse.ErrorException = ex;
			arg = restResponse;
		}
		callback(arg, asyncHandle);
	}

	/// <summary>
	/// Executes a GET-style request asynchronously, authenticating if needed
	/// </summary>
	/// <typeparam name="T">Target deserialization type</typeparam>
	/// <param name="request">Request to be executed</param>
	public virtual Task<IRestResponse<T>> ExecuteGetTaskAsync<T>(IRestRequest request)
	{
		return ExecuteGetTaskAsync<T>(request, CancellationToken.None);
	}

	/// <summary>
	/// Executes a GET-style request asynchronously, authenticating if needed
	/// </summary>
	/// <typeparam name="T">Target deserialization type</typeparam>
	/// <param name="request">Request to be executed</param>
	/// <param name="token">The cancellation token</param>
	public virtual Task<IRestResponse<T>> ExecuteGetTaskAsync<T>(IRestRequest request, CancellationToken token)
	{
		if (request == null)
		{
			throw new ArgumentNullException("request");
		}
		request.Method = Method.GET;
		return ExecuteTaskAsync<T>(request, token);
	}

	/// <summary>
	/// Executes a POST-style request asynchronously, authenticating if needed
	/// </summary>
	/// <typeparam name="T">Target deserialization type</typeparam>
	/// <param name="request">Request to be executed</param>
	public virtual Task<IRestResponse<T>> ExecutePostTaskAsync<T>(IRestRequest request)
	{
		return ExecutePostTaskAsync<T>(request, CancellationToken.None);
	}

	/// <summary>
	/// Executes a POST-style request asynchronously, authenticating if needed
	/// </summary>
	/// <typeparam name="T">Target deserialization type</typeparam>
	/// <param name="request">Request to be executed</param>
	/// <param name="token">The cancellation token</param>
	public virtual Task<IRestResponse<T>> ExecutePostTaskAsync<T>(IRestRequest request, CancellationToken token)
	{
		if (request == null)
		{
			throw new ArgumentNullException("request");
		}
		request.Method = Method.POST;
		return ExecuteTaskAsync<T>(request, token);
	}

	/// <summary>
	/// Executes the request asynchronously, authenticating if needed
	/// </summary>
	/// <typeparam name="T">Target deserialization type</typeparam>
	/// <param name="request">Request to be executed</param>
	public virtual Task<IRestResponse<T>> ExecuteTaskAsync<T>(IRestRequest request)
	{
		return ExecuteTaskAsync<T>(request, CancellationToken.None);
	}

	/// <summary>
	/// Executes the request asynchronously, authenticating if needed
	/// </summary>
	/// <typeparam name="T">Target deserialization type</typeparam>
	/// <param name="request">Request to be executed</param>
	/// <param name="token">The cancellation token</param>
	public virtual Task<IRestResponse<T>> ExecuteTaskAsync<T>(IRestRequest request, CancellationToken token)
	{
		if (request == null)
		{
			throw new ArgumentNullException("request");
		}
		TaskCompletionSource<IRestResponse<T>> taskCompletionSource = new TaskCompletionSource<IRestResponse<T>>();
		try
		{
			RestRequestAsyncHandle async = ExecuteAsync(request, delegate(IRestResponse<T> response, RestRequestAsyncHandle _)
			{
				if (token.IsCancellationRequested)
				{
					taskCompletionSource.TrySetCanceled();
				}
				else
				{
					taskCompletionSource.TrySetResult(response);
				}
			});
			CancellationTokenRegistration registration = token.Register(delegate
			{
				async.Abort();
				taskCompletionSource.TrySetCanceled();
			});
			taskCompletionSource.Task.ContinueWith(delegate
			{
				registration.Dispose();
			}, token);
		}
		catch (Exception exception)
		{
			taskCompletionSource.TrySetException(exception);
		}
		return taskCompletionSource.Task;
	}

	/// <summary>
	/// Executes the request asynchronously, authenticating if needed
	/// </summary>
	/// <param name="request">Request to be executed</param>
	public virtual Task<IRestResponse> ExecuteTaskAsync(IRestRequest request)
	{
		return ExecuteTaskAsync(request, CancellationToken.None);
	}

	/// <summary>
	/// Executes a GET-style asynchronously, authenticating if needed
	/// </summary>
	/// <param name="request">Request to be executed</param>
	public virtual Task<IRestResponse> ExecuteGetTaskAsync(IRestRequest request)
	{
		return ExecuteGetTaskAsync(request, CancellationToken.None);
	}

	/// <summary>
	/// Executes a GET-style asynchronously, authenticating if needed
	/// </summary>
	/// <param name="request">Request to be executed</param>
	/// <param name="token">The cancellation token</param>
	public virtual Task<IRestResponse> ExecuteGetTaskAsync(IRestRequest request, CancellationToken token)
	{
		if (request == null)
		{
			throw new ArgumentNullException("request");
		}
		request.Method = Method.GET;
		return ExecuteTaskAsync(request, token);
	}

	/// <summary>
	/// Executes a POST-style asynchronously, authenticating if needed
	/// </summary>
	/// <param name="request">Request to be executed</param>
	public virtual Task<IRestResponse> ExecutePostTaskAsync(IRestRequest request)
	{
		return ExecutePostTaskAsync(request, CancellationToken.None);
	}

	/// <summary>
	/// Executes a POST-style asynchronously, authenticating if needed
	/// </summary>
	/// <param name="request">Request to be executed</param>
	/// <param name="token">The cancellation token</param>
	public virtual Task<IRestResponse> ExecutePostTaskAsync(IRestRequest request, CancellationToken token)
	{
		if (request == null)
		{
			throw new ArgumentNullException("request");
		}
		request.Method = Method.POST;
		return ExecuteTaskAsync(request, token);
	}

	/// <summary>
	/// Executes the request asynchronously, authenticating if needed
	/// </summary>
	/// <param name="request">Request to be executed</param>
	/// <param name="token">The cancellation token</param>
	public virtual Task<IRestResponse> ExecuteTaskAsync(IRestRequest request, CancellationToken token)
	{
		if (request == null)
		{
			throw new ArgumentNullException("request");
		}
		TaskCompletionSource<IRestResponse> taskCompletionSource = new TaskCompletionSource<IRestResponse>();
		try
		{
			RestRequestAsyncHandle async = ExecuteAsync(request, delegate(IRestResponse response, RestRequestAsyncHandle _)
			{
				if (token.IsCancellationRequested)
				{
					taskCompletionSource.TrySetCanceled();
				}
				else
				{
					taskCompletionSource.TrySetResult(response);
				}
			});
			CancellationTokenRegistration registration = token.Register(delegate
			{
				async.Abort();
				taskCompletionSource.TrySetCanceled();
			});
			taskCompletionSource.Task.ContinueWith(delegate
			{
				registration.Dispose();
			}, token);
		}
		catch (Exception exception)
		{
			taskCompletionSource.TrySetException(exception);
		}
		return taskCompletionSource.Task;
	}

	/// <summary>
	/// Default constructor that registers default content handlers
	/// </summary>
	public RestClient()
	{
		Encoding = Encoding.UTF8;
		ContentHandlers = new Dictionary<string, IDeserializer>();
		AcceptTypes = new List<string>();
		DefaultParameters = new List<Parameter>();
		AddHandler("application/json", new JsonDeserializer());
		AddHandler("application/xml", new XmlDeserializer());
		AddHandler("text/json", new JsonDeserializer());
		AddHandler("text/x-json", new JsonDeserializer());
		AddHandler("text/javascript", new JsonDeserializer());
		AddHandler("text/xml", new XmlDeserializer());
		AddHandler("*+json", new JsonDeserializer());
		AddHandler("*+xml", new XmlDeserializer());
		AddHandler("*", new XmlDeserializer());
		FollowRedirects = true;
	}

	/// <summary>
	/// Sets the BaseUrl property for requests made by this client instance
	/// </summary>
	/// <param name="baseUrl"></param>
	public RestClient(Uri baseUrl)
		: this()
	{
		BaseUrl = baseUrl;
	}

	/// <summary>
	/// Sets the BaseUrl property for requests made by this client instance
	/// </summary>
	/// <param name="baseUrl"></param>
	public RestClient(string baseUrl)
		: this()
	{
		if (string.IsNullOrEmpty(baseUrl))
		{
			throw new ArgumentNullException("baseUrl");
		}
		BaseUrl = new Uri(baseUrl);
	}

	/// <summary>
	/// Registers a content handler to process response content
	/// </summary>
	/// <param name="contentType">MIME content type of the response content</param>
	/// <param name="deserializer">Deserializer to use to process content</param>
	public void AddHandler(string contentType, IDeserializer deserializer)
	{
		ContentHandlers[contentType] = deserializer;
		if (contentType != "*" && !structuredSyntaxSuffixWildcardRegex.IsMatch(contentType))
		{
			AcceptTypes.Add(contentType);
			string value = string.Join(", ", AcceptTypes.ToArray());
			this.RemoveDefaultParameter("Accept");
			this.AddDefaultParameter("Accept", value, ParameterType.HttpHeader);
		}
	}

	/// <summary>
	/// Remove a content handler for the specified MIME content type
	/// </summary>
	/// <param name="contentType">MIME content type to remove</param>
	public void RemoveHandler(string contentType)
	{
		ContentHandlers.Remove(contentType);
		AcceptTypes.Remove(contentType);
		this.RemoveDefaultParameter("Accept");
	}

	/// <summary>
	/// Remove all content handlers
	/// </summary>
	public void ClearHandlers()
	{
		ContentHandlers.Clear();
		AcceptTypes.Clear();
		this.RemoveDefaultParameter("Accept");
	}

	/// <summary>
	/// Retrieve the handler for the specified MIME content type
	/// </summary>
	/// <param name="contentType">MIME content type to retrieve</param>
	/// <returns>IDeserializer instance</returns>
	private IDeserializer GetHandler(string contentType)
	{
		if (contentType == null)
		{
			throw new ArgumentNullException("contentType");
		}
		if (string.IsNullOrEmpty(contentType) && ContentHandlers.ContainsKey("*"))
		{
			return ContentHandlers["*"];
		}
		int num = contentType.IndexOf(';');
		if (num > -1)
		{
			contentType = contentType.Substring(0, num);
		}
		if (ContentHandlers.ContainsKey(contentType))
		{
			return ContentHandlers[contentType];
		}
		Match match = structuredSyntaxSuffixRegex.Match(contentType);
		if (match.Success)
		{
			string key = "*" + match.Value;
			if (ContentHandlers.ContainsKey(key))
			{
				return ContentHandlers[key];
			}
		}
		if (ContentHandlers.ContainsKey("*"))
		{
			return ContentHandlers["*"];
		}
		return null;
	}

	private void AuthenticateIfNeeded(RestClient client, IRestRequest request)
	{
		if (Authenticator != null)
		{
			Authenticator.Authenticate(client, request);
		}
	}

	/// <summary>
	/// Assembles URL to call based on parameters, method and resource
	/// </summary>
	/// <param name="request">RestRequest to execute</param>
	/// <returns>Assembled System.Uri</returns>
	public Uri BuildUri(IRestRequest request)
	{
		if (BaseUrl == null)
		{
			throw new NullReferenceException("RestClient must contain a value for BaseUrl");
		}
		string text = request.Resource;
		IEnumerable<Parameter> enumerable = request.Parameters.Where((Parameter p) => p.Type == ParameterType.UrlSegment);
		UriBuilder uriBuilder = new UriBuilder(BaseUrl);
		foreach (Parameter item in enumerable)
		{
			if (item.Value == null)
			{
				throw new ArgumentException($"Cannot build uri when url segment parameter '{item.Name}' value is null.", "request");
			}
			if (!string.IsNullOrEmpty(text))
			{
				text = text.Replace("{" + item.Name + "}", item.Value.ToString().UrlEncode());
			}
			uriBuilder.Path = uriBuilder.Path.UrlDecode().Replace("{" + item.Name + "}", item.Value.ToString().UrlEncode());
		}
		BaseUrl = new Uri(uriBuilder.ToString());
		if (!string.IsNullOrEmpty(text) && text.StartsWith("/"))
		{
			text = text.Substring(1);
		}
		if (BaseUrl != null && !string.IsNullOrEmpty(BaseUrl.AbsoluteUri))
		{
			if (!BaseUrl.AbsoluteUri.EndsWith("/") && !string.IsNullOrEmpty(text))
			{
				text = "/" + text;
			}
			text = (string.IsNullOrEmpty(text) ? BaseUrl.AbsoluteUri : $"{BaseUrl}{text}");
		}
		IEnumerable<Parameter> enumerable2 = ((request.Method == Method.POST || request.Method == Method.PUT || request.Method == Method.PATCH) ? request.Parameters.Where((Parameter p) => p.Type == ParameterType.QueryString).ToList() : request.Parameters.Where((Parameter p) => p.Type == ParameterType.GetOrPost || p.Type == ParameterType.QueryString).ToList());
		if (!enumerable2.Any())
		{
			return new Uri(text);
		}
		string text2 = EncodeParameters(enumerable2);
		string text3 = ((text != null && text.Contains("?")) ? "&" : "?");
		text = text + text3 + text2;
		return new Uri(text);
	}

	private static string EncodeParameters(IEnumerable<Parameter> parameters)
	{
		return string.Join("&", parameters.Select(EncodeParameter).ToArray());
	}

	private static string EncodeParameter(Parameter parameter)
	{
		if (parameter.Value != null)
		{
			return parameter.Name.UrlEncode() + "=" + parameter.Value.ToString().UrlEncode();
		}
		return parameter.Name.UrlEncode() + "=";
	}

	private void ConfigureHttp(IRestRequest request, IHttp http)
	{
		http.Encoding = Encoding;
		http.AlwaysMultipartFormData = request.AlwaysMultipartFormData;
		http.UseDefaultCredentials = request.UseDefaultCredentials;
		http.ResponseWriter = request.ResponseWriter;
		http.CookieContainer = CookieContainer;
		foreach (Parameter p3 in DefaultParameters)
		{
			List<Parameter> parameters = request.Parameters;
			Func<Parameter, bool> predicate = (Parameter p2) => p2.Name == p3.Name && p2.Type == p3.Type;
			if (!parameters.Any(predicate))
			{
				request.AddParameter(p3);
			}
		}
		if (request.Parameters.All((Parameter p2) => p2.Name.ToLowerInvariant() != "accept"))
		{
			string value = string.Join(", ", AcceptTypes.ToArray());
			request.AddParameter("Accept", value, ParameterType.HttpHeader);
		}
		http.Url = BuildUri(request);
		http.PreAuthenticate = PreAuthenticate;
		string text = UserAgent ?? http.UserAgent;
		http.UserAgent = (text.HasValue() ? text : ("RestSharp/" + version));
		int num = ((request.Timeout > 0) ? request.Timeout : Timeout);
		if (num > 0)
		{
			http.Timeout = num;
		}
		int num2 = ((request.ReadWriteTimeout > 0) ? request.ReadWriteTimeout : ReadWriteTimeout);
		if (num2 > 0)
		{
			http.ReadWriteTimeout = num2;
		}
		http.FollowRedirects = FollowRedirects;
		if (ClientCertificates != null)
		{
			http.ClientCertificates = ClientCertificates;
		}
		http.MaxRedirects = MaxRedirects;
		http.CachePolicy = CachePolicy;
		if (request.Credentials != null)
		{
			http.Credentials = request.Credentials;
		}
		IEnumerable<HttpHeader> enumerable = from p in request.Parameters
			where p.Type == ParameterType.HttpHeader
			select new HttpHeader
			{
				Name = p.Name,
				Value = Convert.ToString(p.Value)
			};
		foreach (HttpHeader item in enumerable)
		{
			http.Headers.Add(item);
		}
		IEnumerable<HttpCookie> enumerable2 = from p in request.Parameters
			where p.Type == ParameterType.Cookie
			select new HttpCookie
			{
				Name = p.Name,
				Value = Convert.ToString(p.Value)
			};
		foreach (HttpCookie item2 in enumerable2)
		{
			http.Cookies.Add(item2);
		}
		IEnumerable<HttpParameter> enumerable3 = from p in request.Parameters
			where p.Type == ParameterType.GetOrPost && p.Value != null
			select new HttpParameter
			{
				Name = p.Name,
				Value = Convert.ToString(p.Value)
			};
		foreach (HttpParameter item3 in enumerable3)
		{
			http.Parameters.Add(item3);
		}
		foreach (FileParameter file in request.Files)
		{
			http.Files.Add(new HttpFile
			{
				Name = file.Name,
				ContentType = file.ContentType,
				Writer = file.Writer,
				FileName = file.FileName,
				ContentLength = file.ContentLength
			});
		}
		Parameter parameter = request.Parameters.FirstOrDefault((Parameter p) => p.Type == ParameterType.RequestBody);
		if (parameter != null)
		{
			http.RequestContentType = parameter.Name;
			if (!http.Files.Any())
			{
				object value2 = parameter.Value;
				if (value2 is byte[])
				{
					http.RequestBodyBytes = (byte[])value2;
				}
				else
				{
					http.RequestBody = Convert.ToString(parameter.Value);
				}
			}
			else
			{
				http.Parameters.Add(new HttpParameter
				{
					Name = parameter.Name,
					Value = Convert.ToString(parameter.Value),
					ContentType = parameter.ContentType
				});
			}
		}
		ConfigureProxy(http);
	}

	private void ConfigureProxy(IHttp http)
	{
		if (Proxy != null)
		{
			http.Proxy = Proxy;
		}
	}

	private static RestResponse ConvertToRestResponse(IRestRequest request, HttpResponse httpResponse)
	{
		RestResponse restResponse = new RestResponse();
		restResponse.Content = httpResponse.Content;
		restResponse.ContentEncoding = httpResponse.ContentEncoding;
		restResponse.ContentLength = httpResponse.ContentLength;
		restResponse.ContentType = httpResponse.ContentType;
		restResponse.ErrorException = httpResponse.ErrorException;
		restResponse.ErrorMessage = httpResponse.ErrorMessage;
		restResponse.RawBytes = httpResponse.RawBytes;
		restResponse.ResponseStatus = httpResponse.ResponseStatus;
		restResponse.ResponseUri = httpResponse.ResponseUri;
		restResponse.Server = httpResponse.Server;
		restResponse.StatusCode = httpResponse.StatusCode;
		restResponse.StatusDescription = httpResponse.StatusDescription;
		restResponse.Request = request;
		RestResponse restResponse2 = restResponse;
		foreach (HttpHeader header in httpResponse.Headers)
		{
			restResponse2.Headers.Add(new Parameter
			{
				Name = header.Name,
				Value = header.Value,
				Type = ParameterType.HttpHeader
			});
		}
		foreach (HttpCookie cookie in httpResponse.Cookies)
		{
			restResponse2.Cookies.Add(new RestResponseCookie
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
		return restResponse2;
	}

	private IRestResponse<T> Deserialize<T>(IRestRequest request, IRestResponse raw)
	{
		request.OnBeforeDeserialization(raw);
		IRestResponse<T> restResponse = new RestResponse<T>();
		try
		{
			restResponse = raw.ToAsyncResponse<T>();
			restResponse.Request = request;
			if (restResponse.ErrorException == null)
			{
				IDeserializer handler = GetHandler(raw.ContentType);
				if (handler != null)
				{
					handler.RootElement = request.RootElement;
					handler.DateFormat = request.DateFormat;
					handler.Namespace = request.XmlNamespace;
					restResponse.Data = handler.Deserialize<T>(raw);
					return restResponse;
				}
				return restResponse;
			}
			return restResponse;
		}
		catch (Exception ex)
		{
			restResponse.ResponseStatus = ResponseStatus.Error;
			restResponse.ErrorMessage = ex.Message;
			restResponse.ErrorException = ex;
			return restResponse;
		}
	}

	/// <summary>
	/// Executes the specified request and downloads the response data
	/// </summary>
	/// <param name="request">Request to execute</param>
	/// <returns>Response data</returns>
	public byte[] DownloadData(IRestRequest request)
	{
		IRestResponse restResponse = Execute(request);
		return restResponse.RawBytes;
	}

	/// <summary>
	/// Executes the request and returns a response, authenticating if needed
	/// </summary>
	/// <param name="request">Request to be executed</param>
	/// <returns>RestResponse</returns>
	public virtual IRestResponse Execute(IRestRequest request)
	{
		string name = Enum.GetName(typeof(Method), request.Method);
		switch (request.Method)
		{
		case Method.POST:
		case Method.PUT:
		case Method.PATCH:
		case Method.MERGE:
			return Execute(request, name, DoExecuteAsPost);
		default:
			return Execute(request, name, DoExecuteAsGet);
		}
	}

	public IRestResponse ExecuteAsGet(IRestRequest request, string httpMethod)
	{
		return Execute(request, httpMethod, DoExecuteAsGet);
	}

	public IRestResponse ExecuteAsPost(IRestRequest request, string httpMethod)
	{
		request.Method = Method.POST;
		return Execute(request, httpMethod, DoExecuteAsPost);
	}

	private IRestResponse Execute(IRestRequest request, string httpMethod, Func<IHttp, string, HttpResponse> getResponse)
	{
		AuthenticateIfNeeded(this, request);
		IRestResponse restResponse = new RestResponse();
		try
		{
			IHttp http = HttpFactory.Create();
			ConfigureHttp(request, http);
			restResponse = ConvertToRestResponse(request, getResponse(http, httpMethod));
			restResponse.Request = request;
			restResponse.Request.IncreaseNumAttempts();
			return restResponse;
		}
		catch (Exception ex)
		{
			restResponse.ResponseStatus = ResponseStatus.Error;
			restResponse.ErrorMessage = ex.Message;
			restResponse.ErrorException = ex;
			return restResponse;
		}
	}

	private static HttpResponse DoExecuteAsGet(IHttp http, string method)
	{
		return http.AsGet(method);
	}

	private static HttpResponse DoExecuteAsPost(IHttp http, string method)
	{
		return http.AsPost(method);
	}

	/// <summary>
	/// Executes the specified request and deserializes the response content using the appropriate content handler
	/// </summary>
	/// <typeparam name="T">Target deserialization type</typeparam>
	/// <param name="request">Request to execute</param>
	/// <returns>RestResponse[[T]] with deserialized data in Data property</returns>
	public virtual IRestResponse<T> Execute<T>(IRestRequest request) where T : new()
	{
		return Deserialize<T>(request, Execute(request));
	}

	public IRestResponse<T> ExecuteAsGet<T>(IRestRequest request, string httpMethod) where T : new()
	{
		return Deserialize<T>(request, ExecuteAsGet(request, httpMethod));
	}

	public IRestResponse<T> ExecuteAsPost<T>(IRestRequest request, string httpMethod) where T : new()
	{
		return Deserialize<T>(request, ExecuteAsPost(request, httpMethod));
	}
}
