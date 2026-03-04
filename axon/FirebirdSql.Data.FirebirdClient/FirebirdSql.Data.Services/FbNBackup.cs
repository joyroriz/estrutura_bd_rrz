using System;
using FirebirdSql.Data.Common;
using FirebirdSql.Data.FirebirdClient;

namespace FirebirdSql.Data.Services;

public sealed class FbNBackup : FbService
{
	private int _level;

	public int Level
	{
		get
		{
			return _level;
		}
		set
		{
			if (value < 0)
			{
				throw new ArgumentOutOfRangeException();
			}
			_level = value;
		}
	}

	public string BackupFile { get; set; }

	public bool DirectIO { get; set; }

	public FbNBackupFlags Options { get; set; }

	public FbNBackup(string connectionString = null)
		: base(connectionString)
	{
	}

	public void Execute()
	{
		try
		{
			StartSpb = new ServiceParameterBuffer();
			StartSpb.Append(20);
			StartSpb.Append(106, base.Database);
			StartSpb.Append(5, _level);
			StartSpb.Append(6, BackupFile);
			StartSpb.Append(7, DirectIO ? "ON" : "OFF");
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
