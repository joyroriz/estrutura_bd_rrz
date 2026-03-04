using System;
using System.Collections.Generic;
using System.Text;
using FirebirdSql.Data.Client.Managed.Version10;
using FirebirdSql.Data.Common;
using FirebirdSql.Data.FirebirdClient;

namespace FirebirdSql.Data.Services;

public abstract class FbService
{
	private const string ServiceName = "service_mgr";

	private IServiceManager _svc;

	private FbConnectionString _csManager;

	internal ServiceParameterBuffer StartSpb;

	internal ServiceParameterBuffer QuerySpb;

	private string _connectionString;

	protected string Database => _csManager.Database;

	public FbServiceState State { get; private set; }

	public int QueryBufferSize { get; set; }

	public string ConnectionString
	{
		get
		{
			return _connectionString;
		}
		set
		{
			if (_svc != null && State == FbServiceState.Open)
			{
				throw new InvalidOperationException("ConnectionString cannot be modified on active service instances.");
			}
			_csManager = new FbConnectionString(value);
			if (value == null)
			{
				_connectionString = string.Empty;
			}
			else
			{
				_connectionString = value;
			}
		}
	}

	public event EventHandler<ServiceOutputEventArgs> ServiceOutput;

	protected FbService(string connectionString = null)
	{
		State = FbServiceState.Closed;
		QueryBufferSize = 8192;
		ConnectionString = connectionString;
	}

	internal ServiceParameterBuffer BuildSpb()
	{
		ServiceParameterBuffer spb = new ServiceParameterBuffer();
		spb.Append(2);
		spb.Append(2);
		GdsServiceManager gdsSvc = _svc as GdsServiceManager;
		if (gdsSvc?.AuthData != null)
		{
			spb.Append((byte)111, gdsSvc.AuthData);
		}
		else
		{
			spb.Append((byte)28, _csManager.UserID);
			spb.Append((byte)29, _csManager.Password);
		}
		spb.Append((byte)58, new byte[4] { 120, 10, 0, 0 });
		FbConnectionString csManager = _csManager;
		if (csManager != null && csManager.Role.Length != 0)
		{
			spb.Append((byte)60, _csManager.Role);
		}
		return spb;
	}

	protected void Open()
	{
		if (State != 0)
		{
			throw new InvalidOperationException("Service already Open.");
		}
		if (string.IsNullOrEmpty(_csManager.UserID))
		{
			throw new InvalidOperationException("No user name was specified.");
		}
		if (string.IsNullOrEmpty(_csManager.Password))
		{
			throw new InvalidOperationException("No user password was specified.");
		}
		try
		{
			if (_svc == null)
			{
				_svc = ClientFactory.CreateServiceManager(_csManager);
			}
			_svc.Attach(BuildSpb(), _csManager.DataSource, _csManager.Port, "service_mgr");
			State = FbServiceState.Open;
		}
		catch (Exception ex)
		{
			throw new FbException(ex.Message, ex);
		}
	}

	protected void Close()
	{
		if (State != FbServiceState.Open)
		{
			return;
		}
		try
		{
			_svc.Detach();
			_svc = null;
			State = FbServiceState.Closed;
		}
		catch (Exception ex)
		{
			throw new FbException(ex.Message, ex);
		}
	}

	protected void StartTask()
	{
		if (State == FbServiceState.Closed)
		{
			throw new InvalidOperationException("Service is Closed.");
		}
		try
		{
			_svc.Start(StartSpb);
		}
		catch (Exception ex)
		{
			throw new FbException(ex.Message, ex);
		}
	}

	protected IList<object> Query(byte[] items)
	{
		List<object> result = new List<object>();
		Query(items, delegate(bool truncated, object item)
		{
			if (item is string text)
			{
				if (!truncated)
				{
					result.Add(text);
				}
				else
				{
					string text2 = result[result.Count - 1] as string;
					result[result.Count - 1] = text2 + text;
				}
			}
			else if (item is byte[] array)
			{
				if (!truncated)
				{
					result.Add(array);
				}
				else
				{
					byte[] array2 = result[result.Count - 1] as byte[];
					int destinationIndex = array2.Length;
					Array.Resize(ref array2, array2.Length + array.Length);
					Array.Copy(array, 0, array2, destinationIndex, array.Length);
				}
			}
			else
			{
				result.Add(item);
			}
		});
		return result;
	}

	protected void Query(byte[] items, Action<bool, object> resultAction)
	{
		ProcessQuery(items, resultAction);
	}

	protected void ProcessServiceOutput()
	{
		string line;
		while ((line = GetNextLine()) != null)
		{
			OnServiceOutput(line);
		}
	}

	protected string GetNextLine()
	{
		IList<object> info = Query(new byte[1] { 62 });
		if (info.Count == 0)
		{
			return null;
		}
		return info[0] as string;
	}

	protected void OnServiceOutput(string message)
	{
		this.ServiceOutput?.Invoke(this, new ServiceOutputEventArgs(message));
	}

	private void ProcessQuery(byte[] items, Action<bool, object> queryResponseAction)
	{
		int pos = 0;
		bool truncated = false;
		int type = 0;
		byte[] buffer = QueryService(items);
		while ((type = buffer[pos++]) != 1)
		{
			switch (type)
			{
			case 2:
				buffer = QueryService(items);
				pos = 0;
				truncated = true;
				break;
			case 52:
			case 54:
			case 57:
			case 65:
			{
				int length = GetLength(buffer, 2, ref pos);
				if (length != 0)
				{
					queryResponseAction(truncated, IscHelper.VaxInteger(buffer, pos, 4));
					pos += length;
					truncated = false;
				}
				break;
			}
			case 55:
			case 56:
			case 58:
			case 59:
			case 60:
			case 61:
			case 62:
			{
				int length2 = GetLength(buffer, 2, ref pos);
				if (length2 != 0)
				{
					queryResponseAction(truncated, Encoding.UTF8.GetString(buffer, pos, length2));
					pos += length2;
					truncated = false;
				}
				break;
			}
			case 63:
			{
				int length3 = GetLength(buffer, 2, ref pos);
				if (length3 != 0)
				{
					byte[] block = new byte[length3];
					Array.Copy(buffer, pos, block, 0, length3);
					queryResponseAction(truncated, block);
					pos += length3;
					truncated = false;
				}
				break;
			}
			case 50:
				if (GetLength(buffer, 2, ref pos) != 0)
				{
					queryResponseAction(truncated, ParseDatabasesInfo(buffer, ref pos));
					truncated = false;
				}
				break;
			case 68:
				if (GetLength(buffer, 2, ref pos) != 0)
				{
					queryResponseAction(truncated, ParseUserData(buffer, ref pos));
					truncated = false;
				}
				break;
			case 53:
				if (GetLength(buffer, 2, ref pos) != 0)
				{
					queryResponseAction(truncated, ParseServerConfig(buffer, ref pos));
					truncated = false;
				}
				break;
			case 78:
			{
				int length4 = GetLength(buffer, 4, ref pos);
				queryResponseAction(truncated, length4);
				truncated = false;
				break;
			}
			case 4:
				queryResponseAction(truncated, typeof(void));
				truncated = false;
				break;
			}
		}
	}

	private byte[] QueryService(byte[] items)
	{
		bool shouldClose = false;
		if (State == FbServiceState.Closed)
		{
			Open();
			shouldClose = true;
		}
		if (QuerySpb == null)
		{
			QuerySpb = new ServiceParameterBuffer();
		}
		try
		{
			byte[] buffer = new byte[QueryBufferSize];
			_svc.Query(QuerySpb, items.Length, items, buffer.Length, buffer);
			return buffer;
		}
		finally
		{
			if (shouldClose)
			{
				Close();
			}
		}
	}

	private static FbServerConfig ParseServerConfig(byte[] buffer, ref int pos)
	{
		FbServerConfig config = new FbServerConfig();
		pos = 1;
		while (buffer[pos] != 127)
		{
			pos++;
			int key = buffer[pos - 1];
			int keyValue = IscHelper.VaxInteger(buffer, pos, 4);
			pos += 4;
			switch (key)
			{
			case 0:
				config.LockMemSize = keyValue;
				break;
			case 1:
				config.LockSemCount = keyValue;
				break;
			case 2:
				config.LockSignal = keyValue;
				break;
			case 3:
				config.EventMemorySize = keyValue;
				break;
			case 5:
				config.PrioritySwitchDelay = keyValue;
				break;
			case 7:
				config.MinMemory = keyValue;
				break;
			case 8:
				config.MaxMemory = keyValue;
				break;
			case 9:
				config.LockGrantOrder = keyValue;
				break;
			case 10:
				config.AnyLockMemory = keyValue;
				break;
			case 11:
				config.AnyLockSemaphore = keyValue;
				break;
			case 12:
				config.AnyLockSignal = keyValue;
				break;
			case 13:
				config.AnyEventMemory = keyValue;
				break;
			case 14:
				config.LockHashSlots = keyValue;
				break;
			case 15:
				config.DeadlockTimeout = keyValue;
				break;
			case 16:
				config.LockRequireSpins = keyValue;
				break;
			case 17:
				config.ConnectionTimeout = keyValue;
				break;
			case 18:
				config.DummyPacketInterval = keyValue;
				break;
			case 6:
				config.IpcMapSize = keyValue;
				break;
			case 4:
				config.DefaultDbCachePages = keyValue;
				break;
			}
		}
		pos++;
		return config;
	}

	private static FbDatabasesInfo ParseDatabasesInfo(byte[] buffer, ref int pos)
	{
		FbDatabasesInfo dbInfo = new FbDatabasesInfo();
		int type = 0;
		int length = 0;
		pos = 1;
		while ((type = buffer[pos++]) != 1)
		{
			switch (type)
			{
			case 5:
				dbInfo.ConnectionCount = IscHelper.VaxInteger(buffer, pos, 4);
				pos += 4;
				break;
			case 6:
				pos += 4;
				break;
			case 106:
				length = IscHelper.VaxInteger(buffer, pos, 2);
				pos += 2;
				dbInfo.AddDatabase(Encoding.UTF8.GetString(buffer, pos, length));
				pos += length;
				break;
			}
		}
		pos--;
		return dbInfo;
	}

	private static FbUserData[] ParseUserData(byte[] buffer, ref int pos)
	{
		List<FbUserData> users = new List<FbUserData>();
		FbUserData currentUser = null;
		int type = 0;
		int length = 0;
		while ((type = buffer[pos++]) != 1)
		{
			switch (type)
			{
			case 7:
				length = IscHelper.VaxInteger(buffer, pos, 2);
				pos += 2;
				currentUser = new FbUserData();
				currentUser.UserName = Encoding.UTF8.GetString(buffer, pos, length);
				pos += length;
				users.Add(currentUser);
				break;
			case 10:
				length = IscHelper.VaxInteger(buffer, pos, 2);
				pos += 2;
				currentUser.FirstName = Encoding.UTF8.GetString(buffer, pos, length);
				pos += length;
				break;
			case 11:
				length = IscHelper.VaxInteger(buffer, pos, 2);
				pos += 2;
				currentUser.MiddleName = Encoding.UTF8.GetString(buffer, pos, length);
				pos += length;
				break;
			case 12:
				length = IscHelper.VaxInteger(buffer, pos, 2);
				pos += 2;
				currentUser.LastName = Encoding.UTF8.GetString(buffer, pos, length);
				pos += length;
				break;
			case 5:
				currentUser.UserID = IscHelper.VaxInteger(buffer, pos, 4);
				pos += 4;
				break;
			case 6:
				currentUser.GroupID = IscHelper.VaxInteger(buffer, pos, 4);
				pos += 4;
				break;
			}
		}
		pos--;
		return users.ToArray();
	}

	private static int GetLength(byte[] buffer, int size, ref int pos)
	{
		int result = IscHelper.VaxInteger(buffer, pos, size);
		pos += size;
		return result;
	}
}
