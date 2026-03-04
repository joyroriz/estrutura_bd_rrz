using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security;

namespace psODCIntegrador;

public class ApplicationLoader
{
	public struct SECURITY_ATTRIBUTES
	{
		public int Length;

		public IntPtr lpSecurityDescriptor;

		public bool bInheritHandle;
	}

	public struct STARTUPINFO
	{
		public int cb;

		public string lpReserved;

		public string lpDesktop;

		public string lpTitle;

		public uint dwX;

		public uint dwY;

		public uint dwXSize;

		public uint dwYSize;

		public uint dwXCountChars;

		public uint dwYCountChars;

		public uint dwFillAttribute;

		public uint dwFlags;

		public short wShowWindow;

		public short cbReserved2;

		public IntPtr lpReserved2;

		public IntPtr hStdInput;

		public IntPtr hStdOutput;

		public IntPtr hStdError;
	}

	public struct PROCESS_INFORMATION
	{
		public IntPtr hProcess;

		public IntPtr hThread;

		public uint dwProcessId;

		public uint dwThreadId;
	}

	private enum TOKEN_TYPE
	{
		TokenPrimary = 1,
		TokenImpersonation
	}

	private enum SECURITY_IMPERSONATION_LEVEL
	{
		SecurityAnonymous,
		SecurityIdentification,
		SecurityImpersonation,
		SecurityDelegation
	}

	public const int TOKEN_DUPLICATE = 2;

	public const uint MAXIMUM_ALLOWED = 33554432u;

	public const int CREATE_NEW_CONSOLE = 16;

	public const int IDLE_PRIORITY_CLASS = 64;

	public const int NORMAL_PRIORITY_CLASS = 32;

	public const int HIGH_PRIORITY_CLASS = 128;

	public const int REALTIME_PRIORITY_CLASS = 256;

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool CloseHandle(IntPtr hSnapshot);

	[DllImport("kernel32.dll")]
	private static extern uint WTSGetActiveConsoleSessionId();

	[DllImport("advapi32.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi, SetLastError = true)]
	public static extern bool CreateProcessAsUser(IntPtr hToken, string lpApplicationName, string lpCommandLine, ref SECURITY_ATTRIBUTES lpProcessAttributes, ref SECURITY_ATTRIBUTES lpThreadAttributes, bool bInheritHandle, int dwCreationFlags, IntPtr lpEnvironment, string lpCurrentDirectory, ref STARTUPINFO lpStartupInfo, out PROCESS_INFORMATION lpProcessInformation);

	[DllImport("kernel32.dll")]
	private static extern bool ProcessIdToSessionId(uint dwProcessId, ref uint pSessionId);

	[DllImport("advapi32.dll")]
	public static extern bool DuplicateTokenEx(IntPtr ExistingTokenHandle, uint dwDesiredAccess, ref SECURITY_ATTRIBUTES lpThreadAttributes, int TokenType, int ImpersonationLevel, ref IntPtr DuplicateTokenHandle);

	[DllImport("kernel32.dll")]
	private static extern IntPtr OpenProcess(uint dwDesiredAccess, bool bInheritHandle, uint dwProcessId);

	[DllImport("advapi32", SetLastError = true)]
	[SuppressUnmanagedCodeSecurity]
	private static extern bool OpenProcessToken(IntPtr ProcessHandle, int DesiredAccess, ref IntPtr TokenHandle);

	public static bool StartProcessAndBypassUAC(string applicationName, out PROCESS_INFORMATION procInfo)
	{
		uint dwProcessId = 0u;
		IntPtr DuplicateTokenHandle = IntPtr.Zero;
		IntPtr TokenHandle = IntPtr.Zero;
		IntPtr zero = IntPtr.Zero;
		procInfo = default(PROCESS_INFORMATION);
		uint num = WTSGetActiveConsoleSessionId();
		Process[] processesByName = Process.GetProcessesByName("winlogon");
		Process[] array = processesByName;
		foreach (Process process in array)
		{
			if (process.SessionId == (int)num)
			{
				dwProcessId = (uint)process.Id;
			}
		}
		zero = OpenProcess(33554432u, bInheritHandle: false, dwProcessId);
		if (!OpenProcessToken(zero, 2, ref TokenHandle))
		{
			CloseHandle(zero);
			return false;
		}
		SECURITY_ATTRIBUTES lpThreadAttributes = default(SECURITY_ATTRIBUTES);
		lpThreadAttributes.Length = Marshal.SizeOf(lpThreadAttributes);
		if (!DuplicateTokenEx(TokenHandle, 33554432u, ref lpThreadAttributes, 1, 1, ref DuplicateTokenHandle))
		{
			CloseHandle(zero);
			CloseHandle(TokenHandle);
			return false;
		}
		STARTUPINFO lpStartupInfo = default(STARTUPINFO);
		lpStartupInfo.cb = Marshal.SizeOf(lpStartupInfo);
		lpStartupInfo.lpDesktop = "winsta0\\default";
		int dwCreationFlags = 48;
		bool result = CreateProcessAsUser(DuplicateTokenHandle, null, applicationName, ref lpThreadAttributes, ref lpThreadAttributes, bInheritHandle: false, dwCreationFlags, IntPtr.Zero, null, ref lpStartupInfo, out procInfo);
		CloseHandle(zero);
		CloseHandle(TokenHandle);
		CloseHandle(DuplicateTokenHandle);
		return result;
	}

	public static bool boolCheckProcessAndBypassUAC(string applicationName, out PROCESS_INFORMATION procInfo)
	{
		uint dwProcessId = 0u;
		IntPtr DuplicateTokenHandle = IntPtr.Zero;
		IntPtr TokenHandle = IntPtr.Zero;
		IntPtr zero = IntPtr.Zero;
		procInfo = default(PROCESS_INFORMATION);
		uint num = WTSGetActiveConsoleSessionId();
		Process[] processesByName = Process.GetProcessesByName("winlogon");
		Process[] array = processesByName;
		foreach (Process process in array)
		{
			if (process.SessionId == (int)num)
			{
				dwProcessId = (uint)process.Id;
			}
		}
		zero = OpenProcess(33554432u, bInheritHandle: false, dwProcessId);
		if (!OpenProcessToken(zero, 2, ref TokenHandle))
		{
			CloseHandle(zero);
			return false;
		}
		SECURITY_ATTRIBUTES lpThreadAttributes = default(SECURITY_ATTRIBUTES);
		lpThreadAttributes.Length = Marshal.SizeOf(lpThreadAttributes);
		if (!DuplicateTokenEx(TokenHandle, 33554432u, ref lpThreadAttributes, 1, 1, ref DuplicateTokenHandle))
		{
			CloseHandle(zero);
			CloseHandle(TokenHandle);
			return false;
		}
		STARTUPINFO lpStartupInfo = default(STARTUPINFO);
		lpStartupInfo.cb = Marshal.SizeOf(lpStartupInfo);
		lpStartupInfo.lpDesktop = "winsta0\\default";
		int dwCreationFlags = 48;
		bool result = CreateProcessAsUser(DuplicateTokenHandle, null, applicationName, ref lpThreadAttributes, ref lpThreadAttributes, bInheritHandle: false, dwCreationFlags, IntPtr.Zero, null, ref lpStartupInfo, out procInfo);
		CloseHandle(zero);
		CloseHandle(TokenHandle);
		CloseHandle(DuplicateTokenHandle);
		return result;
	}
}
