using System;
using System.Collections.Generic;
using FirebirdSql.Data.Common;
using FirebirdSql.Data.FirebirdClient;

namespace FirebirdSql.Data.Services;

public sealed class FbNRestore : FbService
{
	public IEnumerable<string> BackupFiles { get; set; }

	public bool DirectIO { get; set; }

	public FbNRestore(string connectionString = null)
		: base(connectionString)
	{
	}

	public void Execute()
	{
		try
		{
			StartSpb = new ServiceParameterBuffer();
			StartSpb.Append(21);
			StartSpb.Append(106, base.Database);
			foreach (string file in BackupFiles)
			{
				StartSpb.Append(6, file);
			}
			StartSpb.Append(7, DirectIO ? "ON" : "OFF");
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
