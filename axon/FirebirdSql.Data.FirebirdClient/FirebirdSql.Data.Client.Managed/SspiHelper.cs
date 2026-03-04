using System;
using System.Runtime.InteropServices;
using FirebirdSql.Data.Common;

namespace FirebirdSql.Data.Client.Managed;

internal sealed class SspiHelper : IDisposable
{
	private enum SecBufferType
	{
		SECBUFFER_VERSION,
		SECBUFFER_EMPTY,
		SECBUFFER_DATA,
		SECBUFFER_TOKEN
	}

	public struct SecHandle
	{
		public IntPtr LowPart;

		public IntPtr HighPart;

		public bool IsInvalid
		{
			get
			{
				if (LowPart == IntPtr.Zero)
				{
					return HighPart == IntPtr.Zero;
				}
				return false;
			}
		}

		public SecHandle(int? dummy = null)
		{
			LowPart = IntPtr.Zero;
			HighPart = IntPtr.Zero;
		}
	}

	public struct SecInteger
	{
		public uint LowPart;

		public int HighPart;

		public SecInteger(int? dummy = null)
		{
			LowPart = 0u;
			HighPart = 0;
		}
	}

	private struct SecBuffer : IDisposable
	{
		private int cbBuffer;

		private int bufferType;

		private IntPtr pvBuffer;

		public SecBuffer(int bufferSize)
		{
			cbBuffer = bufferSize;
			bufferType = 2;
			pvBuffer = Marshal.AllocHGlobal(bufferSize);
		}

		public SecBuffer(byte[] secBufferBytes)
			: this(secBufferBytes.Length)
		{
			Marshal.Copy(secBufferBytes, 0, pvBuffer, cbBuffer);
		}

		public SecBuffer(byte[] secBufferBytes, SecBufferType bufferType)
			: this(secBufferBytes)
		{
			this.bufferType = (int)bufferType;
		}

		public void Dispose()
		{
			if (pvBuffer != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(pvBuffer);
				pvBuffer = IntPtr.Zero;
			}
		}

		public byte[] GetBytes()
		{
			byte[] buffer = null;
			if (cbBuffer > 0)
			{
				buffer = new byte[cbBuffer];
				Marshal.Copy(pvBuffer, buffer, 0, cbBuffer);
			}
			return buffer;
		}
	}

	private struct SecBufferDesc : IDisposable
	{
		public int ulVersion;

		public int cBuffers;

		public IntPtr pBuffers;

		public SecBufferDesc(int bufferSize)
		{
			ulVersion = 0;
			cBuffers = 1;
			SecBuffer secBuffer = new SecBuffer(bufferSize);
			pBuffers = Marshal.AllocHGlobal(Marshal.SizeOf((object)secBuffer));
			Marshal.StructureToPtr((object)secBuffer, pBuffers, fDeleteOld: false);
		}

		public SecBufferDesc(byte[] secBufferBytes)
		{
			ulVersion = 0;
			cBuffers = 1;
			SecBuffer secBuffer = new SecBuffer(secBufferBytes);
			pBuffers = Marshal.AllocHGlobal(Marshal.SizeOf((object)secBuffer));
			Marshal.StructureToPtr((object)secBuffer, pBuffers, fDeleteOld: false);
		}

		public void Dispose()
		{
			if (pBuffers != IntPtr.Zero)
			{
				Marshal2.PtrToStructure<SecBuffer>(pBuffers).Dispose();
				Marshal.FreeHGlobal(pBuffers);
				pBuffers = IntPtr.Zero;
			}
		}

		public byte[] GetSecBufferBytes()
		{
			if (pBuffers == IntPtr.Zero)
			{
				throw new ObjectDisposedException("SecBufferDesc");
			}
			return Marshal2.PtrToStructure<SecBuffer>(pBuffers).GetBytes();
		}
	}

	public const string PluginName = "Win_Sspi";

	private const int TOKEN_QUERY = 8;

	private const int SEC_E_OK = 0;

	private const int SEC_I_CONTINUE_NEEDED = 590610;

	private const int SECPKG_CRED_INBOUND = 1;

	private const int SECPKG_CRED_OUTBOUND = 2;

	private const int SECURITY_NATIVE_DREP = 16;

	private const int MAX_TOKEN_SIZE = 12288;

	private const int ISC_REQ_DELEGATE = 1;

	private const int ISC_REQ_MUTUAL_AUTH = 2;

	private const int ISC_REQ_REPLAY_DETECT = 4;

	private const int ISC_REQ_SEQUENCE_DETECT = 8;

	private const int ISC_REQ_CONFIDENTIALITY = 16;

	private const int ISC_REQ_USE_SESSION_KEY = 32;

	private const int ISC_REQ_PROMPT_FOR_CREDS = 64;

	private const int ISC_REQ_USE_SUPPLIED_CREDS = 128;

	private const int ISC_REQ_ALLOCATE_MEMORY = 256;

	private const int ISC_REQ_USE_DCE_STYLE = 512;

	private const int ISC_REQ_DATAGRAM = 1024;

	private const int ISC_REQ_CONNECTION = 2048;

	private const int ISC_REQ_CALL_LEVEL = 4096;

	private const int ISC_REQ_FRAGMENT_SUPPLIED = 8192;

	private const int ISC_REQ_EXTENDED_ERROR = 16384;

	private const int ISC_REQ_STREAM = 32768;

	private const int ISC_REQ_INTEGRITY = 65536;

	private const int ISC_REQ_IDENTIFY = 131072;

	private const int ISC_REQ_NULL_SESSION = 262144;

	private const int ISC_REQ_MANUAL_CRED_VALIDATION = 524288;

	private const int ISC_REQ_RESERVED1 = 1048576;

	private const int ISC_REQ_FRAGMENT_TO_FIT = 2097152;

	private const int SECPKG_ATTR_SIZES = 0;

	private const int STANDARD_CONTEXT_ATTRIBUTES = 2076;

	private SecHandle _clientCredentials;

	private SecHandle _clientContext;

	private bool _disposed;

	private string _securPackage;

	private string _remotePrincipal;

	[DllImport("secur32")]
	private static extern int AcquireCredentialsHandle(string pszPrincipal, string pszPackage, int fCredentialUse, IntPtr PAuthenticationID, IntPtr pAuthData, int pGetKeyFn, IntPtr pvGetKeyArgument, out SecHandle phCredential, out SecInteger ptsExpiry);

	[DllImport("secur32", SetLastError = true)]
	private static extern int InitializeSecurityContext(ref SecHandle phCredential, IntPtr phContext, string pszTargetName, int fContextReq, int Reserved1, int TargetDataRep, IntPtr pInput, int Reserved2, out SecHandle phNewContext, ref SecBufferDesc pOutput, out uint pfContextAttr, out SecInteger ptsExpiry);

	[DllImport("secur32", SetLastError = true)]
	private static extern int InitializeSecurityContext(ref SecHandle phCredential, ref SecHandle phContext, string pszTargetName, int fContextReq, int Reserved1, int TargetDataRep, ref SecBufferDesc SecBufferDesc, int Reserved2, out SecHandle phNewContext, ref SecBufferDesc pOutput, out uint pfContextAttr, out SecInteger ptsExpiry);

	[DllImport("secur32")]
	private static extern int FreeCredentialsHandle(ref SecHandle phCredential);

	[DllImport("secur32")]
	private static extern int DeleteSecurityContext(ref SecHandle phContext);

	public SspiHelper()
		: this("NTLM")
	{
	}

	public SspiHelper(string securityPackage)
		: this(securityPackage, null)
	{
	}

	public SspiHelper(string securityPackage, string remotePrincipal)
	{
		_securPackage = securityPackage;
		_remotePrincipal = remotePrincipal;
		_clientCredentials = default(SecHandle);
		if (AcquireCredentialsHandle(null, securityPackage, 2, IntPtr.Zero, IntPtr.Zero, 0, IntPtr.Zero, out _clientCredentials, out var _) != 0)
		{
			throw new Exception(string.Format("{0} failed", "AcquireCredentialsHandle"));
		}
	}

	public byte[] InitializeClientSecurity()
	{
		EnsureDisposed();
		CloseClientContext();
		_clientContext = default(SecHandle);
		SecBufferDesc clientTokenBuf = new SecBufferDesc(12288);
		try
		{
			uint contextAttributes;
			SecInteger expiry;
			int resCode = InitializeSecurityContext(ref _clientCredentials, IntPtr.Zero, _remotePrincipal, 2076, 0, 16, IntPtr.Zero, 0, out _clientContext, ref clientTokenBuf, out contextAttributes, out expiry);
			if (resCode != 0 && resCode != 590610)
			{
				throw new Exception(string.Format("{0} failed", "InitializeSecurityContext"));
			}
			return clientTokenBuf.GetSecBufferBytes();
		}
		finally
		{
			clientTokenBuf.Dispose();
		}
	}

	public byte[] GetClientSecurity(byte[] serverToken)
	{
		EnsureDisposed();
		if (_clientContext.IsInvalid)
		{
			throw new InvalidOperationException(string.Format("{0} not called", "InitializeClientSecurity"));
		}
		SecBufferDesc clientTokenBuf = new SecBufferDesc(12288);
		try
		{
			SecBufferDesc serverTokenBuf = new SecBufferDesc(serverToken);
			try
			{
				uint contextAttributes;
				SecInteger expiry;
				int resCode = InitializeSecurityContext(ref _clientCredentials, ref _clientContext, _remotePrincipal, 2076, 0, 16, ref serverTokenBuf, 0, out _clientContext, ref clientTokenBuf, out contextAttributes, out expiry);
				if (resCode != 0 && resCode != 590610)
				{
					throw new Exception(string.Format("{0} failed", "InitializeSecurityContext"));
				}
				return clientTokenBuf.GetSecBufferBytes();
			}
			finally
			{
				serverTokenBuf.Dispose();
			}
		}
		finally
		{
			clientTokenBuf.Dispose();
		}
	}

	~SspiHelper()
	{
		Dispose(disposing: false);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool disposing)
	{
		if (!_disposed)
		{
			_disposed = true;
			CloseClientContext();
			CloseClientCredentials();
		}
	}

	private void CloseClientContext()
	{
		if (!_clientContext.IsInvalid)
		{
			DeleteSecurityContext(ref _clientContext);
		}
	}

	private void CloseClientCredentials()
	{
		if (!_clientCredentials.IsInvalid)
		{
			FreeCredentialsHandle(ref _clientCredentials);
		}
	}

	private void EnsureDisposed()
	{
		if (_disposed)
		{
			throw new ObjectDisposedException("SspiHelper");
		}
	}
}
