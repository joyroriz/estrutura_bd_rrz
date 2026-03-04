using System;
using System.Data;
using AXONlib.Helpers;
using FirebirdSql.Data.FirebirdClient;

namespace AXONlib.Services;

public class Connection
{
	private Log log = new Log();

	private string dataSource;

	private string port;

	private string dataBase;

	private string dbUser;

	private string dbPass;

	private Encryption encryption = new Encryption();

	public Connection(string dataSource, string port, string dataBase, string dbUser, string dbPass)
	{
		this.dataSource = dataSource;
		this.port = port;
		this.dataBase = dataBase;
		this.dbUser = dbUser;
		this.dbPass = dbPass;
	}

	public FbConnection ToConnectFirebird()
	{
		FbConnection conn = new FbConnection();
		dbPass = encryption.Decrypt(dbPass);
		string strConn = "DataSource='" + dataSource + "'; Database='" + dataBase + "'; username='" + dbUser + "'; password='" + dbPass + "'";
		try
		{
			if (conn.State != ConnectionState.Open)
			{
				conn = new FbConnection(strConn);
				conn.Open();
				return conn;
			}
			return conn;
		}
		catch (Exception ex)
		{
			if (conn.State == ConnectionState.Open)
			{
				conn.Close();
				conn.Dispose();
			}
			log.RecordLog(ex.ToString());
			return conn;
		}
	}

	public void DisconnectFirebird(FbConnection conn)
	{
		try
		{
			if (conn != null && conn.State == ConnectionState.Open)
			{
				conn.Close();
				conn.Dispose();
			}
		}
		catch (Exception ex)
		{
			log.RecordLog(ex.ToString());
		}
	}
}
