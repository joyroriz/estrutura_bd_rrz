using System;

namespace FirebirdSql.Data.Common;

internal sealed class BlobParameterBuffer : ParameterBuffer
{
	public BlobParameterBuffer()
		: base(BitConverter.IsLittleEndian)
	{
	}
}
