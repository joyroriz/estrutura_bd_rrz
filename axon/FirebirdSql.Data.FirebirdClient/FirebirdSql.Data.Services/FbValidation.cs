using System;
using FirebirdSql.Data.Common;
using FirebirdSql.Data.FirebirdClient;

namespace FirebirdSql.Data.Services;

public sealed class FbValidation : FbService
{
	public FbValidationFlags Options { get; set; }

	public FbValidation(string connectionString = null)
		: base(connectionString)
	{
	}

	public void Execute()
	{
		if (string.IsNullOrEmpty(base.Database))
		{
			throw new FbException("Validation should be used against a specific database");
		}
		try
		{
			StartSpb = new ServiceParameterBuffer();
			StartSpb.Append(3);
			StartSpb.Append(106, base.Database);
			StartSpb.Append(108, (int)Options);
			Open();
			StartTask();
			ProcessServiceOutput();
		}
		catch (Exception ex)
		{
			throw new FbException(ex.Message, ex);
		}
		finally
		{
			Close();
		}
	}
}
