using System;
using System.Collections.Concurrent;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Threading;
using FirebirdSql.Data.Common;

namespace FirebirdSql.Data.Client.Managed.Version10;

internal class GdsEventManager
{
	private ConcurrentDictionary<int, RemoteEvent> _events;

	private int _handle;

	private GdsDatabase _database;

	private Thread _eventsThread;

	public GdsEventManager(int handle, string ipAddress, int portNumber)
	{
		_events = new ConcurrentDictionary<int, RemoteEvent>();
		_handle = handle;
		GdsConnection connection = new GdsConnection(ipAddress, portNumber);
		connection.Connect();
		_database = new GdsDatabase(connection);
	}

	public void QueueEvents(RemoteEvent remoteEvent)
	{
		_events[remoteEvent.LocalId] = remoteEvent;
		if (_eventsThread == null || _eventsThread.ThreadState.HasFlag(ThreadState.Unstarted | ThreadState.Stopped))
		{
			_eventsThread = new Thread(ThreadHandler);
			_eventsThread.IsBackground = true;
			_eventsThread.Name = "FirebirdClient - Events Thread";
			_eventsThread.Start();
		}
	}

	public void CancelEvents(RemoteEvent remoteEvent)
	{
		_events.TryRemove(remoteEvent.LocalId, out var _);
	}

	public void Close()
	{
		if (_database != null)
		{
			_database.CloseConnection();
		}
		if (_eventsThread != null)
		{
			if (!Environment.HasShutdownStarted)
			{
				_eventsThread.Join();
			}
			_eventsThread = null;
		}
	}

	private void ThreadHandler(object _)
	{
		try
		{
			while (_events.Any())
			{
				switch (_database.NextOperation())
				{
				case 9:
					_database.ReadResponse();
					break;
				case 2:
				case 6:
					Close();
					return;
				case 52:
				{
					_database.XdrStream.ReadInt32();
					byte[] buffer = _database.XdrStream.ReadBuffer();
					_database.XdrStream.ReadBytes(8);
					int eventId = _database.XdrStream.ReadInt32();
					if (_events.TryRemove(eventId, out var currentEvent))
					{
						currentEvent.EventCounts(buffer);
					}
					break;
				}
				}
			}
		}
		catch (IOException ex) when (IsEventsReturnSocketError((ex.InnerException as SocketException)?.SocketErrorCode))
		{
		}
	}

	private bool IsEventsReturnSocketError(SocketError? error)
	{
		if (error != SocketError.Interrupted && error != SocketError.ConnectionReset)
		{
			return error == SocketError.ConnectionAborted;
		}
		return true;
	}
}
