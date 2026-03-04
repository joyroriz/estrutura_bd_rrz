using System;
using System.Configuration;
using System.ServiceProcess;

namespace AXONservice;

internal static class Program
{
	public static Configuration AppConfig = ConfigurationManager.OpenExeConfiguration(AppDomain.CurrentDomain.BaseDirectory.ToString() + "\\AXONclient.exe");

	private static void Main()
	{
		ServiceBase.Run(new ServiceBase[1]
		{
			new Service()
		});
	}
}
