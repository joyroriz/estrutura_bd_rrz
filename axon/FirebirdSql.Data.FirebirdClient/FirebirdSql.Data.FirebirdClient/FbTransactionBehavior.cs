using System;

namespace FirebirdSql.Data.FirebirdClient;

[Serializable]
[Flags]
public enum FbTransactionBehavior
{
	Consistency = 1,
	Concurrency = 2,
	Shared = 4,
	Protected = 8,
	Exclusive = 0x10,
	Wait = 0x20,
	NoWait = 0x40,
	Read = 0x80,
	Write = 0x100,
	LockRead = 0x200,
	LockWrite = 0x400,
	ReadCommitted = 0x800,
	Autocommit = 0x1000,
	RecVersion = 0x2000,
	NoRecVersion = 0x4000,
	RestartRequests = 0x8000,
	NoAutoUndo = 0x10000
}
