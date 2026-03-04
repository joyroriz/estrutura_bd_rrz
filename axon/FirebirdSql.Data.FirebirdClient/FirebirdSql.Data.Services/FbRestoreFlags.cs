using System;

namespace FirebirdSql.Data.Services;

[Flags]
public enum FbRestoreFlags
{
	DeactivateIndexes = 0x100,
	NoShadow = 0x200,
	NoValidity = 0x400,
	IndividualCommit = 0x800,
	Replace = 0x1000,
	Create = 0x2000,
	UseAllSpace = 0x4000,
	MetaDataOnly = 4
}
