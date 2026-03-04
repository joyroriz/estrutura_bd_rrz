using System;
using FirebirdSql.Data.Common;
using FirebirdSql.Data.FirebirdClient;

namespace FirebirdSql.Data.Services;

public sealed class FbRestore : FbService
{
	private int? _pageSize;

	public int? PageSize
	{
		get
		{
			return _pageSize;
		}
		set
		{
			if (value.HasValue && !PageSizeHelper.IsValidPageSize(value.Value))
			{
				throw new InvalidOperationException("Invalid page size.");
			}
			_pageSize = value;
		}
	}

	public FbBackupFileCollection BackupFiles { get; }

	public bool Verbose { get; set; }

	public int? PageBuffers { get; set; }

	public bool ReadOnly { get; set; }

	public string SkipData { get; set; }

	public FbRestoreFlags Options { get; set; }

	public FbRestore(string connectionString = null)
		: base(connectionString)
	{
		BackupFiles = new FbBackupFileCollection();
	}

	public void Execute()
	{
		try
		{
			StartSpb = new ServiceParameterBuffer();
			StartSpb.Append(2);
			foreach (FbBackupFile bkpFile in BackupFiles)
			{
				StartSpb.Append(5, bkpFile.BackupFile);
			}
			StartSpb.Append(106, base.Database);
			if (Verbose)
			{
				StartSpb.Append(107);
			}
			if (PageBuffers.HasValue)
			{
				StartSpb.Append(9, PageBuffers.Value);
			}
			if (_pageSize.HasValue)
			{
				StartSpb.Append(10, _pageSize.Value);
			}
			StartSpb.Append(12, (byte)(ReadOnly ? 39u : 40u));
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
