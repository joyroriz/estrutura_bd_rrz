using System;
using System.Net;
using AXONlib.Helpers;
using AXONlib.Models;
using Newtonsoft.Json;
using RestSharp;

namespace AXONlib.Services;

public class AxonApiIntegration
{
	private readonly Log log;

	private readonly string axonEndpoint = "https://manager.axonsoul.com/rest.php";

	private readonly string axonAuth = "Basic c487654508a85f9a0d2023f393e617a0ab0f881e8adee37c98f49ea258cc";

	public AxonApiIntegration(AppConfigModel appConfigModel)
	{
		log = new Log();
		if (appConfigModel != null)
		{
			axonEndpoint = appConfigModel.intEndpoint;
			axonAuth = appConfigModel.intAuth;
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

	public AxonIntegrationPayload GetInteractions(string systemCnpj)
	{
		AxonIntegrationPayload axonPayloadModel = null;
		SetSecurityProtocolType();
		RestClient client = ConfigClient("class=IntegracaoService", "method=getIntegracoes", "cnpj=" + systemCnpj);
		RestRequest request = ConfigRequest(Method.GET);
		try
		{
			IRestResponse response = client.Execute(request);
			if (response.StatusCode == HttpStatusCode.OK)
			{
				Console.WriteLine(response.Content);
				axonPayloadModel = JsonConvert.DeserializeObject<AxonIntegrationPayload>(response.Content);
				return axonPayloadModel;
			}
			throw new HttpStatusCodeException(response.ErrorMessage + " " + response.Content);
		}
		catch (Exception ex)
		{
			Console.WriteLine(ex.Message);
			log.RecordLog("[ERRO] Não foi possível efetuar a requisição (Axon API Integração). Detalhes: " + ex.Message);
			return axonPayloadModel;
		}
	}

	public AxonIntegrationPayloadAlt SetIamAlive(string systemCnpj)
	{
		AxonIntegrationPayloadAlt axonPayloadModel = null;
		SetSecurityProtocolType();
		RestClient client = ConfigClient("class=DesktopAppRestService", "method=estouViva", "cnpj=" + systemCnpj);
		RestRequest request = ConfigRequest(Method.GET);
		try
		{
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
			log.RecordLog("[ERRO] Não foi possível efetuar a requisição (Axon API Estou Viva). Detalhes: " + ex.Message);
			return axonPayloadModel;
		}
	}

	public AxonIntegrationPayloadUpdate CheckUpdate(string systemCnpj)
	{
		AxonIntegrationPayloadUpdate axonPayloadModel = null;
		SetSecurityProtocolType();
		RestClient client = ConfigClient("class=DesktopAppRestService", "method=verificaAtualizacao", "cnpj=" + systemCnpj);
		RestRequest request = ConfigRequest(Method.GET);
		try
		{
			IRestResponse response = client.Execute(request);
			if (response.StatusCode == HttpStatusCode.OK)
			{
				Console.WriteLine(response.Content);
				axonPayloadModel = JsonConvert.DeserializeObject<AxonIntegrationPayloadUpdate>(response.Content);
				return axonPayloadModel;
			}
			throw new HttpStatusCodeException(response.ErrorMessage + " " + response.Content);
		}
		catch (Exception ex)
		{
			Console.WriteLine(ex.Message);
			log.RecordLog("[ERRO] Não foi possível efetuar a requisição (Axon API Verifica Atualização). Detalhes: " + ex.Message);
			return axonPayloadModel;
		}
	}

	public AxonIntegrationPayloadUpdate SetUpdateDate(string systemCnpj)
	{
		AxonIntegrationPayloadUpdate axonPayloadModel = null;
		SetSecurityProtocolType();
		RestClient client = ConfigClient("class=DesktopAppRestService", "method=atualizar", "cnpj=" + systemCnpj);
		RestRequest request = ConfigRequest(Method.GET);
		try
		{
			IRestResponse response = client.Execute(request);
			if (response.StatusCode == HttpStatusCode.OK)
			{
				Console.WriteLine(response.Content);
				axonPayloadModel = JsonConvert.DeserializeObject<AxonIntegrationPayloadUpdate>(response.Content);
				return axonPayloadModel;
			}
			throw new HttpStatusCodeException(response.ErrorMessage + " " + response.Content);
		}
		catch (Exception ex)
		{
			Console.WriteLine(ex.Message);
			log.RecordLog("[ERRO] Não foi possível efetuar a requisição (Axon API Gravar Data da Atualização). Detalhes: " + ex.Message);
			return axonPayloadModel;
		}
	}
}
