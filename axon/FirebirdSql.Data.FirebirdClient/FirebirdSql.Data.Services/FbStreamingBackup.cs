using System;
using System.IO;
using FirebirdSql.Data.Common;
using FirebirdSql.Data.FirebirdClient;

namespace FirebirdSql.Data.Services;

public sealed class FbStreamingBackup : FbService
{
	public string SkipData { get; set; }

	public FbBackupFlags Options { get; set; }

	public Stream OutputStream { get; set; }

	public FbStreamingBackup(string connectionString = null)
		: base(connectionString)
	{
	}

	public void Execute()
	{
		try
		{
			StartSpb = new ServiceParameterBuffer();
			StartSpb.Append(1);
			StartSpb.Append(106, base.Database);
			StartSpb.Append(5, "stdout");
			if (!string.IsNullOrEmpty(SkipData))
			{
				StartSpb.Append(8, SkipData);
			}
			StartSpb.Append(108, (int)Options);
			Open();
			StartTask();
			ReadOutput();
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

	private void ReadOutput()
	{
		Query(new byte[1] { 63 }, delegate(bool _, object x)
		{
			byte[] array = x as byte[];
			OutputStream.Write(array, 0, array.Length);
		});
	}
}
