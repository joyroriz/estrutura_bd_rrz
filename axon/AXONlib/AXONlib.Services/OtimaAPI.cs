using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using AXONlib.Helpers;
using AXONlib.Models;
using Newtonsoft.Json;

namespace AXONlib.Services;

public class OtimaAPI
{
	private Encryption encryption;

	private List<Notification> smsList;

	private List<SmsReceived> smsReceivedList;

	private HttpWebRequest httpWebRequest;

	private HttpWebResponse httpWebResponse;

	private StreamWriter streamWriter;

	private string serial;

	private string otimaUrlRest;

	private string username;

	private string password;

	public OtimaAPI(List<Notification> smsList, string serial, string otimaUrlRest, string username, string password)
	{
		encryption = new Encryption();
		this.smsList = smsList;
		this.serial = serial;
		this.otimaUrlRest = otimaUrlRest;
		this.username = username;
		this.password = encryption.Decrypt(password);
	}

	public OtimaAPI(List<SmsReceived> smsReceivedList, string serial, string otimaUrlRest, string username, string password)
	{
		encryption = new Encryption();
		this.smsReceivedList = smsReceivedList;
		this.serial = serial;
		this.otimaUrlRest = otimaUrlRest;
		this.username = username;
		this.password = encryption.Decrypt(password);
	}

	public List<Notification> SendSmsToApi()
	{
		int packCount = 900;
		int listCount = smsList.Count;
		int currentPosition = 0;
		for (int i = 0; i <= listCount / packCount; i++)
		{
			if (i > 0)
			{
				Thread.Sleep(30000);
			}
			List<Notification> list = smsList.Skip(i * packCount).Take(packCount).ToList();
			Console.WriteLine(list.Count());
			OtimaBody bodyModel = new OtimaBody();
			OtimaSendSmsMultiple sendSmsMultiModel = new OtimaSendSmsMultiple();
			List<OtimaSms> otimaSmsList = new List<OtimaSms>();
			foreach (Notification item2 in list)
			{
				OtimaSms otimaSmsModel = new OtimaSms();
				otimaSmsModel.id = serial + ":" + item2.id;
				otimaSmsModel.to = item2.phone;
				otimaSmsModel.message = item2.message;
				otimaSmsList.Add(otimaSmsModel);
			}
			sendSmsMultiModel.sendSmsRequestList = otimaSmsList;
			bodyModel.sendSmsMultiRequest = sendSmsMultiModel;
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls12;
			httpWebRequest = (HttpWebRequest)WebRequest.Create(otimaUrlRest + "/");
			httpWebRequest.Method = "POST";
			httpWebRequest.Headers["Authorization"] = "Basic " + Convert.ToBase64String(Encoding.Default.GetBytes(username + ":" + password));
			httpWebRequest.ContentType = "application/json";
			httpWebRequest.Accept = "application/json";
			string bodyModelJson = JsonConvert.SerializeObject(bodyModel);
			using (this.streamWriter = new StreamWriter(httpWebRequest.GetRequestStream()))
			{
				this.streamWriter.Write(bodyModelJson);
				this.streamWriter.Flush();
				this.streamWriter.Close();
			}
			httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
			OtimaResponse otimaResponse = new OtimaResponse();
			using (StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream()))
			{
				otimaResponse = JsonConvert.DeserializeObject<OtimaResponse>(streamReader.ReadToEnd());
			}
			foreach (OtimaSms item in otimaResponse.sendSmsMultiResponse)
			{
				smsList[currentPosition].status = AdjustResponseStatus(item.status.ToString());
				currentPosition++;
			}
		}
		return smsList;
	}

	public void ReceivedSmsToApi(string receivePreviousDays)
	{
		int days = -1;
		try
		{
			days = Convert.ToInt32(receivePreviousDays);
		}
		catch
		{
		}
		string startDate = DateTime.Now.AddDays(Convert.ToInt32(days)).ToString("yyyy-MM-dd") + "T00:00:00";
		string endDate = DateTime.Now.ToString("yyyy-MM-dd") + "T23:59:59";
		ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls12;
		httpWebRequest = (HttpWebRequest)WebRequest.Create(otimaUrlRest + "/entry/?startDate=" + startDate + "&endDate=" + endDate);
		httpWebRequest.Method = "GET";
		httpWebRequest.Headers["Authorization"] = "Basic " + Convert.ToBase64String(Encoding.Default.GetBytes(username + ":" + password));
		httpWebRequest.ContentType = "application/json";
		httpWebRequest.Accept = "application/json";
		httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
		OtimaReceivedResponse otimaReceivedResponse = new OtimaReceivedResponse();
		using (StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream()))
		{
			otimaReceivedResponse = JsonConvert.DeserializeObject<OtimaReceivedResponse>(streamReader.ReadToEnd());
		}
		foreach (OtimaSmsReceived item in otimaReceivedResponse.message)
		{
			string[] smsIdS = item.smsId.Split(':');
			if (smsIdS[0] == serial)
			{
				SmsReceived smsReceived = new SmsReceived();
				smsReceived.id = smsIdS[1];
				smsReceived.idSend = smsIdS[1];
				smsReceived.date = Convert.ToDateTime(item.dataRecebimento).ToString("yyyy.MM.dd HH:mm:ss");
				smsReceived.phone = item.smsNumero;
				smsReceived.messageSms = item.mensagemRecebida;
				smsReceivedList.Add(smsReceived);
			}
		}
	}

	private string AdjustResponseStatus(string apiResStatus)
	{
		return apiResStatus switch
		{
			"success" => "00", 
			"10" => "10", 
			"failed" => "11", 
			_ => "11", 
		};
	}
}
