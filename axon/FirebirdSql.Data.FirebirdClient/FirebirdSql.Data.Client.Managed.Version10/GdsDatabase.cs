using System;
using System.Collections;
using System.IO;
using System.Net;
using System.Text;
using System.Threading;
using FirebirdSql.Data.Common;

namespace FirebirdSql.Data.Client.Managed.Version10;

internal class GdsDatabase : IDatabase, IDisposable
{
	private const int DatabaseObjectId = 0;

	private const int PartnerIdentification = 0;

	private const int AddressOfAstRoutine = 0;

	private const int ArgumentToAstRoutine = 0;

	internal const int Incarnation = 0;

	protected WarningMessageCallback _warningMessage;

	private GdsConnection _connection;

	private GdsEventManager _eventManager;

	private Charset _charset;

	protected int _handle;

	private int _transactionCount;

	protected string _serverVersion;

	private short _packetSize;

	private short _dialect;

	private int _eventsId;

	private bool _disposed;

	private XdrStream _xdrStream;

	public WarningMessageCallback WarningMessage
	{
		get
		{
			return _warningMessage;
		}
		set
		{
			_warningMessage = value;
		}
	}

	public int Handle
	{
		get
		{
			return _handle;
		}
		protected set
		{
			_handle = value;
		}
	}

	public int TransactionCount
	{
		get
		{
			return _transactionCount;
		}
		set
		{
			_transactionCount = value;
		}
	}

	public string ServerVersion
	{
		get
		{
			return _serverVersion;
		}
		protected set
		{
			_serverVersion = value;
		}
	}

	public Charset Charset
	{
		get
		{
			return _charset;
		}
		set
		{
			_charset = value;
		}
	}

	public short PacketSize
	{
		get
		{
			return _packetSize;
		}
		set
		{
			_packetSize = value;
		}
	}

	public short Dialect
	{
		get
		{
			return _dialect;
		}
		set
		{
			_dialect = value;
		}
	}

	public bool HasRemoteEventSupport => true;

	public XdrStream XdrStream => _xdrStream;

	public string Password => _connection.Password;

	public byte[] AuthData => _connection.AuthData;

	public GdsDatabase(GdsConnection connection)
	{
		_connection = connection;
		_charset = Charset.DefaultCharset;
		_dialect = 3;
		_packetSize = 8192;
		_xdrStream = _connection.CreateXdrStream();
	}

	public void Dispose()
	{
		if (!_disposed)
		{
			_disposed = true;
			Detach();
			_connection = null;
			_charset = null;
			_eventManager = null;
			_serverVersion = null;
			_dialect = 0;
			_eventsId = 0;
			_handle = 0;
			_packetSize = 0;
			_warningMessage = null;
			_transactionCount = 0;
		}
	}

	public virtual void Attach(DatabaseParameterBuffer dpb, string dataSource, int port, string database)
	{
		try
		{
			SendAttachToBuffer(dpb, database);
			XdrStream.Flush();
			ProcessAttachResponse(ReadGenericResponse());
		}
		catch (IscException)
		{
			SafelyDetach();
			throw;
		}
		catch (IOException ex)
		{
			SafelyDetach();
			throw IscException.ForErrorCode(335544727, ex);
		}
		AfterAttachActions();
	}

	protected virtual void SendAttachToBuffer(DatabaseParameterBuffer dpb, string database)
	{
		XdrStream.Write(19);
		XdrStream.Write(0);
		if (!string.IsNullOrEmpty(Password))
		{
			dpb.Append(29, Password);
		}
		XdrStream.WriteBuffer(Encoding.UTF8.GetBytes(database));
		XdrStream.WriteBuffer(dpb.ToArray());
	}

	protected virtual void ProcessAttachResponse(GenericResponse response)
	{
		_handle = response.ObjectHandle;
	}

	protected void AfterAttachActions()
	{
		_serverVersion = GetServerVersion();
	}

	public virtual void AttachWithTrustedAuth(DatabaseParameterBuffer dpb, string dataSource, int port, string database)
	{
		throw new NotSupportedException("Trusted Auth isn't supported on < FB2.1.");
	}

	public virtual void Detach()
	{
		if (TransactionCount > 0)
		{
			throw IscException.ForErrorCodeIntParam(335544357, TransactionCount);
		}
		try
		{
			if (_handle != 0)
			{
				XdrStream.Write(21);
				XdrStream.Write(_handle);
			}
			XdrStream.Write(6);
			XdrStream.Flush();
			CloseEventManager();
			CloseConnection();
			_xdrStream?.Dispose();
			_transactionCount = 0;
			_handle = 0;
			_dialect = 0;
			_packetSize = 0;
			_xdrStream = null;
			_charset = null;
			_connection = null;
			_serverVersion = null;
		}
		catch (IOException ex)
		{
			try
			{
				CloseConnection();
			}
			catch (IOException ex2)
			{
				throw IscException.ForErrorCode(335544721, ex2);
			}
			throw IscException.ForErrorCode(335544721, ex);
		}
	}

	protected void SafelyDetach()
	{
		try
		{
			Detach();
		}
		catch
		{
		}
	}

	public virtual void CreateDatabase(DatabaseParameterBuffer dpb, string dataSource, int port, string database)
	{
		try
		{
			SendCreateToBuffer(dpb, database);
			XdrStream.Flush();
			try
			{
				ProcessCreateResponse(ReadGenericResponse());
				Detach();
			}
			catch (IscException)
			{
				try
				{
					CloseConnection();
				}
				catch
				{
				}
				throw;
			}
		}
		catch (IOException ex)
		{
			throw IscException.ForErrorCode(335544727, ex);
		}
	}

	protected virtual void SendCreateToBuffer(DatabaseParameterBuffer dpb, string database)
	{
		XdrStream.Write(20);
		XdrStream.Write(0);
		if (!string.IsNullOrEmpty(Password))
		{
			dpb.Append(29, Password);
		}
		XdrStream.WriteBuffer(Encoding.UTF8.GetBytes(database));
		XdrStream.WriteBuffer(dpb.ToArray());
	}

	protected void ProcessCreateResponse(GenericResponse response)
	{
		_handle = response.ObjectHandle;
	}

	public virtual void DropDatabase()
	{
		try
		{
			XdrStream.Write(81);
			XdrStream.Write(_handle);
			XdrStream.Flush();
			ReadResponse();
			_handle = 0;
		}
		catch (IOException ex)
		{
			throw IscException.ForErrorCode(335544721, ex);
		}
		finally
		{
			try
			{
				CloseConnection();
			}
			catch
			{
			}
		}
	}

	public virtual void ConnectionRequest(out int auxHandle, out string ipAddress, out int portNumber)
	{
		try
		{
			XdrStream.Write(53);
			XdrStream.Write(1);
			XdrStream.Write(_handle);
			XdrStream.Write(0);
			XdrStream.Flush();
			ReadOperation();
			auxHandle = XdrStream.ReadInt32();
			XdrStream.ReadBytes(8);
			int respLen = XdrStream.ReadInt32();
			respLen += respLen % 4;
			XdrStream.ReadBytes(2);
			respLen -= 2;
			byte[] buffer = XdrStream.ReadBytes(2);
			portNumber = (ushort)IPAddress.NetworkToHostOrder(BitConverter.ToInt16(buffer, 0));
			respLen -= 2;
			buffer = XdrStream.ReadBytes(4);
			ipAddress = _connection.IPAddress.ToString();
			respLen -= 4;
			XdrStream.ReadBytes(respLen);
			XdrStream.ReadStatusVector();
		}
		catch (IOException ex)
		{
			throw IscException.ForErrorCode(335544726, ex);
		}
	}

	public void CloseConnection()
	{
		_connection.Disconnect();
	}

	public void CloseEventManager()
	{
		if (_eventManager != null)
		{
			_eventManager.Close();
			_eventManager = null;
		}
	}

	public RemoteEvent CreateEvent()
	{
		return new RemoteEvent(this);
	}

	public void QueueEvents(RemoteEvent events)
	{
		if (_eventManager == null)
		{
			ConnectionRequest(out var auxHandle, out var ipAddress, out var portNumber);
			_eventManager = new GdsEventManager(auxHandle, ipAddress, portNumber);
		}
		try
		{
			events.LocalId = Interlocked.Increment(ref _eventsId);
			_eventManager.QueueEvents(events);
			EventParameterBuffer epb = events.ToEpb();
			XdrStream.Write(48);
			XdrStream.Write(_handle);
			XdrStream.WriteBuffer(epb.ToArray());
			XdrStream.Write(0);
			XdrStream.Write(0);
			XdrStream.Write(events.LocalId);
			XdrStream.Flush();
			GenericResponse response = (GenericResponse)ReadResponse();
			events.RemoteId = response.ObjectHandle;
		}
		catch (IOException ex)
		{
			throw IscException.ForErrorCode(335544726, ex);
		}
	}

	public void CancelEvents(RemoteEvent events)
	{
		try
		{
			XdrStream.Write(49);
			XdrStream.Write(_handle);
			XdrStream.Write(events.LocalId);
			XdrStream.Flush();
			ReadResponse();
			_eventManager.CancelEvents(events);
		}
		catch (IOException ex)
		{
			throw IscException.ForErrorCode(335544726, ex);
		}
	}

	public virtual TransactionBase BeginTransaction(TransactionParameterBuffer tpb)
	{
		GdsTransaction gdsTransaction = new GdsTransaction(this);
		gdsTransaction.BeginTransaction(tpb);
		return gdsTransaction;
	}

	public virtual void CancelOperation(int kind)
	{
		throw new NotSupportedException("Cancel Operation isn't supported on < FB2.5.");
	}

	public virtual StatementBase CreateStatement()
	{
		return new GdsStatement(this);
	}

	public virtual StatementBase CreateStatement(TransactionBase transaction)
	{
		return new GdsStatement(this, transaction);
	}

	public virtual string GetServerVersion()
	{
		byte[] items = new byte[2] { 103, 1 };
		ArrayList databaseInfo = GetDatabaseInfo(items, 256);
		return (string)databaseInfo[databaseInfo.Count - 1];
	}

	public virtual ArrayList GetDatabaseInfo(byte[] items)
	{
		return GetDatabaseInfo(items, 8192);
	}

	public virtual ArrayList GetDatabaseInfo(byte[] items, int bufferLength)
	{
		byte[] buffer = new byte[bufferLength];
		DatabaseInfo(items, buffer, buffer.Length);
		return IscHelper.ParseDatabaseInfo(buffer);
	}

	protected void ProcessResponse(IResponse response)
	{
		if (response != null && response is GenericResponse && ((GenericResponse)response).Exception != null && !((GenericResponse)response).Exception.IsWarning)
		{
			throw ((GenericResponse)response).Exception;
		}
	}

	protected void ProcessResponseWarnings(IResponse response)
	{
		if (response is GenericResponse && ((GenericResponse)response).Exception != null && ((GenericResponse)response).Exception.IsWarning)
		{
			_warningMessage?.Invoke(((GenericResponse)response).Exception);
		}
	}

	public virtual int ReadOperation()
	{
		return _xdrStream.ReadOperation();
	}

	public virtual int NextOperation()
	{
		return _xdrStream.ReadNextOperation();
	}

	public virtual IResponse ReadResponse()
	{
		IResponse response = ReadSingleResponse();
		if (response is GenericResponse)
		{
			ProcessResponse(response);
		}
		return response;
	}

	public virtual GenericResponse ReadGenericResponse()
	{
		return (GenericResponse)ReadResponse();
	}

	public virtual SqlResponse ReadSqlResponse()
	{
		return (SqlResponse)ReadResponse();
	}

	public virtual void SetOperation(int operation)
	{
		_xdrStream.SetOperation(operation);
	}

	public virtual void ReleaseObject(int op, int id)
	{
		try
		{
			DoReleaseObjectPacket(op, id);
			XdrStream.Flush();
			ProcessReleaseObjectResponse(ReadResponse());
		}
		catch (IOException ex)
		{
			throw IscException.ForErrorCode(335544726, ex);
		}
	}

	protected virtual IResponse ReadSingleResponse()
	{
		IResponse response = GdsConnection.ProcessOperation(ReadOperation(), XdrStream);
		ProcessResponseWarnings(response);
		return response;
	}

	private void DatabaseInfo(byte[] items, byte[] buffer, int bufferLength)
	{
		try
		{
			XdrStream.Write(40);
			XdrStream.Write(_handle);
			XdrStream.Write(0);
			XdrStream.WriteBuffer(items, items.Length);
			XdrStream.Write(bufferLength);
			XdrStream.Flush();
			GenericResponse response = (GenericResponse)ReadResponse();
			int responseLength = bufferLength;
			if (response.Data.Length < bufferLength)
			{
				responseLength = response.Data.Length;
			}
			Buffer.BlockCopy(response.Data, 0, buffer, 0, responseLength);
		}
		catch (IOException ex)
		{
			throw IscException.ForErrorCode(335544721, ex);
		}
	}

	protected void DoReleaseObjectPacket(int op, int id)
	{
		XdrStream.Write(op);
		XdrStream.Write(id);
	}

	protected void ProcessReleaseObjectResponse(IResponse response)
	{
	}
}
