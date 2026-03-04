namespace FirebirdSql.Data.Common;

internal struct ArrayDesc
{
	public byte DataType { get; set; }

	public short Scale { get; set; }

	public short Length { get; set; }

	public string FieldName { get; set; }

	public string RelationName { get; set; }

	public short Dimensions { get; set; }

	public short Flags { get; set; }

	public ArrayBound[] Bounds { get; set; }
}
