using System;

namespace FirebirdSql.Data.Services;

[Flags]
public enum FbServiceTraceEvents
{
	Services = 1,
	ServiceQuery = 2,
	Errors = 4
}
