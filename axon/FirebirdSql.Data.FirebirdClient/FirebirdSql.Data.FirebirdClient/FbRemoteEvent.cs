using System;
using System.Data;
using System.Threading;
using FirebirdSql.Data.Common;

namespace FirebirdSql.Data.FirebirdClient;

public sealed class FbRemoteEvent
{
	private FbConnection _connection;

	private RemoteEvent _revent;

	private SynchronizationContext _synchronizationContext;

	public string this[int index] => _revent.Events[index];

	public FbConnection Connection => _connection;

	public int RemoteEventId => _revent?.RemoteId ?? (-1);

	public event EventHandler<FbRemoteEventEventArgs> RemoteEventCounts;

	public FbRemoteEvent(FbConnection connection)
		: this(connection, (string[])null)
	{
	}

	public FbRemoteEvent(FbConnection connection, params string[] events)
	{
		if (connection == null || connection.State != ConnectionState.Open)
		{
			throw new InvalidOperationException("Connection must be valid and open");
		}
		_connection = connection;
		_revent = connection.InnerConnection.Database.CreateEvent();
		_revent.EventCountsCallback = OnRemoteEventCounts;
		_synchronizationContext = SynchronizationContext.Current ?? new SynchronizationContext();
		if (events != null)
		{
			AddEvents(events);
		}
	}

	public void AddEvents(params string[] events)
	{
		if (events == null)
		{
			throw new ArgumentNullException("events");
		}
		if (events.Length > 15)
		{
			throw new ArgumentOutOfRangeException("events", "Maximum number of events is 15.");
		}
		if (events.Length != _revent.Events.Count)
		{
			_revent.ResetCounts();
		}
		else
		{
			string[] actualEvents = new string[_revent.Events.Count];
			_revent.Events.CopyTo(actualEvents, 0);
			for (int j = 0; j < actualEvents.Length; j++)
			{
				if (events[j] != actualEvents[j])
				{
					_revent.ResetCounts();
					break;
				}
			}
		}
		_revent.Events.Clear();
		for (int i = 0; i < events.Length; i++)
		{
			_revent.Events.Add(events[i]);
		}
	}

	public void QueueEvents()
	{
		try
		{
			_revent.QueueEvents();
		}
		catch (IscException ex)
		{
			throw new FbException(ex.Message, ex);
		}
	}

	public void CancelEvents()
	{
		try
		{
			_revent.CancelEvents();
		}
		catch (IscException ex)
		{
			throw new FbException(ex.Message, ex);
		}
	}

	private void OnRemoteEventCounts()
	{
		bool canceled = false;
		int[] actualCounts = (int[])_revent.ActualCounts.Clone();
		if (_revent.PreviousCounts != null)
		{
			for (int j = 0; j < _revent.ActualCounts.Length; j++)
			{
				actualCounts[j] -= _revent.PreviousCounts[j];
			}
		}
		for (int i = 0; i < actualCounts.Length; i++)
		{
			FbRemoteEventEventArgs args = new FbRemoteEventEventArgs(_revent.Events[i], actualCounts[i]);
			_synchronizationContext.Send(delegate
			{
				this.RemoteEventCounts?.Invoke(this, args);
			}, null);
			if (args.Cancel)
			{
				canceled = true;
				break;
			}
		}
		if (canceled)
		{
			CancelEvents();
		}
		else
		{
			QueueEvents();
		}
	}
}
