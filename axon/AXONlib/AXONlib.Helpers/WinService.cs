using System;
using System.ServiceProcess;

namespace AXONlib.Helpers;

public class WinService
{
	private ServiceController sc;

	public WinService(string serviceName = "AXONservice")
	{
		sc = new ServiceController(serviceName);
	}

	public ServiceControllerStatus ServiceStatus()
	{
		return sc.Status;
	}

	public bool StopService()
	{
		bool isStopped = false;
		if (sc.Status == ServiceControllerStatus.Running)
		{
			try
			{
				sc.Stop();
				sc.WaitForStatus(ServiceControllerStatus.Stopped);
				return true;
			}
			catch (Exception)
			{
				return false;
			}
		}
		return isStopped;
	}

	public bool StartService()
	{
		bool isStarted = false;
		if (sc.Status == ServiceControllerStatus.Stopped)
		{
			try
			{
				sc.Start();
				sc.WaitForStatus(ServiceControllerStatus.Running);
				return true;
			}
			catch (Exception)
			{
				return false;
			}
		}
		return isStarted;
	}
}
