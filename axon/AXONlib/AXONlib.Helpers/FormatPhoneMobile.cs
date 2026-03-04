using System.Text.RegularExpressions;

namespace AXONlib.Helpers;

public class FormatPhoneMobile
{
	private string ddd;

	private string result = string.Empty;

	private string resultR = string.Empty;

	public FormatPhoneMobile(string ddd)
	{
		this.ddd = ddd;
	}

	public string FormatNumber(string phoneNumber)
	{
		Regex regexObj = new Regex("[^\\d]");
		result = regexObj.Replace(phoneNumber, "");
		if (result.Length >= 8)
		{
			resultR = result.Substring(result.Length - 8, 1);
		}
		if (result.Length >= 8 && (resultR.Equals("9") || resultR.Equals("8") || resultR.Equals("7") || resultR.Equals("6") || resultR.Equals("5")))
		{
			switch (result.Length)
			{
			case 8:
				result = ddd + "9" + result;
				break;
			case 9:
				result = ddd + result;
				break;
			case 10:
				result = result.Substring(0, 2) + "9" + result.Substring(result.Length - 8, 8);
				break;
			}
		}
		else
		{
			result = "";
		}
		return result;
	}
}
