using System;
using System.Data;
using AXONlib.Helpers;
using FirebirdSql.Data.FirebirdClient;

namespace AXONlib.Services;

public class TestConn
{
	private Log log;

	private Connection conn;

	private FbCommand cmd;

	private FbDataReader dr;

	public TestConn()
	{
		log = new Log();
	}

	public string TestConnDb(string dataSource, string port, string dataBase, string dbUser, string dbPass)
	{
		string name = null;
		string result = null;
		string[] dataBaseArray = dataBase.Split(';');
		int dbCont = dataBaseArray.Length;
		for (int dbI = 0; dbI < dbCont; dbI++)
		{
			string pathDB = dataBaseArray[dbI];
			conn = new Connection(dataSource, port, pathDB, dbUser, dbPass);
			using (cmd = new FbCommand("select nome from emd101", conn.ToConnectFirebird()))
			{
				try
				{
					dr = cmd.ExecuteReader(CommandBehavior.CloseConnection);
					dr.Read();
					try
					{
						name = dr["nome"].ToString();
					}
					catch (Exception ex2)
					{
						Console.WriteLine(ex2.Message);
					}
					if (!name.Equals(null) || name.Equals(""))
					{
						result = result + "AXONclient [SUCESSO]: Banco de dados [" + dbI + "].\n";
					}
					conn.DisconnectFirebird(cmd.Connection);
					FbConnection.ClearAllPools();
				}
				catch (Exception ex)
				{
					result = result + "AXONclient [ERRO]: Banco de dados [" + dbI + "].\n";
					if (cmd != null)
					{
						conn.DisconnectFirebird(cmd.Connection);
						FbConnection.ClearAllPools();
					}
					log.RecordLog(ex.ToString());
				}
			}
		}
		return result;
	}
}
