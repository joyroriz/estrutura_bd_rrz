using System;
using System.Diagnostics;

namespace AXONlib.Helpers;

public class AppVersion
{
	public string GetAppVersion(string folder = null)
	{
		try
		{
			if (string.IsNullOrEmpty(folder))
			{
				folder = AppDomain.CurrentDomain.BaseDirectory.ToString();
			}
			string fileName = folder + "\\AXONclient.exe";
			string fileUi = folder + "\\AXONui.exe";
			string fileService = folder + "\\AXONservice.exe";
			string fileLib = folder + "\\AXONlib.dll";
			string clientVersion = FileVersionInfo.GetVersionInfo(fileName).FileVersion;
			string uiVersion = FileVersionInfo.GetVersionInfo(fileUi).FileVersion;
			string serviceVersion = FileVersionInfo.GetVersionInfo(fileService).FileVersion;
			string libVersion = FileVersionInfo.GetVersionInfo(fileLib).FileVersion;
			return "Client-" + clientVersion + ", UI-" + uiVersion + ", Service-" + serviceVersion + ", Lib-" + libVersion;
		}
		catch (Exception ex)
		{
			Console.WriteLine("[ERRO] Não foi possível obter a versão dos arquivos. Detalhes: " + ex.Message);
			return null;
		}
	}
}
