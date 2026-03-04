using System;
using System.Runtime.InteropServices;
using System.Text;
using FirebirdSql.Data.Common;

namespace FirebirdSql.Data.Client.Native;

internal sealed class FesConnection
{
	public static IscException ParseStatusVector(IntPtr[] statusVector, Charset charset)
	{
		IscException exception = null;
		bool eof = false;
		int i = 0;
		while (i < statusVector.Length)
		{
			IntPtr arg = statusVector[i++];
			switch (arg.AsInt())
			{
			default:
			{
				IntPtr er = statusVector[i++];
				if (er != IntPtr.Zero)
				{
					if (exception == null)
					{
						exception = IscException.ForBuilding();
					}
					exception.Errors.Add(new IscError(arg.AsInt(), er.AsInt()));
				}
				break;
			}
			case 0:
				exception?.BuildExceptionData();
				eof = true;
				break;
			case 2:
			case 5:
			{
				string s = Marshal.PtrToStringAnsi(statusVector[i++]);
				string arg_value = charset.GetString(Encoding.UTF8.GetBytes(s));
				exception.Errors.Add(new IscError(arg.AsInt(), arg_value));
				break;
			}
			case 3:
			{
				i++;
				string s2 = Marshal.PtrToStringAnsi(statusVector[i++]);
				string arg_value2 = charset.GetString(Encoding.UTF8.GetBytes(s2));
				exception.Errors.Add(new IscError(arg.AsInt(), arg_value2));
				break;
			}
			case 4:
			case 17:
				exception.Errors.Add(new IscError(arg.AsInt(), statusVector[i++].AsInt()));
				break;
			case 19:
			{
				string s3 = Marshal.PtrToStringAnsi(statusVector[i++]);
				string arg_value3 = charset.GetString(Encoding.UTF8.GetBytes(s3));
				exception.Errors.Add(new IscError(arg.AsInt(), arg_value3));
				break;
			}
			}
			if (eof)
			{
				break;
			}
		}
		return exception;
	}

	private FesConnection()
	{
	}
}
