using System;
using System.IO;
using System.IO.Compression;
using AXONlib.Helpers;

namespace AXONlib.Services;

public class FileService
{
	private string baseDir;

	private Log log;

	public FileService()
	{
		baseDir = AppDomain.CurrentDomain.BaseDirectory;
		log = new Log();
	}

	public bool CreateUpdateFile(string updateFile64)
	{
		bool success = false;
		string updateFileName = "AXONupdate.exe";
		string zipFilePath = baseDir + "AXONupdate.zip";
		string extractPath = baseDir + "update";
		try
		{
			if (Directory.Exists(extractPath))
			{
				Directory.Delete(extractPath, recursive: true);
			}
			File.WriteAllBytes(zipFilePath, Convert.FromBase64String(updateFile64));
			ZipFile.ExtractToDirectory(zipFilePath, extractPath);
			File.Delete(zipFilePath);
			File.Copy(extractPath + "\\" + updateFileName, baseDir + updateFileName, overwrite: true);
			success = true;
			return success;
		}
		catch (Exception ex)
		{
			log.RecordLog("[AVISO] Não foi possível atualizar o launcher (AXONclient). Detalhes: " + ex.Message);
			return success;
		}
	}
}
