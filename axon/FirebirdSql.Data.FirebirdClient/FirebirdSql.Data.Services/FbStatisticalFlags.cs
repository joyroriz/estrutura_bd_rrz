using System;

namespace FirebirdSql.Data.Services;

[Flags]
public enum FbStatisticalFlags
{
	DataPages = 1,
	DatabaseLog = 2,
	HeaderPages = 4,
	IndexPages = 8,
	SystemTablesRelations = 0x10
}
