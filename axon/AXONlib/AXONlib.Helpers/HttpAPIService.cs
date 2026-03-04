using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using AXONlib.Models;
using Newtonsoft.Json;

namespace AXONlib.Helpers;

public class HttpAPIService
{
	private string endpoint;

	private string user;

	private string pass;

	public HttpAPIService(AppConfigModel appConfigModel)
	{
		string dPass = new Encryption().Decrypt(appConfigModel.defaultApiPass);
		endpoint = appConfigModel.defaultApiEndpoint;
		user = appConfigModel.defaultApiUser;
		pass = dPass;
	}

	public HttpResponseWrapper Request(string method, string route, List<object> dataList)
	{
		HttpResponseWrapper respWrapper = new HttpResponseWrapper();
		try
		{
			HttpWebRequest webRequest = WebRequest.CreateHttp(endpoint + route);
			string encodedAuth = Convert.ToBase64String(Encoding.GetEncoding("ISO-8859-1").GetBytes(user + ":" + pass));
			webRequest.Method = method;
			webRequest.ContentType = "application/json";
			webRequest.Headers.Add("Authorization", "Basic " + encodedAuth);
			if (dataList != null)
			{
				string json = JsonConvert.SerializeObject(dataList);
				byte[] reqBody = Encoding.UTF8.GetBytes(json);
				webRequest.ContentLength = reqBody.Length;
				using Stream reqStream = webRequest.GetRequestStream();
				reqStream.Write(reqBody, 0, reqBody.Length);
				reqStream.Close();
			}
			using WebResponse response = webRequest.GetResponse();
			Stream responseStream = response.GetResponseStream();
			respWrapper = JsonConvert.DeserializeObject<HttpResponseWrapper>(new StreamReader(responseStream).ReadToEnd());
			responseStream.Close();
			response.Close();
			return respWrapper;
		}
		catch (Exception ex)
		{
			respWrapper = new HttpResponseWrapper();
			respWrapper.method = method;
			respWrapper.result = "EXCEPTION";
			respWrapper.data = null;
			HttpErrorItem errorItem = new HttpErrorItem();
			errorItem.code = "";
			errorItem.message = ex.Message;
			List<HttpErrorItem> errorItemList = new List<HttpErrorItem>();
			errorItemList.Add(errorItem);
			respWrapper.error = errorItemList;
			return respWrapper;
		}
	}
}
