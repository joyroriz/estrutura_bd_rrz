namespace FirebirdSql.Data.Services;

public class FbBackupFile
{
	public string BackupFile { get; set; }

	public int? BackupLength { get; set; }

	public FbBackupFile(string fileName, int? fileLength = null)
	{
		BackupFile = fileName;
		BackupLength = fileLength;
	}
}
