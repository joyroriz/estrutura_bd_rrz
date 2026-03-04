using System;
using System.Globalization;

namespace FirebirdSql.Data.Common;

internal static class TypeDecoder
{
	public static decimal DecodeDecimal(object value, int scale, int sqltype)
	{
		long divisor = 1L;
		decimal returnValue = Convert.ToDecimal(value, CultureInfo.InvariantCulture);
		if (scale < 0)
		{
			divisor = (long)Math.Pow(10.0, scale * -1);
		}
		switch (sqltype & -2)
		{
		case 496:
		case 500:
		case 550:
		case 580:
			returnValue /= (decimal)divisor;
			break;
		}
		return returnValue;
	}

	public static TimeSpan DecodeTime(int sql_time)
	{
		return TimeSpan.FromTicks((long)sql_time * 1000L);
	}

	public static DateTime DecodeDate(int sql_date)
	{
		sql_date -= -678882;
		int century = (4 * sql_date - 1) / 146097;
		sql_date = 4 * sql_date - 1 - 146097 * century;
		int day = sql_date / 4;
		sql_date = (4 * day + 3) / 1461;
		day = 4 * day + 3 - 1461 * sql_date;
		day = (day + 4) / 4;
		int month = (5 * day - 3) / 153;
		day = 5 * day - 3 - 153 * month;
		day = (day + 5) / 5;
		int year = 100 * century + sql_date;
		if (month < 10)
		{
			month += 3;
		}
		else
		{
			month -= 9;
			year++;
		}
		return new DateTime(year, month, day).Date;
	}

	public static bool DecodeBoolean(byte[] value)
	{
		return value[0] != 0;
	}
}
