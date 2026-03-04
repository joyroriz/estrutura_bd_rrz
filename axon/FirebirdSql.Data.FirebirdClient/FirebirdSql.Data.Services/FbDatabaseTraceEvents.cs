using System;

namespace FirebirdSql.Data.Services;

[Flags]
public enum FbDatabaseTraceEvents
{
	Connections = 1,
	Transactions = 2,
	StatementPrepare = 4,
	StatementFree = 8,
	StatementStart = 0x10,
	StatementFinish = 0x20,
	ProcedureStart = 0x40,
	ProcedureFinish = 0x80,
	TriggerStart = 0x100,
	TriggerFinish = 0x200,
	Context = 0x400,
	PrintPlan = 0x800,
	PrintPerf = 0x1000,
	BLRRequests = 0x2000,
	PrintBLR = 0x4000,
	DYNRequests = 0x8000,
	PrintDYN = 0x10000,
	Errors = 0x20000,
	Sweep = 0x40000
}
