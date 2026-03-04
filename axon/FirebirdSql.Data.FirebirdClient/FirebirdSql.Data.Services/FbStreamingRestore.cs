using System;
using System.Collections.Generic;
using System.IO;
using FirebirdSql.Data.Common;
using FirebirdSql.Data.FirebirdClient;

namespace FirebirdSql.Data.Services;

public class FbStreamingRestore : FbService
{
	private int? _pageSize;

	public int? PageSize
	{
		get
		{
			return _pageSize;
		}
		set
		{
			if (value.HasValue && !PageSizeHelper.IsValidPageSize(value.Value))
			{
				throw new InvalidOperationException("Invalid page size.");
			}
			_pageSize = value;
		}
	}

	public Stream InputStream { get; set; }

	public bool Verbose { get; set; }

	public int? PageBuffers { get; set; }

	public bool ReadOnly { get; set; }

	public string SkipData { get; set; }

	public FbRestoreFlags Options { get; set; }

	public FbStreamingRestore(string connectionString = null)
		: base(connectionString)
	{
	}

	public void Execute()
	{
		try
		{
			StartSpb = new ServiceParameterBuffer();
			StartSpb.Append(2);
			StartSpb.Append(5, "stdin");
			StartSpb.Append(106, base.Database);
			if (Verbose)
			{
				StartSpb.Append(107);
			}
			if (PageBuffers.HasValue)
			{
				StartSpb.Append(9, PageBuffers.Value);
			}
			if (_pageSize.HasValue)
			{
				StartSpb.Append(10, _pageSize.Value);
			}
			StartSpb.Append(12, (byte)(ReadOnly ? 39u : 40u));
			if (!string.IsNullOrEmpty(SkipData))
			{
				StartSpb.Append(8, SkipData);
			}
			StartSpb.Append(108, (int)Options);
			Open();
			StartTask();
			ReadInput();
		}
		catch (Exception ex)
		{
			throw new FbException(ex.Message, ex);
		}
		finally
		{
			Close();
		}
	}

	private void ReadInput()
	{
		byte[] items = new byte[2] { 78, 62 };
		IList<object> response = Query(items);
		int requestedLength = GetLength(response);
		while (true)
		{
			if (requestedLength > 0)
			{
				byte[] data = new byte[requestedLength];
				int read = InputStream.Read(data, 0, requestedLength);
				if (read > 0)
				{
					Array.Resize(ref data, read);
					ServiceParameterBuffer spb = new ServiceParameterBuffer();
					spb.Append(62, data);
					QuerySpb = spb;
				}
			}
			response = Query(items);
			if (response.Count != 1)
			{
				if (response[1] is string message)
				{
					OnServiceOutput(message);
				}
				requestedLength = GetLength(response);
				QuerySpb = null;
				continue;
			}
			break;
		}
	}

	private static int GetLength(IList<object> items)
	{
		return Math.Min((int)items[0], 32764);
	}
}
