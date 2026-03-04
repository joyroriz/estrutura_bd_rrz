using System;
using System.Data;
using System.Data.SQLite;

namespace psODCIntegrador;

public class SqliteHelper
{
	private string _fileSource = null;

	private SQLiteConnection sqliteConnection;

	public SqliteHelper(string fileSource)
	{
		_fileSource = fileSource;
	}

	private SQLiteConnection DbConnection()
	{
		if (string.IsNullOrWhiteSpace(_fileSource))
		{
			return null;
		}
		sqliteConnection = new SQLiteConnection("Data Source=" + _fileSource + "; Version=3;");
		sqliteConnection.Open();
		return sqliteConnection;
	}

	public void CriarBancoSQLite()
	{
		try
		{
			SQLiteConnection.CreateFile(_fileSource);
		}
		catch (Exception ex)
		{
			throw ex;
		}
	}

	public void CriarTabelaParam()
	{
		try
		{
			using SQLiteCommand sQLiteCommand = DbConnection().CreateCommand();
			sQLiteCommand.CommandText = "CREATE TABLE IF NOT EXISTS Params(id int, param TEXT)";
			sQLiteCommand.ExecuteNonQuery();
		}
		catch (Exception ex)
		{
			throw ex;
		}
	}

	public DataTable GetParam()
	{
		SQLiteDataAdapter sQLiteDataAdapter = null;
		DataTable dataTable = new DataTable();
		ConfigIntegrador configIntegrador = null;
		try
		{
			using SQLiteCommand sQLiteCommand = DbConnection().CreateCommand();
			sQLiteCommand.CommandText = "SELECT * FROM Params";
			sQLiteDataAdapter = new SQLiteDataAdapter(sQLiteCommand.CommandText, DbConnection());
			sQLiteDataAdapter.Fill(dataTable);
			return dataTable;
		}
		catch (Exception ex)
		{
			throw ex;
		}
	}

	public string GetParam(int id)
	{
		SQLiteDataAdapter sQLiteDataAdapter = null;
		DataTable dataTable = new DataTable();
		try
		{
			using SQLiteCommand sQLiteCommand = DbConnection().CreateCommand();
			sQLiteCommand.CommandText = "SELECT id, param FROM Params Where Id=" + id;
			sQLiteDataAdapter = new SQLiteDataAdapter(sQLiteCommand.CommandText, DbConnection());
			sQLiteDataAdapter.Fill(dataTable);
			if (dataTable != null && dataTable.Rows.Count > 0)
			{
				return dataTable.Rows[0][1].ToString();
			}
			return null;
		}
		catch (Exception)
		{
			return null;
		}
	}

	public void Add(int id, string param)
	{
		try
		{
			using SQLiteCommand sQLiteCommand = DbConnection().CreateCommand();
			sQLiteCommand.CommandText = "INSERT INTO Params(id, param) values (@id, @param)";
			sQLiteCommand.Parameters.AddWithValue("@id", id);
			sQLiteCommand.Parameters.AddWithValue("@param", param);
			sQLiteCommand.ExecuteNonQuery();
		}
		catch (Exception ex)
		{
			throw ex;
		}
	}

	public void Update(int id, string param)
	{
		try
		{
			using SQLiteCommand sQLiteCommand = new SQLiteCommand(DbConnection());
			sQLiteCommand.CommandText = "UPDATE Params SET param=@param WHERE id=@id";
			sQLiteCommand.Parameters.AddWithValue("@id", id);
			sQLiteCommand.Parameters.AddWithValue("@param", param);
			sQLiteCommand.ExecuteNonQuery();
		}
		catch (Exception ex)
		{
			throw ex;
		}
	}

	public void Delete(int Id)
	{
		try
		{
			using SQLiteCommand sQLiteCommand = new SQLiteCommand(DbConnection());
			sQLiteCommand.CommandText = "DELETE FROM Params Where id=@id";
			sQLiteCommand.Parameters.AddWithValue("@id", Id);
			sQLiteCommand.ExecuteNonQuery();
		}
		catch (Exception ex)
		{
			throw ex;
		}
	}
}
