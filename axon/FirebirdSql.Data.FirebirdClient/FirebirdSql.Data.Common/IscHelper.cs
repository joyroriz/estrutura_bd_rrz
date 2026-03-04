using System.Collections;
using System.Globalization;
using System.Text;

namespace FirebirdSql.Data.Common;

internal static class IscHelper
{
	public static ArrayList ParseDatabaseInfo(byte[] buffer)
	{
		ArrayList info = new ArrayList();
		int pos = 0;
		int length = 0;
		int type = 0;
		while ((type = buffer[pos++]) != 1)
		{
			length = VaxInteger(buffer, pos, 2);
			pos += 2;
			switch (type)
			{
			case 21:
				info.Add(VaxInteger(buffer, pos, length));
				break;
			case 13:
				info.Add(string.Format(CultureInfo.CurrentCulture, "{0}.{1}", new object[2]
				{
					buffer[pos],
					buffer[pos + 1]
				}));
				break;
			case 4:
			{
				string dbFile = Encoding.UTF8.GetString(buffer, pos + 2, buffer[pos + 1]);
				int sitePos = pos + 2 + buffer[pos + 1];
				int siteLength = buffer[sitePos];
				string siteName = Encoding.UTF8.GetString(buffer, sitePos + 1, siteLength);
				sitePos += siteLength + 1;
				siteLength = buffer[sitePos];
				siteName = siteName + "." + Encoding.UTF8.GetString(buffer, sitePos + 1, siteLength);
				info.Add(siteName + ":" + dbFile);
				break;
			}
			case 11:
				info.Add(string.Format(CultureInfo.CurrentCulture, "{0}.{1}.{2}", new object[3]
				{
					buffer[pos],
					buffer[pos + 1],
					buffer[pos + 2]
				}));
				break;
			case 34:
				info.Add(buffer[pos] == 1);
				break;
			case 32:
				info.Add(VaxInteger(buffer, pos, length));
				break;
			case 33:
				info.Add(VaxInteger(buffer, pos, length));
				break;
			case 14:
				info.Add(VaxInteger(buffer, pos, length));
				break;
			case 12:
			case 103:
			{
				int messagePosition = pos;
				byte count = buffer[messagePosition];
				for (int i = 0; i < count; i++)
				{
					byte messageLength = buffer[messagePosition + 1];
					info.Add(Encoding.UTF8.GetString(buffer, messagePosition + 2, messageLength));
					messagePosition += 1 + messageLength;
				}
				break;
			}
			case 17:
				info.Add(VaxInteger(buffer, pos, length));
				break;
			case 52:
				info.Add(buffer[pos] == 1);
				break;
			case 18:
				info.Add(VaxInteger(buffer, pos, length));
				break;
			case 15:
				info.Add(VaxInteger(buffer, pos, length));
				break;
			case 31:
				info.Add(VaxInteger(buffer, pos, length));
				break;
			case 7:
				info.Add(VaxInteger(buffer, pos, length));
				break;
			case 8:
				info.Add(VaxInteger(buffer, pos, length));
				break;
			case 5:
				info.Add(VaxInteger(buffer, pos, length));
				break;
			case 6:
				info.Add(VaxInteger(buffer, pos, length));
				break;
			case 28:
				info.Add(VaxInteger(buffer, pos, length));
				break;
			case 27:
				info.Add(VaxInteger(buffer, pos, length));
				break;
			case 30:
				info.Add(VaxInteger(buffer, pos, length));
				break;
			case 25:
				info.Add(VaxInteger(buffer, pos, length));
				break;
			case 29:
				info.Add(VaxInteger(buffer, pos, length));
				break;
			case 24:
				info.Add(VaxInteger(buffer, pos, length));
				break;
			case 23:
				info.Add(VaxInteger(buffer, pos, length));
				break;
			case 26:
				info.Add(VaxInteger(buffer, pos, length));
				break;
			case 102:
				if (VaxInteger(buffer, pos, length) == 13)
				{
					info.Add("CLASSIC SERVER");
				}
				else
				{
					info.Add("SUPER SERVER");
				}
				break;
			case 63:
				info.Add(buffer[pos] == 1);
				break;
			case 64:
				info.Add(VaxInteger(buffer, pos, length));
				break;
			case 104:
				info.Add(VaxInteger(buffer, pos, length));
				break;
			case 105:
				info.Add(VaxInteger(buffer, pos, length));
				break;
			case 106:
				info.Add(VaxInteger(buffer, pos, length));
				break;
			case 107:
				info.Add(VaxInteger(buffer, pos, length));
				break;
			case 109:
				info.Add(VaxInteger(buffer, pos, length));
				break;
			case 53:
				info.Add(Encoding.UTF8.GetString(buffer, pos + 1, buffer[pos]));
				break;
			}
			pos += length;
		}
		return info;
	}

	public static int VaxInteger(byte[] buffer, int index, int length)
	{
		int shift;
		int newValue = (shift = 0);
		int i = index;
		while (--length >= 0)
		{
			newValue += (buffer[i++] & 0xFF) << shift;
			shift += 8;
		}
		return newValue;
	}
}
