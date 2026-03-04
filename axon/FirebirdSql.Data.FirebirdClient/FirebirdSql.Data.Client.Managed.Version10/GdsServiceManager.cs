using System;
using System.IO;
using FirebirdSql.Data.Common;

namespace FirebirdSql.Data.Client.Managed.Version10;

internal sealed class GdsServiceManager : IServiceManager
{
	private int _handle;

	private GdsDatabase _database;

	private GdsConnection _connection;

	public int Handle => _handle;

	public byte[] AuthData => _connection.AuthData;

	public GdsServiceManager(GdsConnection connection)
	{
		_connection = connection;
		_database = new GdsDatabase(_connection);
	}

	public void Attach(ServiceParameterBuffer spb, string dataSource, int port, string service)
	{
		GenericResponse response = null;
		try
		{
			_database.XdrStream.Write(82);
			_database.XdrStream.Write(0);
			_database.XdrStream.Write(service);
			_database.XdrStream.WriteBuffer(spb.ToArray());
			_database.XdrStream.Flush();
			response = _database.ReadGenericResponse();
			_handle = response.ObjectHandle;
		}
		catch (IOException ex)
		{
			_database.Detach();
			throw IscException.ForErrorCode(335544727, ex);
		}
	}

	public void Detach()
	{
		try
		{
			_database.XdrStream.Write(83);
			_database.XdrStream.Write(Handle);
			_database.XdrStream.Write(6);
			_database.XdrStream.Flush();
			_handle = 0;
		}
		catch (IOException ex2)
		{
			throw IscException.ForErrorCode(335544721, ex2);
		}
		finally
		{
			try
			{
				_connection.Disconnect();
			}
			catch (IOException ex)
			{
				throw IscException.ForErrorCode(335544721, ex);
			}
			finally
			{
				_database = null;
				_connection = null;
			}
		}
	}

	public void Start(ServiceParameterBuffer spb)
	{
		try
		{
			_database.XdrStream.Write(85);
			_database.XdrStream.Write(Handle);
			_database.XdrStream.Write(0);
			_database.XdrStream.WriteBuffer(spb.ToArray(), spb.Length);
			_database.XdrStream.Flush();
			try
			{
				_database.ReadResponse();
			}
			catch (IscException)
			{
				throw;
			}
		}
		catch (IOException ex)
		{
			throw IscException.ForErrorCode(335544727, ex);
		}
	}

	public void Query(ServiceParameterBuffer spb, int requestLength, byte[] requestBuffer, int bufferLength, byte[] buffer)
	{
		try
		{
			_database.XdrStream.Write(84);
			_database.XdrStream.Write(Handle);
			_database.XdrStream.Write(0);
			_database.XdrStream.WriteBuffer(spb.ToArray(), spb.Length);
			_database.XdrStream.WriteBuffer(requestBuffer, requestLength);
			_database.XdrStream.Write(bufferLength);
			_database.XdrStream.Flush();
			GenericResponse response = _database.ReadGenericResponse();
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
}
