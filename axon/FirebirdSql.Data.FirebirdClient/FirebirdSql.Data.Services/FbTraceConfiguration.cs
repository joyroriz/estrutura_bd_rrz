namespace FirebirdSql.Data.Services;

public abstract class FbTraceConfiguration
{
	protected static string WriteBoolValue(bool b)
	{
		if (!b)
		{
			return "false";
		}
		return "true";
	}

	protected static string WriteString(string s)
	{
		return $"'{s}'";
	}

	protected static string WriteNumber(int i)
	{
		return i.ToString();
	}

	protected static string WriteRegEx(string re)
	{
		return WriteString(re.Replace("\\", "\\\\").Replace("'", "\\'"));
	}
}
