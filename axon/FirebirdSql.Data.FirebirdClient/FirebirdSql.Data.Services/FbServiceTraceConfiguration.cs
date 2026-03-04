using System.Text;

namespace FirebirdSql.Data.Services;

public class FbServiceTraceConfiguration : FbTraceConfiguration
{
	public bool Enabled { get; set; }

	public FbServiceTraceEvents Events { get; set; }

	public string IncludeFilter { get; set; }

	public string ExcludeFilter { get; set; }

	public FbServiceTraceConfiguration()
	{
		Enabled = false;
	}

	public override string ToString()
	{
		StringBuilder sb = new StringBuilder();
		sb.AppendLine("<services>");
		sb.AppendFormat("enabled {0}", FbTraceConfiguration.WriteBoolValue(Enabled));
		sb.AppendLine();
		if (!string.IsNullOrEmpty(IncludeFilter))
		{
			sb.AppendFormat("include_filter {0}", FbTraceConfiguration.WriteRegEx(IncludeFilter));
			sb.AppendLine();
		}
		if (!string.IsNullOrEmpty(ExcludeFilter))
		{
			sb.AppendFormat("exclude_filter {0}", FbTraceConfiguration.WriteRegEx(ExcludeFilter));
			sb.AppendLine();
		}
		sb.AppendFormat("log_services {0}", FbTraceConfiguration.WriteBoolValue(Events.HasFlag(FbServiceTraceEvents.Services)));
		sb.AppendLine();
		sb.AppendFormat("log_service_query {0}", FbTraceConfiguration.WriteBoolValue(Events.HasFlag(FbServiceTraceEvents.ServiceQuery)));
		sb.AppendLine();
		sb.AppendFormat("log_errors {0}", FbTraceConfiguration.WriteBoolValue(Events.HasFlag(FbServiceTraceEvents.Errors)));
		sb.AppendLine();
		sb.AppendLine("</services>");
		return sb.ToString();
	}
}
