using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Dynamic;

namespace AXONlib.Helpers;

public class CommonHelper
{
	public ExpandoObject drToDynamic(DbDataReader dr)
	{
		int maxLength = Constant.DbFileldMaxLength;
		dynamic dynData = new ExpandoObject();
		for (int i = 0; i < dr.FieldCount; i++)
		{
			object drValue = dr.GetValue(i);
			string strValue = drValue.ToString();
			if (strValue.Length > maxLength)
			{
				strValue = strValue.Substring(0, maxLength - 1);
			}
			if (drValue.GetType() == typeof(DateTime))
			{
				strValue = ((DateTime)drValue).ToString("yyyy-MM-dd HH:mm:ss");
			}
			if (drValue.GetType() == typeof(decimal) || drValue.GetType() == typeof(double) || drValue.GetType() == typeof(float))
			{
				strValue = strValue.Replace(',', '.');
			}
			string field = dr.GetName(i).ToLower();
			string value = strValue;
			((IDictionary<string, object>)dynData).Add(field, value);
		}
		return dynData;
	}

	public string checkAndGetChannelText(string eSms, string eWhatsApp)
	{
		string active = ActiveAndInactive.A.ToString();
		string channel = MsgChannel.SMS.ToString();
		if (eSms.Equals(active))
		{
			channel = MsgChannel.SMS.ToString();
		}
		if (eWhatsApp.Equals(active))
		{
			channel = MsgChannel.WHATSAPP.ToString();
		}
		return channel;
	}

	public string messQuery(string query)
	{
		char symbol = '*';
		return query.ToUpper().Replace('A', symbol).Replace('E', symbol)
			.Replace('I', symbol)
			.Replace('O', symbol)
			.Replace('U', symbol);
	}
}
