using System;
using System.IO;

namespace AXONlib.Helpers;

public class Log
{
	public void RecordLog(string message)
	{
		StreamWriter writer = null;
		try
		{
			string file = AppDomain.CurrentDomain.BaseDirectory.ToString() + "\\AXONclient.log";
			if (!File.Exists(file))
			{
				using (writer = File.CreateText(file))
				{
					writer.WriteLine("Novo arquivo de log.");
				}
			}
			bool append = true;
			if (new FileInfo(file).Length > 52428800)
			{
				append = false;
			}
			string logMessage = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + " --> " + message;
			using (writer = new StreamWriter(file, append))
			{
				writer.WriteLine(logMessage);
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine("[ERRO] Não foi possível gravar o log. Detalhes: " + ex.Message);
		}
		finally
		{
			writer?.Close();
		}
	}
}
