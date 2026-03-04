using System;
using System.Globalization;

namespace FirebirdSql.Data.Common;

internal static class TypeEncoder
{
	public static object EncodeDecimal(decimal d, int scale, int sqltype)
	{
		long multiplier = 1L;
		if (scale < 0)
		{
			multiplier = (long)Math.Pow(10.0, scale * -1);
		}
		switch (sqltype & -2)
		{
		case 500:
			return (short)(d * (decimal)multiplier);
		case 496:
			return (int)(d * (decimal)multiplier);
		case 550:
		case 580:
			return (long)(d * (decimal)multiplier);
		default:
			return d;
		}
	}

	public static int EncodeTime(TimeSpan t)
	{
		return (int)(t.Ticks / 1000);
	}

	public static int EncodeDate(DateTime d)
	{
		GregorianCalendar gregorianCalendar = new GregorianCalendar();
		int day = gregorianCalendar.GetDayOfMonth(d);
		int month = gregorianCalendar.GetMonth(d);
		int year = gregorianCalendar.GetYear(d);
		if (month > 2)
		{
			month -= 3;
		}
		else
		{
			month += 9;
			year--;
		}
		int c = year / 100;
		int ya = year - 100 * c;
		return 146097 * c / 4 + 1461 * ya / 4 + (153 * month + 2) / 5 + day + 1721119 - 2400001;
	}

	public static byte[] EncodeBoolean(bool value)
	{
		return new byte[1] { (byte)(value ? 1u : 0u) };
	}
}
