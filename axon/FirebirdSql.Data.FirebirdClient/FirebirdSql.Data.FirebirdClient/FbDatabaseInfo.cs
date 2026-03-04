using System;
using System.Collections;
using System.Data;
using FirebirdSql.Data.Common;

namespace FirebirdSql.Data.FirebirdClient;

public sealed class FbDatabaseInfo
{
	private FbConnection _connection;

	public FbConnection Connection
	{
		get
		{
			return _connection;
		}
		set
		{
			_connection = value;
		}
	}

	public string IscVersion => GetString(12);

	public string ServerVersion => GetString(103);

	public string ServerClass => GetString(102);

	public int PageSize => GetInt32(14);

	public int AllocationPages => GetInt32(21);

	public string BaseLevel => GetString(13);

	public string DbId => GetString(4);

	public string Implementation => GetString(11);

	public bool NoReserve => GetBoolean(34);

	public int OdsVersion => GetInt32(32);

	public int OdsMinorVersion => GetInt32(33);

	public int MaxMemory => GetInt32(18);

	public int CurrentMemory => GetInt32(17);

	public bool ForcedWrites => GetBoolean(52);

	public int NumBuffers => GetInt32(15);

	public int SweepInterval => GetInt32(31);

	public bool ReadOnly => GetBoolean(63);

	public int Fetches => GetInt32(7);

	public int Marks => GetInt32(8);

	public int Reads => GetInt32(5);

	public int Writes => GetInt32(6);

	public int BackoutCount => GetInt32(28);

	public int DeleteCount => GetInt32(27);

	public int ExpungeCount => GetInt32(30);

	public int InsertCount => GetInt32(25);

	public int PurgeCount => GetInt32(29);

	public int ReadIdxCount => GetInt32(24);

	public int ReadSeqCount => GetInt32(23);

	public int UpdateCount => GetInt32(26);

	public int DatabaseSizeInPages => GetInt32(64);

	public int OldestTransaction => GetInt32(104);

	public int OldestActiveTransaction => GetInt32(105);

	public int OldestActiveSnapshot => GetInt32(106);

	public int NextTransaction => GetInt32(107);

	public int ActiveTransactions => GetInt32(109);

	public ArrayList ActiveUsers => GetArrayList(53);

	public FbDatabaseInfo()
	{
	}

	public FbDatabaseInfo(FbConnection connection)
	{
		_connection = connection;
	}

	private string GetString(byte item)
	{
		CheckConnection();
		IDatabase db = Connection.InnerConnection.Database;
		byte[] items = new byte[2] { item, 1 };
		return (string)db.GetDatabaseInfo(items)[0];
	}

	private int GetInt32(byte item)
	{
		CheckConnection();
		IDatabase db = Connection.InnerConnection.Database;
		byte[] items = new byte[2] { item, 1 };
		ArrayList info = db.GetDatabaseInfo(items);
		if (info.Count <= 0)
		{
			return 0;
		}
		return (int)info[0];
	}

	private bool GetBoolean(byte item)
	{
		CheckConnection();
		IDatabase db = Connection.InnerConnection.Database;
		byte[] items = new byte[2] { item, 1 };
		ArrayList info = db.GetDatabaseInfo(items);
		if (info.Count <= 0)
		{
			return false;
		}
		return (bool)info[0];
	}

	private ArrayList GetArrayList(byte item)
	{
		CheckConnection();
		IDatabase db = Connection.InnerConnection.Database;
		byte[] items = new byte[2] { item, 1 };
		return db.GetDatabaseInfo(items);
	}

	private void CheckConnection()
	{
		if (_connection == null || _connection.State == ConnectionState.Closed)
		{
			throw new InvalidOperationException("Connection must be valid and open");
		}
	}
}
