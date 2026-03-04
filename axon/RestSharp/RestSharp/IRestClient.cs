using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Cache;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using RestSharp.Authenticators;
using RestSharp.Deserializers;

namespace RestSharp;

public interface IRestClient
{
	CookieContainer CookieContainer { get; set; }

	int? MaxRedirects { get; set; }

	string UserAgent { get; set; }

	int Timeout { get; set; }

	int ReadWriteTimeout { get; set; }

	bool UseSynchronizationContext { get; set; }

	IAuthenticator Authenticator { get; set; }

	Uri BaseUrl { get; set; }

	Encoding Encoding { get; set; }

	bool PreAuthenticate { get; set; }

	IList<Parameter> DefaultParameters { get; }

	/// <summary>
	/// X509CertificateCollection to be sent with request
	/// </summary>
	X509CertificateCollection ClientCertificates { get; set; }

	IWebProxy Proxy { get; set; }

	RequestCachePolicy CachePolicy { get; set; }

	bool FollowRedirects { get; set; }

	RestRequestAsyncHandle ExecuteAsync(IRestRequest request, Action<IRestResponse, RestRequestAsyncHandle> callback);

	RestRequestAsyncHandle ExecuteAsync<T>(IRestRequest request, Action<IRestResponse<T>, RestRequestAsyncHandle> callback);

	IRestResponse Execute(IRestRequest request);

	IRestResponse<T> Execute<T>(IRestRequest request) where T : new();

	byte[] DownloadData(IRestRequest request);

	Uri BuildUri(IRestRequest request);

	/// <summary>
	/// Executes a GET-style request and callback asynchronously, authenticating if needed
	/// </summary>
	/// <param name="request">Request to be executed</param>
	/// <param name="callback">Callback function to be executed upon completion providing access to the async handle.</param>
	/// <param name="httpMethod">The HTTP method to execute</param>
	RestRequestAsyncHandle ExecuteAsyncGet(IRestRequest request, Action<IRestResponse, RestRequestAsyncHandle> callback, string httpMethod);

	/// <summary>
	/// Executes a POST-style request and callback asynchronously, authenticating if needed
	/// </summary>
	/// <param name="request">Request to be executed</param>
	/// <param name="callback">Callback function to be executed upon completion providing access to the async handle.</param>
	/// <param name="httpMethod">The HTTP method to execute</param>
	RestRequestAsyncHandle ExecuteAsyncPost(IRestRequest request, Action<IRestResponse, RestRequestAsyncHandle> callback, string httpMethod);

	/// <summary>
	/// Executes a GET-style request and callback asynchronously, authenticating if needed
	/// </summary>
	/// <typeparam name="T">Target deserialization type</typeparam>
	/// <param name="request">Request to be executed</param>
	/// <param name="callback">Callback function to be executed upon completion</param>
	/// <param name="httpMethod">The HTTP method to execute</param>
	RestRequestAsyncHandle ExecuteAsyncGet<T>(IRestRequest request, Action<IRestResponse<T>, RestRequestAsyncHandle> callback, string httpMethod);

	/// <summary>
	/// Executes a GET-style request and callback asynchronously, authenticating if needed
	/// </summary>
	/// <typeparam name="T">Target deserialization type</typeparam>
	/// <param name="request">Request to be executed</param>
	/// <param name="callback">Callback function to be executed upon completion</param>
	/// <param name="httpMethod">The HTTP method to execute</param>
	RestRequestAsyncHandle ExecuteAsyncPost<T>(IRestRequest request, Action<IRestResponse<T>, RestRequestAsyncHandle> callback, string httpMethod);

	void AddHandler(string contentType, IDeserializer deserializer);

	void RemoveHandler(string contentType);

	void ClearHandlers();

	IRestResponse ExecuteAsGet(IRestRequest request, string httpMethod);

	IRestResponse ExecuteAsPost(IRestRequest request, string httpMethod);

	IRestResponse<T> ExecuteAsGet<T>(IRestRequest request, string httpMethod) where T : new();

	IRestResponse<T> ExecuteAsPost<T>(IRestRequest request, string httpMethod) where T : new();

	/// <summary>
	/// Executes the request and callback asynchronously, authenticating if needed
	/// </summary>
	/// <typeparam name="T">Target deserialization type</typeparam>
	/// <param name="request">Request to be executed</param>
	/// <param name="token">The cancellation token</param>
	Task<IRestResponse<T>> ExecuteTaskAsync<T>(IRestRequest request, CancellationToken token);

	/// <summary>
	/// Executes the request asynchronously, authenticating if needed
	/// </summary>
	/// <typeparam name="T">Target deserialization type</typeparam>
	/// <param name="request">Request to be executed</param>
	Task<IRestResponse<T>> ExecuteTaskAsync<T>(IRestRequest request);

	/// <summary>
	/// Executes a GET-style request asynchronously, authenticating if needed
	/// </summary>
	/// <typeparam name="T">Target deserialization type</typeparam>
	/// <param name="request">Request to be executed</param>
	Task<IRestResponse<T>> ExecuteGetTaskAsync<T>(IRestRequest request);

	/// <summary>
	/// Executes a GET-style request asynchronously, authenticating if needed
	/// </summary>
	/// <typeparam name="T">Target deserialization type</typeparam>
	/// <param name="request">Request to be executed</param>
	/// <param name="token">The cancellation token</param>
	Task<IRestResponse<T>> ExecuteGetTaskAsync<T>(IRestRequest request, CancellationToken token);

	/// <summary>
	/// Executes a POST-style request asynchronously, authenticating if needed
	/// </summary>
	/// <typeparam name="T">Target deserialization type</typeparam>
	/// <param name="request">Request to be executed</param>
	Task<IRestResponse<T>> ExecutePostTaskAsync<T>(IRestRequest request);

	/// <summary>
	/// Executes a POST-style request asynchronously, authenticating if needed
	/// </summary>
	/// <typeparam name="T">Target deserialization type</typeparam>
	/// <param name="request">Request to be executed</param>
	/// <param name="token">The cancellation token</param>
	Task<IRestResponse<T>> ExecutePostTaskAsync<T>(IRestRequest request, CancellationToken token);

	/// <summary>
	/// Executes the request and callback asynchronously, authenticating if needed
	/// </summary>
	/// <param name="request">Request to be executed</param>
	/// <param name="token">The cancellation token</param>
	Task<IRestResponse> ExecuteTaskAsync(IRestRequest request, CancellationToken token);

	/// <summary>
	/// Executes the request asynchronously, authenticating if needed
	/// </summary>
	/// <param name="request">Request to be executed</param>
	Task<IRestResponse> ExecuteTaskAsync(IRestRequest request);

	/// <summary>
	/// Executes a GET-style asynchronously, authenticating if needed
	/// </summary>
	/// <param name="request">Request to be executed</param>
	Task<IRestResponse> ExecuteGetTaskAsync(IRestRequest request);

	/// <summary>
	/// Executes a GET-style asynchronously, authenticating if needed
	/// </summary>
	/// <param name="request">Request to be executed</param>
	/// <param name="token">The cancellation token</param>
	Task<IRestResponse> ExecuteGetTaskAsync(IRestRequest request, CancellationToken token);

	/// <summary>
	/// Executes a POST-style asynchronously, authenticating if needed
	/// </summary>
	/// <param name="request">Request to be executed</param>
	Task<IRestResponse> ExecutePostTaskAsync(IRestRequest request);

	/// <summary>
	/// Executes a POST-style asynchronously, authenticating if needed
	/// </summary>
	/// <param name="request">Request to be executed</param>
	/// <param name="token">The cancellation token</param>
	Task<IRestResponse> ExecutePostTaskAsync(IRestRequest request, CancellationToken token);
}
