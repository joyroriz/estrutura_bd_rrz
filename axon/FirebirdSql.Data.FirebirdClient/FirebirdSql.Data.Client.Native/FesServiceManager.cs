using System;
using FirebirdSql.Data.Common;

namespace FirebirdSql.Data.Client.Native;

internal sealed class FesServiceManager : IServiceManager
{
	private IFbClient _fbClient;

	private int _handle;

	private IntPtr[] _statusVector;

	private Charset _charset;

	public int Handle => _handle;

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

	public FesServiceManager(string dllName, Charset charset)
	{
		_fbClient = FbClientFactory.GetFbClient(dllName);
		_charset = ((charset != null) ? charset : Charset.DefaultCharset);
		_statusVector = new IntPtr[20];
	}

	public void Attach(ServiceParameterBuffer spb, string dataSource, int port, string service)
	{
		ClearStatusVector();
		int svcHandle = Handle;
		_fbClient.isc_service_attach(_statusVector, (short)service.Length, service, ref svcHandle, spb.Length, spb.ToArray());
		ProcessStatusVector(_statusVector);
		_handle = svcHandle;
	}

	public void Detach()
	{
		ClearStatusVector();
		int svcHandle = Handle;
		_fbClient.isc_service_detach(_statusVector, ref svcHandle);
		ProcessStatusVector(_statusVector);
		_handle = svcHandle;
	}

	public void Start(ServiceParameterBuffer spb)
	{
		ClearStatusVector();
		int svcHandle = Handle;
		int reserved = 0;
		_fbClient.isc_service_start(_statusVector, ref svcHandle, ref reserved, spb.Length, spb.ToArray());
		ProcessStatusVector(_statusVector);
	}

	public void Query(ServiceParameterBuffer spb, int requestLength, byte[] requestBuffer, int bufferLength, byte[] buffer)
	{
		ClearStatusVector();
		int svcHandle = Handle;
		int reserved = 0;
		_fbClient.isc_service_query(_statusVector, ref svcHandle, ref reserved, spb.Length, spb.ToArray(), (short)requestLength, requestBuffer, (short)buffer.Length, buffer);
		ProcessStatusVector(_statusVector);
	}

	private void ProcessStatusVector(IntPtr[] statusVector)
	{
		IscException ex = FesConnection.ParseStatusVector(statusVector, _charset);
		if (ex != null && !ex.IsWarning)
		{
			throw ex;
		}
	}

	private void ClearStatusVector()
	{
		Array.Clear(_statusVector, 0, _statusVector.Length);
	}
}
