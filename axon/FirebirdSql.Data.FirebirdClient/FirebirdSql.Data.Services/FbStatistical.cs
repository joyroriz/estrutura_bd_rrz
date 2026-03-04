using System;
using FirebirdSql.Data.Common;
using FirebirdSql.Data.FirebirdClient;

namespace FirebirdSql.Data.Services;

public sealed class FbStatistical : FbService
{
	public FbStatisticalFlags Options { get; set; }

	public FbStatistical(string connectionString = null)
		: base(connectionString)
	{
	}

	public void Execute()
	{
		try
		{
			StartSpb = new ServiceParameterBuffer();
			StartSpb.Append(11);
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
