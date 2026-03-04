using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FirebirdSql.Data.Common;

namespace FirebirdSql.Data.FirebirdClient;

internal sealed class FbConnectionPoolManager : IDisposable
{
	private sealed class Pool : IDisposable
	{
		private sealed class Item : IDisposable
		{
			private bool _disposed;

			public DateTimeOffset Created { get; private set; }

			public FbConnectionInternal Connection { get; private set; }

			public Item(DateTimeOffset created, FbConnectionInternal connection)
			{
				Created = created;
				Connection = connection;
			}

			public void Dispose()
			{
				if (!_disposed)
				{
					_disposed = true;
					Created = default(DateTimeOffset);
					Connection.Dispose();
					Connection = null;
				}
			}
		}

		private bool _disposed;

		private object _syncRoot;

		private FbConnectionString _connectionString;

		private Stack<Item> _available;

		private List<FbConnectionInternal> _busy;

		public Pool(FbConnectionString connectionString)
		{
			_syncRoot = new object();
			_connectionString = connectionString;
			_available = new Stack<Item>();
			_busy = new List<FbConnectionInternal>();
		}

		public void Dispose()
		{
			lock (_syncRoot)
			{
				if (!_disposed)
				{
					_disposed = true;
					_connectionString = null;
					CleanConnectionsImpl();
					_available = null;
					_busy = null;
				}
			}
		}

		public FbConnectionInternal GetConnection(FbConnection owner)
		{
			lock (_syncRoot)
			{
				CheckDisposedImpl();
				FbConnectionInternal connection = (_available.Any() ? _available.Pop().Connection : CreateNewConnectionIfPossibleImpl(_connectionString));
				connection.SetOwningConnection(owner);
				_busy.Add(connection);
				return connection;
			}
		}

		public void ReleaseConnection(FbConnectionInternal connection)
		{
			lock (_syncRoot)
			{
				CheckDisposedImpl();
				if (_busy.Remove(connection))
				{
					_available.Push(new Item(DateTimeOffset.UtcNow, connection));
				}
			}
		}

		public void CleanupPool()
		{
			lock (_syncRoot)
			{
				CheckDisposedImpl();
				DateTimeOffset now = DateTimeOffset.UtcNow;
				Item[] available = _available.ToArray();
				if (available.Count() <= _connectionString.MinPoolSize)
				{
					return;
				}
				Item[] keep = available.Where((Item x) => IsAlive(_connectionString.ConnectionLifeTime, x.Created, now)).ToArray();
				int keepCount = keep.Count();
				if (keepCount < _connectionString.MinPoolSize)
				{
					keep = keep.Concat((from x in available.Except(keep)
						orderby x.Created descending
						select x).Take(_connectionString.MinPoolSize - keepCount)).ToArray();
				}
				available.Except(keep).ToArray().AsParallel()
					.ForAll(delegate(Item x)
					{
						x.Dispose();
					});
				_available = new Stack<Item>(keep);
			}
		}

		public void ClearPool()
		{
			lock (_syncRoot)
			{
				CheckDisposedImpl();
				CleanConnectionsImpl();
				_available.Clear();
				_busy.Clear();
			}
		}

		private static FbConnectionInternal CreateNewConnection(FbConnectionString connectionString)
		{
			FbConnectionInternal fbConnectionInternal = new FbConnectionInternal(connectionString);
			fbConnectionInternal.Connect();
			return fbConnectionInternal;
		}

		private static bool IsAlive(long connectionLifeTime, DateTimeOffset created, DateTimeOffset now)
		{
			if (connectionLifeTime == 0L)
			{
				return true;
			}
			return created.AddSeconds(connectionLifeTime) > now;
		}

		private void CleanConnectionsImpl()
		{
			Parallel.Invoke(delegate
			{
				foreach (Item item in _available)
				{
					item.Dispose();
				}
			}, delegate
			{
				foreach (FbConnectionInternal item2 in _busy)
				{
					item2.Dispose();
				}
			});
		}

		private void CheckDisposedImpl()
		{
			if (_disposed)
			{
				throw new ObjectDisposedException(typeof(Pool).Name);
			}
		}

		private FbConnectionInternal CreateNewConnectionIfPossibleImpl(FbConnectionString connectionString)
		{
			if (_busy.Count() + 1 > connectionString.MaxPoolSize)
			{
				throw new InvalidOperationException("Connection pool is full.");
			}
			return CreateNewConnection(connectionString);
		}
	}

	private static Lazy<FbConnectionPoolManager> _instanceLazy = new Lazy<FbConnectionPoolManager>(() => new FbConnectionPoolManager(), LazyThreadSafetyMode.ExecutionAndPublication);

	private int _disposed;

	private ConcurrentDictionary<string, Pool> _pools;

	private Timer _cleanupTimer;

	internal static FbConnectionPoolManager Instance => _instanceLazy.Value;

	private FbConnectionPoolManager()
	{
		_disposed = 0;
		_pools = new ConcurrentDictionary<string, Pool>();
		_cleanupTimer = new Timer(CleanupCallback, null, TimeSpan.FromSeconds(2.0), TimeoutHelper.InfiniteTimeSpan);
	}

	internal FbConnectionInternal Get(FbConnectionString connectionString, FbConnection owner)
	{
		CheckDisposed();
		return _pools.GetOrAdd(connectionString.NormalizedConnectionString, (string _) => new Pool(connectionString)).GetConnection(owner);
	}

	internal void Release(FbConnectionInternal connection)
	{
		CheckDisposed();
		_pools.GetOrAdd(connection.Options.NormalizedConnectionString, (string _) => new Pool(connection.Options)).ReleaseConnection(connection);
	}

	internal void ClearAllPools()
	{
		CheckDisposed();
		_pools.Values.AsParallel().ForAll(delegate(Pool p)
		{
			p.ClearPool();
		});
	}

	internal void ClearPool(FbConnectionString connectionString)
	{
		CheckDisposed();
		if (_pools.TryGetValue(connectionString.NormalizedConnectionString, out var pool))
		{
			pool.ClearPool();
		}
	}

	public void Dispose()
	{
		if (Interlocked.Exchange(ref _disposed, 1) != 1)
		{
			_cleanupTimer.Dispose();
			_cleanupTimer = null;
			_pools.Values.AsParallel().ForAll(delegate(Pool x)
			{
				x.Dispose();
			});
			_pools = null;
		}
	}

	private void CleanupCallback(object o)
	{
		if (Volatile2.Read(ref _disposed) != 1)
		{
			_pools.Values.AsParallel().ForAll(delegate(Pool x)
			{
				x.CleanupPool();
			});
			_cleanupTimer.Change(TimeSpan.FromSeconds(2.0), TimeoutHelper.InfiniteTimeSpan);
		}
	}

	private void CheckDisposed()
	{
		if (Volatile2.Read(ref _disposed) == 1)
		{
			throw new ObjectDisposedException(typeof(FbConnectionPoolManager).Name);
		}
	}
}
