using System;
using System.Diagnostics;
using System.Windows.Forms;

namespace AXONclient;

internal static class Program
{
	[STAThread]
	private static void Main()
	{
		Process[] processesByName = Process.GetProcessesByName(Process.GetCurrentProcess().ProcessName);
		Process[] principalApp = Process.GetProcessesByName("AXONui");
		if (processesByName.Length > 1 || principalApp.Length != 0)
		{
			Application.Exit();
			return;
		}
		Application.EnableVisualStyles();
		Application.SetCompatibleTextRenderingDefault(defaultValue: false);
		Application.Run(new Main());
	}
}
