using System;
using System.Net;
using AXONlib.Helpers;
using AXONlib.Models;
using Newtonsoft.Json;
using RestSharp;

namespace AXONlib.Services;

public class AxonApiSyncAndNotification
{
	private readonly Log log;

	private readonly string axonEndpoint = "https://app.axonsoul.com/rest.php";

	private readonly string axonAuth = "Basic e18cdd10eadadbfd8464a369fd4b3d2f8f71c7f277a752aaf130a4cd78ce";

	public AxonApiSyncAndNotification(AppConfigModel appConfigModel)
	{
		log = new Log();
		if (appConfigModel != null)
		{
			axonEndpoint = appConfigModel.notificEndpoint;
			axonAuth = appConfigModel.notificAuth;
		}
	}

	private void SetSecurityProtocolType()
	{
		ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
	}

	private RestClient ConfigClient(string axonClass, string axonMethod, string axonQuery = "")
	{
		string query = (string.IsNullOrEmpty(axonQuery) ? "" : ("&" + axonQuery));
		return new RestClient(axonEndpoint + "?" + axonClass + "&" + axonMethod + query)
		{
			Timeout = 600000
		};
	}

	private RestRequest ConfigRequest(Method method)
	{
		RestRequest request = new RestRequest();
		request.Method = method;
		request.AddHeader("Accept", "application/json");
		request.AddHeader("Authorization", axonAuth);
		if (method == Method.POST || method == Method.PUT)
		{
			request.AddHeader("Content-Type", "application/json");
		}
		return request;
	}

	public AxonNotificationPayload GetNotifications(string systemCnpj)
	{
		AxonNotificationPayload axonPayloadModel = null;
		SetSecurityProtocolType();
		RestClient client = ConfigClient("class=NotificacaoRestService", "method=listV2", "cnpj=" + systemCnpj);
		RestRequest request = ConfigRequest(Method.GET);
		try
		{
			IRestResponse response = client.Execute(request);
			if (response.StatusCode == HttpStatusCode.OK)
			{
				Console.WriteLine(response.Content);
				axonPayloadModel = JsonConvert.DeserializeObject<AxonNotificationPayload>(response.Content);
				return axonPayloadModel;
			}
			throw new HttpStatusCodeException(response.ErrorMessage + " " + response.Content);
		}
		catch (Exception ex)
		{
			Console.WriteLine(ex.Message);
			log.RecordLog("[ERRO] Não foi possível efetuar a requisição (Axon API Sync And Notification). Detalhes: " + ex.Message);
			return axonPayloadModel;
		}
	}

	public AxonIntegrationPayloadAlt Update(AxonSync axonSyncModel)
	{
		AxonIntegrationPayloadAlt axonPayloadModel = null;
		SetSecurityProtocolType();
		RestClient client = ConfigClient("class=OdontoCompanyService", "method=atualiza");
		RestRequest request = ConfigRequest(Method.POST);
		try
		{
			string body = JsonConvert.SerializeObject(axonSyncModel);
			request.AddParameter("application/json", body, ParameterType.RequestBody);
			IRestResponse response = client.Execute(request);
			if (response.StatusCode == HttpStatusCode.OK)
			{
				Console.WriteLine(response.Content);
				axonPayloadModel = JsonConvert.DeserializeObject<AxonIntegrationPayloadAlt>(response.Content);
				return axonPayloadModel;
			}
			throw new HttpStatusCodeException(response.ErrorMessage + " " + response.Content);
		}
		catch (Exception ex)
		{
			Console.WriteLine(ex.Message);
			log.RecordLog("[ERRO] Não foi possível efetuar a requisição (Axon API Sync And Notification). Detalhes: " + ex.Message);
			return axonPayloadModel;
		}
	}

	public AxonPayloadList<InputQuery> GetSyncByCNPJ(string systemCnpj)
	{
		AxonPayloadList<InputQuery> axonPayloadModel = null;
		SetSecurityProtocolType();
		RestClient client = ConfigClient("class=SincronizacaoOdcRestService", "method=getSincronizacoesByCNPJ", "cnpj=" + systemCnpj);
		RestRequest request = ConfigRequest(Method.GET);
		try
		{
			IRestResponse response = client.Execute(request);
			if (response.StatusCode == HttpStatusCode.OK)
			{
				Console.WriteLine(response.Content);
				axonPayloadModel = JsonConvert.DeserializeObject<AxonPayloadList<InputQuery>>(response.Content);
				return axonPayloadModel;
			}
			throw new HttpStatusCodeException(response.ErrorMessage + " " + response.Content);
		}
		catch (Exception ex)
		{
			Console.WriteLine(ex.Message);
			log.RecordLog("[ERRO] Não foi possível efetuar a requisição (SincronizacaoOdcRestService). Detalhes: " + ex.Message);
			return axonPayloadModel;
		}
	}

	public AxonPayload<bool> DoneSync(InputQueryIds inputQueryIdsModel)
	{
		AxonPayload<bool> axonPayloadModel = null;
		SetSecurityProtocolType();
		RestClient client = ConfigClient("class=SincronizacaoOdcRestService", "method=concluirSincronizacoes");
		RestRequest request = ConfigRequest(Method.POST);
		try
		{
			string body = JsonConvert.SerializeObject(inputQueryIdsModel);
			request.AddParameter("application/json", body, ParameterType.RequestBody);
			IRestResponse response = client.Execute(request);
			if (response.StatusCode == HttpStatusCode.OK)
			{
				Console.WriteLine(response.Content);
				axonPayloadModel = JsonConvert.DeserializeObject<AxonPayload<bool>>(response.Content);
				return axonPayloadModel;
			}
			throw new HttpStatusCodeException(response.ErrorMessage + " " + response.Content);
		}
		catch (Exception ex)
		{
			Console.WriteLine(ex.Message);
			log.RecordLog("[ERRO] Não foi possível efetuar a requisição (SincronizacaoOdcRestService). Detalhes: " + ex.Message);
			return axonPayloadModel;
		}
	}
}
