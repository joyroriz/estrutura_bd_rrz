using System.Text.RegularExpressions;

namespace AXONlib.Helpers;

public class FormatPhoneMobileB
{
	private string ddi = "55";

	private string ddd;

	private string result = string.Empty;

	private string resultR = string.Empty;

	public FormatPhoneMobileB(string ddd)
	{
		this.ddd = ddd;
	}

	public string FormatNumber(string phoneNumber)
	{
		Regex regexObj = new Regex("[^\\d]");
		result = regexObj.Replace(phoneNumber, "").TrimStart('0');
		if (result.Length >= 8 && result.Length < 12)
		{
			switch (result.Length)
			{
			case 8:
				resultR = result.Substring(result.Length - 8, 1);
				if (resultR.Equals("9") || resultR.Equals("8") || resultR.Equals("7") || resultR.Equals("6"))
				{
					result = ddi + ddd + "9" + result;
				}
				else
				{
					result = "";
				}
				break;
			case 9:
				resultR = result.Substring(result.Length - 9, 1);
				if (resultR.Equals("9"))
				{
					result = ddi + ddd + result;
				}
				else
				{
					result = "";
				}
				break;
			case 10:
				resultR = result.Substring(result.Length - 8, 1);
				if (resultR.Equals("9") || resultR.Equals("8") || resultR.Equals("7") || resultR.Equals("6"))
				{
					result = ddi + result.Substring(0, 2) + "9" + result.Substring(2, 8);
				}
				else
				{
					result = "";
				}
				break;
			case 11:
				resultR = result.Substring(result.Length - 9, 1);
				if (resultR.Equals("9"))
				{
					result = ddi + result;
				}
				else
				{
					result = "";
				}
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
