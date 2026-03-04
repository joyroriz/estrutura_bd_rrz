using System;
using System.Configuration;
using System.Diagnostics;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using AXONui.Views;

namespace AXONui;

internal static class Program
{
	public static readonly Regex regexOnlyNumbers = new Regex("[^\\d]");

	public static readonly Configuration appConfig = ConfigurationManager.OpenExeConfiguration(AppDomain.CurrentDomain.BaseDirectory.ToString() + "\\AXONclient.exe");

	public static readonly string versionName = Assembly.GetEntryAssembly().GetName().Version.ToString();

	public static readonly string versionNet = "4.5";

	public static bool closeBaseApp = false;

	[STAThread]
	private static void Main()
	{
		if (Process.GetProcessesByName(Process.GetCurrentProcess().ProcessName).Length > 1)
		{
			MessageBox.Show("O AXONclient já está em Execução. Verifique o ícone na área de notificação ao lado do relógio.");
			return;
		}
		Application.EnableVisualStyles();
		Application.SetCompatibleTextRenderingDefault(defaultValue: false);
		Application.Run(new Main());
	}
}
