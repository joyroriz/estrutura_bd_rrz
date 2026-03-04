using System;
using FirebirdSql.Data.Common;

namespace FirebirdSql.Data.Services;

public sealed class FbConfiguration : FbService
{
	public FbConfiguration(string connectionString = null)
		: base(connectionString)
	{
	}

	public void SetSqlDialect(int sqlDialect)
	{
		StartSpb = new ServiceParameterBuffer();
		StartSpb.Append(8);
		StartSpb.Append(106, base.Database);
		StartSpb.Append(14, sqlDialect);
		Open();
		StartTask();
		Close();
	}

	public void SetSweepInterval(int sweepInterval)
	{
		StartSpb = new ServiceParameterBuffer();
		StartSpb.Append(8);
		StartSpb.Append(106, base.Database);
		StartSpb.Append(6, sweepInterval);
		Open();
		StartTask();
		Close();
	}

	public void SetPageBuffers(int pageBuffers)
	{
		StartSpb = new ServiceParameterBuffer();
		StartSpb.Append(8);
		StartSpb.Append(106, base.Database);
		StartSpb.Append(5, pageBuffers);
		Open();
		StartTask();
		Close();
	}

	public void DatabaseShutdown(FbShutdownMode mode, int seconds)
	{
		StartSpb = new ServiceParameterBuffer();
		StartSpb.Append(8);
		StartSpb.Append(106, base.Database);
		switch (mode)
		{
		case FbShutdownMode.Forced:
			StartSpb.Append(7, seconds);
			break;
		case FbShutdownMode.DenyTransaction:
			StartSpb.Append(10, seconds);
			break;
		case FbShutdownMode.DenyConnection:
			StartSpb.Append(9, seconds);
			break;
		}
		Open();
		StartTask();
		Close();
	}

	public void DatabaseShutdown2(FbShutdownOnlineMode mode, FbShutdownType type, int seconds)
	{
		StartSpb = new ServiceParameterBuffer();
		StartSpb.Append(8);
		StartSpb.Append(106, base.Database);
		StartSpb.Append(44, FbShutdownOnlineModeToIscCode(mode));
		switch (type)
		{
		case FbShutdownType.ForceShutdown:
			StartSpb.Append(41, seconds);
			break;
		case FbShutdownType.AttachmentsShutdown:
			StartSpb.Append(42, seconds);
			break;
		case FbShutdownType.TransactionsShutdown:
			StartSpb.Append(43, seconds);
			break;
		}
		Open();
		StartTask();
		Close();
	}

	public void DatabaseOnline()
	{
		StartSpb = new ServiceParameterBuffer();
		StartSpb.Append(8);
		StartSpb.Append(106, base.Database);
		StartSpb.Append(108, 512);
		Open();
		StartTask();
		Close();
	}

	public void DatabaseOnline2(FbShutdownOnlineMode mode)
	{
		StartSpb = new ServiceParameterBuffer();
		StartSpb.Append(8);
		StartSpb.Append(106, base.Database);
		StartSpb.Append(45, FbShutdownOnlineModeToIscCode(mode));
		Open();
		StartTask();
		Close();
	}

	public void ActivateShadows()
	{
		StartSpb = new ServiceParameterBuffer();
		StartSpb.Append(8);
		StartSpb.Append(106, base.Database);
		StartSpb.Append(108, 256);
		Open();
		StartTask();
		Close();
	}

	public void SetForcedWrites(bool forcedWrites)
	{
		StartSpb = new ServiceParameterBuffer();
		StartSpb.Append(8);
		StartSpb.Append(106, base.Database);
		if (forcedWrites)
		{
			StartSpb.Append(12, (byte)38);
		}
		else
		{
			StartSpb.Append(12, (byte)37);
		}
		Open();
		StartTask();
		Close();
	}

	public void SetReserveSpace(bool reserveSpace)
	{
		StartSpb = new ServiceParameterBuffer();
		StartSpb.Append(8);
		StartSpb.Append(106, base.Database);
		if (reserveSpace)
		{
			StartSpb.Append(11, (byte)36);
		}
		else
		{
			StartSpb.Append(11, (byte)35);
		}
		Open();
		StartTask();
		Close();
	}

	public void SetAccessMode(bool readOnly)
	{
		StartSpb = new ServiceParameterBuffer();
		StartSpb.Append(8);
		StartSpb.Append(106, base.Database);
		StartSpb.Append(13, (byte)(readOnly ? 39u : 40u));
		Open();
		StartTask();
		Close();
	}

	private byte FbShutdownOnlineModeToIscCode(FbShutdownOnlineMode mode)
	{
		return mode switch
		{
			FbShutdownOnlineMode.Normal => 0, 
			FbShutdownOnlineMode.Multi => 1, 
			FbShutdownOnlineMode.Single => 2, 
			FbShutdownOnlineMode.Full => 3, 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}
}
