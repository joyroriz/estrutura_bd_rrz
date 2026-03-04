using System;
using System.Collections.Generic;
using AXONlib.Models;

namespace AXONlib.Helpers;

public class WhatsApp
{
	private readonly Log log;

	private readonly string btnSymbol = "$buttons";

	private readonly string wSymbol = Constant.WhatsAppSymbol;

	public WhatsApp()
	{
		log = new Log();
	}

	public WhatsAppMsg CheckMessage(string message, string symbol = null)
	{
		WhatsAppMsg whatsAppMsgModel = new WhatsAppMsg();
		try
		{
			if (string.IsNullOrEmpty(symbol))
			{
				symbol = wSymbol;
			}
			whatsAppMsgModel.isMsgWhatsApp = message.Contains(symbol);
			whatsAppMsgModel.msgWhatsApp = message.Replace(symbol, "");
			return whatsAppMsgModel;
		}
		catch (Exception ex)
		{
			whatsAppMsgModel.isMsgWhatsApp = false;
			log.RecordLog("[ERRO] Não foi possível verificar a mensagem. Detalhes: " + ex.Message);
			return whatsAppMsgModel;
		}
	}

	public List<WhatsAppAPIBody> ConvertSmsModelToWhatsModel(List<Notification> smsModelList)
	{
		List<WhatsAppAPIBody> whatsAppAPIBodyList = new List<WhatsAppAPIBody>();
		try
		{
			foreach (Notification item in smsModelList)
			{
				WhatsAppAPIBody whatsAppAPIBodyModel = new WhatsAppAPIBody();
				whatsAppAPIBodyModel.nrSeq = item.id;
				whatsAppAPIBodyModel.phone = item.phone;
				whatsAppAPIBodyModel.instance_id = item.instance;
				string smsMessage = item.message;
				string btnMessage = null;
				if (item.message.Contains(btnSymbol))
				{
					string[] array = item.message.Split(new string[1] { btnSymbol }, StringSplitOptions.None);
					smsMessage = array[0];
					btnMessage = array[1];
				}
				whatsAppAPIBodyModel.message = smsMessage;
				if (!string.IsNullOrEmpty(btnMessage))
				{
					whatsAppAPIBodyModel.buttonList = bulidButtonList(btnMessage);
				}
				whatsAppAPIBodyList.Add(whatsAppAPIBodyModel);
			}
			return whatsAppAPIBodyList;
		}
		catch (Exception ex)
		{
			whatsAppAPIBodyList = null;
			log.RecordLog("[ERRO] Não foi possível converter a lista. Detalhes: " + ex.Message);
			return whatsAppAPIBodyList;
		}
	}

	public List<WhatsAppAdiantiAPIBody> ConvertSmsModelToWhatsAdiantiModel(List<Notification> notificationModelList, string dbPath)
	{
		List<WhatsAppAdiantiAPIBody> whatsAppAdiantiAPIBodyList = new List<WhatsAppAdiantiAPIBody>();
		try
		{
			foreach (Notification item in notificationModelList)
			{
				WhatsAppAdiantiAPIBody whatsAppAdiantiAPIBodyModel = new WhatsAppAdiantiAPIBody();
				whatsAppAdiantiAPIBodyModel.notificacao_id = Convert.ToInt32(item.campaingNumber);
				whatsAppAdiantiAPIBodyModel.instance_id = item.instance;
				whatsAppAdiantiAPIBodyModel.queue_attendance_id = "";
				whatsAppAdiantiAPIBodyModel.fila_atendimento_id = "";
				whatsAppAdiantiAPIBodyModel.nrSeq = item.id;
				whatsAppAdiantiAPIBodyModel.phone = item.phone;
				whatsAppAdiantiAPIBodyModel.name = item.name;
				whatsAppAdiantiAPIBodyModel.nome = item.name;
				whatsAppAdiantiAPIBodyModel.message = null;
				WhatsAppAdiantiAPIParam paramModel = (whatsAppAdiantiAPIBodyModel.parametros = new WhatsAppAdiantiAPIParam
				{
					cliente = item.name,
					profissional = item.professionalName,
					data_agendamento = item.dtRef,
					data_vencimento = item.dtRef,
					documento = item.documentNumber,
					valor = item.value,
					especialidade = null,
					endereco = dbPath
				});
				if (!string.IsNullOrEmpty(item.dynParams))
				{
					Dictionary<string, string> dicDynParams = new Dictionary<string, string>();
					string[] array = item.dynParams.Split(',');
					for (int i = 0; i < array.Length; i++)
					{
						string[] param = array[i].Split(':');
						dicDynParams.Add(param[0], param[1]);
					}
					whatsAppAdiantiAPIBodyModel.parametros_dinamicos = dicDynParams;
				}
				whatsAppAdiantiAPIBodyList.Add(whatsAppAdiantiAPIBodyModel);
			}
			return whatsAppAdiantiAPIBodyList;
		}
		catch (Exception ex)
		{
			whatsAppAdiantiAPIBodyList = null;
			log.RecordLog("[ERRO] Não foi possível converter a lista. Detalhes: " + ex.Message);
			return whatsAppAdiantiAPIBodyList;
		}
	}

	private WhatsAppAPIButtonList bulidButtonList(string btnMessage)
	{
		List<WhatsAppAPIButtons> whatsAppAPIButtonsList = new List<WhatsAppAPIButtons>();
		WhatsAppAPIButtonList whatsAppAPIButtonList = new WhatsAppAPIButtonList();
		string[] array = btnMessage.Replace("[", "").Replace("]", "").Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			string[] arrNewButtons = array[i].Split('-');
			WhatsAppAPIButtons whatsAppAPIButtons = new WhatsAppAPIButtons();
			whatsAppAPIButtons.id = arrNewButtons[0];
			whatsAppAPIButtons.label = arrNewButtons[1];
			whatsAppAPIButtonsList.Add(whatsAppAPIButtons);
		}
		whatsAppAPIButtonList.buttons = whatsAppAPIButtonsList;
		return whatsAppAPIButtonList;
	}
}
