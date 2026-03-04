using System;
using FirebirdSql.Data.Common;
using FirebirdSql.Data.FirebirdClient;

namespace FirebirdSql.Data.Services;

public sealed class FbTrace : FbService
{
	public FbDatabaseTraceConfigurationCollection DatabasesConfigurations { get; private set; }

	public FbServiceTraceConfiguration ServiceConfiguration { get; set; }

	public FbTrace(string connectionString = null)
		: base(connectionString)
	{
		DatabasesConfigurations = new FbDatabaseTraceConfigurationCollection();
	}

	public void Start(string sessionName)
	{
		try
		{
			string config = DatabasesConfigurations.ToString() + ((ServiceConfiguration != null) ? ServiceConfiguration.ToString() : string.Empty);
			StartSpb = new ServiceParameterBuffer();
			StartSpb.Append(22);
			if (!string.IsNullOrEmpty(sessionName))
			{
				StartSpb.Append(2, sessionName);
			}
			StartSpb.Append(3, config);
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

	public void Stop(int sessionID)
	{
		DoSimpleAction(23, sessionID);
	}

	public void Suspend(int sessionID)
	{
		DoSimpleAction(24, sessionID);
	}

	public void Resume(int sessionID)
	{
		DoSimpleAction(25, sessionID);
	}

	public void List()
	{
		DoSimpleAction(26);
	}

	private void DoSimpleAction(int action, int? sessionID = null)
	{
		try
		{
			StartSpb = new ServiceParameterBuffer();
			StartSpb.Append(action);
			if (sessionID.HasValue)
			{
				StartSpb.Append(1, sessionID.Value);
			}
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
