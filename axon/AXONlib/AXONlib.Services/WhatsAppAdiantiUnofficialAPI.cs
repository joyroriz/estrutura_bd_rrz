using System;
using System.Collections.Generic;
using System.Net;
using AXONlib.Helpers;
using AXONlib.Models;
using Newtonsoft.Json;
using RestSharp;

namespace AXONlib.Services;

public class WhatsAppAdiantiUnofficialAPI
{
	private Log log;

	private string wEndpoint = "https://odontoquality.axonsoul.com/rest.php";

	private string wAuth = "Basic e18cdd10eadadbfd8464a369fd4b3d2f8f71c7f277a752aaf130a4cd78ce";

	private string wClass = "class=";

	private string wMethodText = "method=";

	private string wMethodButton = "method=";

	private string wMethodList = "method=";

	private string wMethod = "";

	private string wBetaLabel = "";

	public WhatsAppAdiantiUnofficialAPI(AppConfigModel appConfigModel)
	{
		log = new Log();
		if (appConfigModel != null)
		{
			wEndpoint = appConfigModel.notificEndpoint;
			wAuth = appConfigModel.notificAuth;
		}
	}

	private void SetSecurityProtocolType()
	{
		ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
	}

	private RestClient ConfigClient(string wClass, string wMethod, string wQuery = "")
	{
		string query = (string.IsNullOrEmpty(wQuery) ? "" : ("&" + wQuery));
		return new RestClient(wEndpoint + "?" + wClass + "&" + wMethod + query)
		{
			Timeout = 600000
		};
	}

	private RestRequest ConfigRequest(Method method)
	{
		RestRequest request = new RestRequest();
		request.Method = method;
		request.AddHeader("Accept", "application/json");
		request.AddHeader("Authorization", wAuth);
		if (method == Method.POST || method == Method.PUT)
		{
			request.AddHeader("Content-Type", "application/json");
		}
		return request;
	}

	public List<WhatsAppAdiantiAPIBody> SendWhatsMsgToApi(List<WhatsAppAdiantiAPIBody> whatsAppAdiantiAPIBodyList)
	{
		wClass += "WhatsAppRestService";
		wMethodText += "send";
		wMethodButton += "sendMessageButtons";
		wMethodList += "sendMessageList";
		int errorCount = 0;
		string errorMsg = "";
		foreach (WhatsAppAdiantiAPIBody item in whatsAppAdiantiAPIBodyList)
		{
			bool withButtons = false;
			bool withList = false;
			if (item.buttons != null)
			{
				withButtons = true;
			}
			if (item.options != null)
			{
				withList = true;
			}
			wMethod = (withButtons ? wMethodButton : (withList ? wMethodList : wMethodText));
			SetSecurityProtocolType();
			RestClient client = ConfigClient(wClass, wMethod);
			RestRequest request = ConfigRequest(Method.POST);
			try
			{
				string body = JsonConvert.SerializeObject(item, new JsonSerializerSettings
				{
					NullValueHandling = NullValueHandling.Ignore
				});
				request.AddParameter("application/json", body, ParameterType.RequestBody);
				IRestResponse response = client.Execute(request);
				if (response.StatusCode == HttpStatusCode.OK || response.StatusCode == HttpStatusCode.Created)
				{
					Console.WriteLine(response.Content);
					WhatsAppAdiantiAPIBody contentObj = JsonConvert.DeserializeObject<WhatsAppAdiantiAPIBody>(response.Content);
					item.status = contentObj.status;
					item.data = contentObj.data;
					continue;
				}
				throw new Exception(response.Content);
			}
			catch (Exception ex)
			{
				if (errorCount == 0)
				{
					errorMsg = ex.Message;
				}
				errorCount++;
			}
		}
		if (errorCount == 0)
		{
			log.RecordLog(wBetaLabel + "Os dados foram enviados com sucesso para API do WhatsApp.");
		}
		else if (errorCount > 0 && errorCount < whatsAppAdiantiAPIBodyList.Count)
		{
			log.RecordLog(wBetaLabel + "[AVISO] Os dados foram enviados com erros para API do WhatsApp. Detalhes: " + errorMsg);
		}
		else if (errorCount == whatsAppAdiantiAPIBodyList.Count)
		{
			log.RecordLog(wBetaLabel + "[ERRO] Não foi possível enviar os dados para API do WhatsApp. Detalhes: " + errorMsg);
		}
		return whatsAppAdiantiAPIBodyList;
	}
}
