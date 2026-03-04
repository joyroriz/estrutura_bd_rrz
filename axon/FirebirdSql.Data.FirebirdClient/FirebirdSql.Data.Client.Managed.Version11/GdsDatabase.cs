using System;
using System.Collections.Generic;
using System.IO;
using FirebirdSql.Data.Client.Managed.Version10;
using FirebirdSql.Data.Common;

namespace FirebirdSql.Data.Client.Managed.Version11;

internal class GdsDatabase : FirebirdSql.Data.Client.Managed.Version10.GdsDatabase
{
	public Queue<Action<IResponse>> DeferredPackets { get; private set; }

	public GdsDatabase(GdsConnection connection)
		: base(connection)
	{
		DeferredPackets = new Queue<Action<IResponse>>();
	}

	public override StatementBase CreateStatement()
	{
		return new GdsStatement(this);
	}

	public override StatementBase CreateStatement(TransactionBase transaction)
	{
		return new GdsStatement(this, transaction);
	}

	public override void AttachWithTrustedAuth(DatabaseParameterBuffer dpb, string dataSource, int port, string database)
	{
		try
		{
			using SspiHelper sspiHelper = new SspiHelper();
			byte[] authData = sspiHelper.InitializeClientSecurity();
			SendTrustedAuthToBuffer(dpb, authData);
			SendAttachToBuffer(dpb, database);
			base.XdrStream.Flush();
			IResponse response = ReadResponse();
			ProcessTrustedAuthResponse(sspiHelper, ref response);
			ProcessAttachResponse((GenericResponse)response);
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

	protected virtual void SendTrustedAuthToBuffer(DatabaseParameterBuffer dpb, byte[] authData)
	{
		dpb.Append(73, authData);
	}

	protected void ProcessTrustedAuthResponse(SspiHelper sspiHelper, ref IResponse response)
	{
		while (response is AuthResponse)
		{
			byte[] authData = sspiHelper.GetClientSecurity(((AuthResponse)response).Data);
			base.XdrStream.Write(90);
			base.XdrStream.WriteBuffer(authData);
			base.XdrStream.Flush();
			response = ReadResponse();
		}
	}

	public override void ReleaseObject(int op, int id)
	{
		try
		{
			DoReleaseObjectPacket(op, id);
			DeferredPackets.Enqueue(base.ProcessReleaseObjectResponse);
		}
		catch (IOException ex)
		{
			throw IscException.ForErrorCode(335544726, ex);
		}
	}

	public override int ReadOperation()
	{
		ProcessDeferredPackets();
		return base.ReadOperation();
	}

	public override int NextOperation()
	{
		ProcessDeferredPackets();
		return base.NextOperation();
	}

	private void ProcessDeferredPackets()
	{
		if (DeferredPackets.Count > 0)
		{
			Action<IResponse>[] array = DeferredPackets.ToArray();
			DeferredPackets.Clear();
			Action<IResponse>[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i](ReadSingleResponse());
			}
		}
	}
}
