using System;

namespace FirebirdSql.Data.Services;

[Flags]
public enum FbValidationFlags
{
	ValidateDatabase = 1,
	SweepDatabase = 2,
	MendDatabase = 4,
	CheckDatabase = 0x10,
	IgnoreChecksum = 0x20,
	KillShadows = 0x40,
	Full = 0x80
}
