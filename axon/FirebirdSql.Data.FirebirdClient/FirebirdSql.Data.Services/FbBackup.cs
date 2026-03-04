using System;
using FirebirdSql.Data.Common;
using FirebirdSql.Data.FirebirdClient;

namespace FirebirdSql.Data.Services;

public sealed class FbBackup : FbService
{
	public FbBackupFileCollection BackupFiles { get; }

	public bool Verbose { get; set; }

	public int Factor { get; set; }

	public string SkipData { get; set; }

	public FbBackupFlags Options { get; set; }

	public FbBackup(string connectionString = null)
		: base(connectionString)
	{
		BackupFiles = new FbBackupFileCollection();
	}

	public void Execute()
	{
		try
		{
			StartSpb = new ServiceParameterBuffer();
			StartSpb.Append(1);
			StartSpb.Append(106, base.Database);
			foreach (FbBackupFile file in BackupFiles)
			{
				StartSpb.Append(5, file.BackupFile);
				if (file.BackupLength.HasValue)
				{
					StartSpb.Append(7, file.BackupLength.Value);
				}
			}
			if (Verbose)
			{
				StartSpb.Append(107);
			}
			if (Factor > 0)
			{
				StartSpb.Append(6, Factor);
			}
			if (!string.IsNullOrEmpty(SkipData))
			{
				StartSpb.Append(8, SkipData);
			}
			StartSpb.Append(108, (int)Options);
			Open();
			StartTask();
			if (Verbose)
			{
				ProcessServiceOutput();
			}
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
