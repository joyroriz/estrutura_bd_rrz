using System;
using System.Text;

namespace FirebirdSql.Data.Services;

public class FbDatabaseTraceConfiguration : FbTraceConfiguration
{
	public string DatabaseName { get; set; }

	public bool Enabled { get; set; }

	public FbDatabaseTraceEvents Events { get; set; }

	public int ConnectionID { get; set; }

	public TimeSpan TimeThreshold { get; set; }

	public int MaxSQLLength { get; set; }

	public int MaxBLRLength { get; set; }

	public int MaxDYNLength { get; set; }

	public int MaxArgumentLength { get; set; }

	public int MaxArgumentsCount { get; set; }

	public string IncludeFilter { get; set; }

	public string ExcludeFilter { get; set; }

	public FbDatabaseTraceConfiguration()
	{
		Enabled = false;
		ConnectionID = 0;
		TimeThreshold = TimeSpan.FromMilliseconds(100.0);
		MaxSQLLength = 300;
		MaxBLRLength = 500;
		MaxDYNLength = 500;
		MaxArgumentLength = 80;
		MaxArgumentsCount = 30;
	}

	public override string ToString()
	{
		StringBuilder sb = new StringBuilder();
		sb.Append("<database");
		sb.Append((!string.IsNullOrEmpty(DatabaseName)) ? (" " + FbTraceConfiguration.WriteString(DatabaseName)) : string.Empty);
		sb.AppendLine(">");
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
		sb.AppendFormat("log_connections {0}", FbTraceConfiguration.WriteBoolValue(Events.HasFlag(FbDatabaseTraceEvents.Connections)));
		sb.AppendLine();
		sb.AppendFormat("connection_id {0}", FbTraceConfiguration.WriteNumber(ConnectionID));
		sb.AppendLine();
		sb.AppendFormat("log_transactions {0}", FbTraceConfiguration.WriteBoolValue(Events.HasFlag(FbDatabaseTraceEvents.Transactions)));
		sb.AppendLine();
		sb.AppendFormat("log_statement_prepare {0}", FbTraceConfiguration.WriteBoolValue(Events.HasFlag(FbDatabaseTraceEvents.StatementPrepare)));
		sb.AppendLine();
		sb.AppendFormat("log_statement_free {0}", FbTraceConfiguration.WriteBoolValue(Events.HasFlag(FbDatabaseTraceEvents.StatementFree)));
		sb.AppendLine();
		sb.AppendFormat("log_statement_start {0}", FbTraceConfiguration.WriteBoolValue(Events.HasFlag(FbDatabaseTraceEvents.StatementStart)));
		sb.AppendLine();
		sb.AppendFormat("log_statement_finish {0}", FbTraceConfiguration.WriteBoolValue(Events.HasFlag(FbDatabaseTraceEvents.StatementFinish)));
		sb.AppendLine();
		sb.AppendFormat("log_procedure_start {0}", FbTraceConfiguration.WriteBoolValue(Events.HasFlag(FbDatabaseTraceEvents.ProcedureStart)));
		sb.AppendLine();
		sb.AppendFormat("log_procedure_finish {0}", FbTraceConfiguration.WriteBoolValue(Events.HasFlag(FbDatabaseTraceEvents.ProcedureFinish)));
		sb.AppendLine();
		sb.AppendFormat("log_trigger_start {0}", FbTraceConfiguration.WriteBoolValue(Events.HasFlag(FbDatabaseTraceEvents.TriggerStart)));
		sb.AppendLine();
		sb.AppendFormat("log_trigger_finish {0}", FbTraceConfiguration.WriteBoolValue(Events.HasFlag(FbDatabaseTraceEvents.TriggerFinish)));
		sb.AppendLine();
		sb.AppendFormat("log_context {0}", FbTraceConfiguration.WriteBoolValue(Events.HasFlag(FbDatabaseTraceEvents.Context)));
		sb.AppendLine();
		sb.AppendFormat("log_errors {0}", FbTraceConfiguration.WriteBoolValue(Events.HasFlag(FbDatabaseTraceEvents.Errors)));
		sb.AppendLine();
		sb.AppendFormat("log_sweep {0}", FbTraceConfiguration.WriteBoolValue(Events.HasFlag(FbDatabaseTraceEvents.Sweep)));
		sb.AppendLine();
		sb.AppendFormat("print_plan {0}", FbTraceConfiguration.WriteBoolValue(Events.HasFlag(FbDatabaseTraceEvents.PrintPlan)));
		sb.AppendLine();
		sb.AppendFormat("print_perf {0}", FbTraceConfiguration.WriteBoolValue(Events.HasFlag(FbDatabaseTraceEvents.PrintPerf)));
		sb.AppendLine();
		sb.AppendFormat("log_blr_requests {0}", FbTraceConfiguration.WriteBoolValue(Events.HasFlag(FbDatabaseTraceEvents.BLRRequests)));
		sb.AppendLine();
		sb.AppendFormat("print_blr {0}", FbTraceConfiguration.WriteBoolValue(Events.HasFlag(FbDatabaseTraceEvents.PrintBLR)));
		sb.AppendLine();
		sb.AppendFormat("log_dyn_requests {0}", FbTraceConfiguration.WriteBoolValue(Events.HasFlag(FbDatabaseTraceEvents.DYNRequests)));
		sb.AppendLine();
		sb.AppendFormat("print_dyn {0}", FbTraceConfiguration.WriteBoolValue(Events.HasFlag(FbDatabaseTraceEvents.PrintDYN)));
		sb.AppendLine();
		sb.AppendFormat("time_threshold {0}", FbTraceConfiguration.WriteNumber((int)TimeThreshold.TotalMilliseconds));
		sb.AppendLine();
		sb.AppendFormat("max_sql_length {0}", FbTraceConfiguration.WriteNumber(MaxSQLLength));
		sb.AppendLine();
		sb.AppendFormat("max_blr_length {0}", FbTraceConfiguration.WriteNumber(MaxBLRLength));
		sb.AppendLine();
		sb.AppendFormat("max_dyn_length {0}", FbTraceConfiguration.WriteNumber(MaxDYNLength));
		sb.AppendLine();
		sb.AppendFormat("max_arg_length {0}", FbTraceConfiguration.WriteNumber(MaxArgumentLength));
		sb.AppendLine();
		sb.AppendFormat("max_arg_count {0}", FbTraceConfiguration.WriteNumber(MaxArgumentsCount));
		sb.AppendLine();
		sb.AppendLine("</database>");
		return sb.ToString();
	}
}
