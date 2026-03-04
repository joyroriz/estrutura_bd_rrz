using System;
using System.Net;
using System.Windows.Forms;

namespace psODCIntegrador;

internal static class Program
{
	[STAThread]
	private static void Main(string[] args)
	{
		try
		{
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
		}
		catch
		{
		}
		Application.EnableVisualStyles();
		Application.SetCompatibleTextRenderingDefault(defaultValue: false);
		Application.Run(new frmIntegrador());
	}
}
