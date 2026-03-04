using System;
using System.Collections.Generic;

namespace FirebirdSql.Data.FirebirdClient;

public class FbTransactionOptions
{
	private TimeSpan? _waitTimeout;

	private IDictionary<string, FbTransactionBehavior> _lockTables;

	public TimeSpan? WaitTimeout
	{
		get
		{
			return _waitTimeout;
		}
		set
		{
			if (value.HasValue)
			{
				double secs = value.Value.TotalSeconds;
				if (secs < 1.0 || secs > 32767.0)
				{
					throw new ArgumentException($"The value must be between 1 and {short.MaxValue}.");
				}
			}
			_waitTimeout = value;
		}
	}

	internal short? WaitTimeoutTPBValue => (short?)_waitTimeout?.TotalSeconds;

	public FbTransactionBehavior TransactionBehavior { get; set; }

	public IDictionary<string, FbTransactionBehavior> LockTables
	{
		get
		{
			return _lockTables ?? (_lockTables = new Dictionary<string, FbTransactionBehavior>());
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException(string.Format("{0} cannot be null.", "LockTables"));
			}
			_lockTables = value;
		}
	}
}
