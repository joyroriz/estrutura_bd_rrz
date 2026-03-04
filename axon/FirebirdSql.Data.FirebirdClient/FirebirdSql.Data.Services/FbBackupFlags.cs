using System;

namespace FirebirdSql.Data.Services;

[Flags]
public enum FbBackupFlags
{
	IgnoreChecksums = 1,
	IgnoreLimbo = 2,
	MetaDataOnly = 4,
	NoGarbageCollect = 8,
	OldDescriptions = 0x10,
	NonTransportable = 0x20,
	Convert = 0x40,
	Expand = 0x80,
	NoDatabaseTriggers = 0x8000
}
