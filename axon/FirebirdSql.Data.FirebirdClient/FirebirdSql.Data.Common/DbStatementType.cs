namespace FirebirdSql.Data.Common;

internal enum DbStatementType
{
	None,
	Select,
	Insert,
	Update,
	Delete,
	DDL,
	GetSegment,
	PutSegment,
	StoredProcedure,
	StartTrans,
	Commit,
	Rollback,
	SelectForUpdate,
	SetGenerator,
	SavePoint
}
