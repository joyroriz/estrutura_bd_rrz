using System;
using System.Collections.Generic;

namespace FirebirdSql.Data.Common;

internal class RemoteEvent
{
	private List<string> _events;

	private IDatabase _db;

	private int _localId;

	private int _remoteId;

	private bool _initialCounts;

	private int[] _previousCounts;

	private int[] _actualCounts;

	public RemoteEventCountsCallback EventCountsCallback { get; set; }

	public int LocalId
	{
		get
		{
			return _localId;
		}
		set
		{
			_localId = value;
		}
	}

	public int RemoteId
	{
		get
		{
			return _remoteId;
		}
		set
		{
			_remoteId = value;
		}
	}

	public List<string> Events => _events;

	public int[] PreviousCounts => _previousCounts;

	public int[] ActualCounts => _actualCounts;

	public RemoteEvent(IDatabase db)
	{
		_localId = 0;
		_remoteId = 0;
		_events = new List<string>();
		_db = db;
	}

	public void QueueEvents()
	{
		_db.QueueEvents(this);
	}

	public void CancelEvents()
	{
		_db.CancelEvents(this);
		ResetCounts();
	}

	public void ResetCounts()
	{
		_initialCounts = false;
		_actualCounts = null;
		_previousCounts = null;
	}

	public void EventCounts(byte[] buffer)
	{
		int pos = 1;
		Charset charset = _db.Charset;
		if (buffer == null)
		{
			return;
		}
		if (_initialCounts)
		{
			_previousCounts = _actualCounts;
		}
		_actualCounts = new int[_events.Count];
		while (pos < buffer.Length)
		{
			int length = buffer[pos++];
			string eventName = charset.GetString(buffer, pos, length);
			pos += length;
			int index = _events.IndexOf(eventName);
			if (index != -1)
			{
				_actualCounts[index] = BitConverter.ToInt32(buffer, pos) - 1;
			}
			pos += 4;
		}
		if (!_initialCounts)
		{
			QueueEvents();
			_initialCounts = true;
		}
		else
		{
			EventCountsCallback?.Invoke();
		}
	}

	public EventParameterBuffer ToEpb()
	{
		EventParameterBuffer epb = new EventParameterBuffer();
		epb.Append(1);
		for (int i = 0; i < _events.Count; i++)
		{
			if (_actualCounts != null)
			{
				epb.Append(_events[i], _actualCounts[i] + 1);
			}
			else
			{
				epb.Append(_events[i], 0);
			}
		}
		return epb;
	}
}
