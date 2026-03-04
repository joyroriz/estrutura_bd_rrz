using System;
using System.IO;
using System.Net.Sockets;

namespace FirebirdSql.Data.Common;

internal static class Extensions
{
	private static bool TrySocketAction(Action action)
	{
		try
		{
			action();
			return true;
		}
		catch (SocketException)
		{
			return false;
		}
		catch (PlatformNotSupportedException)
		{
			return false;
		}
	}

	public static bool TrySetKeepAlive(this Socket socket, ulong time, ulong interval)
	{
		bool turnOn = time != 0L && interval != 0;
		ulong[] input = new ulong[3]
		{
			(ulong)(turnOn ? 1 : 0),
			time,
			interval
		};
		byte[] inValue = new byte[12];
		for (int i = 0; i < input.Length; i++)
		{
			inValue[i * 4 + 3] = (byte)((input[i] >> 24) & 0xFF);
			inValue[i * 4 + 2] = (byte)((input[i] >> 16) & 0xFF);
			inValue[i * 4 + 1] = (byte)((input[i] >> 8) & 0xFF);
			inValue[i * 4] = (byte)(input[i] & 0xFF);
		}
		byte[] outValue = BitConverter.GetBytes(0);
		return TrySocketAction(delegate
		{
			socket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.KeepAlive, turnOn ? 1 : 0);
			socket.IOControl(IOControlCode.KeepAliveValues, inValue, outValue);
		});
	}

	public static bool TryEnableLoopbackFastPath(this Socket socket)
	{
		byte[] inValue = BitConverter.GetBytes(1);
		return TrySocketAction(delegate
		{
			socket.IOControl(-1744830448, inValue, null);
		});
	}

	public static int AsInt(this IntPtr ptr)
	{
		return (int)ptr.ToInt64();
	}

	public static bool TryGetTarget<T>(this WeakReference weakReference, out T target) where T : class
	{
		target = (T)weakReference.Target;
		return target != null;
	}

	public static IntPtr ReadIntPtr(this BinaryReader self)
	{
		if (IntPtr.Size == 4)
		{
			return new IntPtr(self.ReadInt32());
		}
		if (IntPtr.Size == 8)
		{
			return new IntPtr(self.ReadInt64());
		}
		throw new NotSupportedException();
	}

	public static string ToHexString(this byte[] b)
	{
		return BitConverter.ToString(b).Replace("-", string.Empty);
	}
}
