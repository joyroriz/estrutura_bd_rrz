using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using FirebirdSql.Data.Client.Managed.Version11;
using FirebirdSql.Data.Common;

namespace FirebirdSql.Data.Client.Managed;

internal class GdsConnection
{
	private const ulong KeepAliveTime = 1800000uL;

	private const ulong KeepAliveInterval = 1800000uL;

	private Socket _socket;

	private NetworkStream _networkStream;

	private string _userID;

	private string _password;

	private string _dataSource;

	private int _portNumber;

	private int _packetSize;

	private Charset _characterSet;

	private bool _compression;

	private int _protocolVersion;

	private int _protocolArchitecture;

	private int _protocolMinimunType;

	private byte[] _authData;

	private SrpClient _srp;

	private SspiHelper _sspi;

	public bool IsConnected => _socket?.Connected ?? false;

	public int ProtocolVersion => _protocolVersion;

	public int ProtocolArchitecture => _protocolArchitecture;

	public int ProtocolMinimunType => _protocolMinimunType;

	public string Password => _password;

	public byte[] AuthData => _authData;

	internal IPAddress IPAddress { get; private set; }

	public GdsConnection(string dataSource, int port)
		: this(null, null, dataSource, port, 8192, Charset.DefaultCharset, compression: false)
	{
	}

	public GdsConnection(string userID, string password, string dataSource, int portNumber, int packetSize, Charset characterSet, bool compression)
	{
		_userID = userID;
		_password = password;
		_dataSource = dataSource;
		_portNumber = portNumber;
		_packetSize = packetSize;
		_characterSet = characterSet;
		_compression = compression;
	}

	public virtual void Connect()
	{
		try
		{
			IPAddress = GetIPAddress(_dataSource, AddressFamily.InterNetwork);
			IPEndPoint endPoint = new IPEndPoint(IPAddress, _portNumber);
			_socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
			_socket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReceiveBuffer, _packetSize);
			_socket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.SendBuffer, _packetSize);
			_socket.SetSocketOption(SocketOptionLevel.Tcp, SocketOptionName.Debug, 1);
			_socket.TrySetKeepAlive(1800000uL, 1800000uL);
			_socket.TryEnableLoopbackFastPath();
			_socket.Connect(endPoint);
			_networkStream = new NetworkStream(_socket, ownsSocket: false);
		}
		catch (SocketException ex)
		{
			throw IscException.ForTypeErrorCodeStrParam(1, 335544721, _dataSource, ex);
		}
	}

	public virtual void Identify(string database)
	{
		using XdrStream xdrStream = CreateXdrStream(compression: false);
		try
		{
			xdrStream.Write(1);
			xdrStream.Write(19);
			xdrStream.Write(3);
			xdrStream.Write(1);
			xdrStream.Write(database);
			ICollection<ProtocolsSupported.Protocol> protocols = ProtocolsSupported.Get(_compression);
			xdrStream.Write(protocols.Count());
			xdrStream.WriteBuffer(UserIdentificationData());
			int priority = 0;
			foreach (ProtocolsSupported.Protocol protocol in protocols)
			{
				xdrStream.Write(protocol.Version);
				xdrStream.Write(1);
				xdrStream.Write(protocol.MinPType);
				xdrStream.Write(protocol.MaxPType);
				xdrStream.Write(priority);
				priority++;
			}
			xdrStream.Flush();
			int operation = xdrStream.ReadOperation();
			switch (operation)
			{
			case 3:
			case 94:
			case 98:
			{
				_protocolVersion = xdrStream.ReadInt32();
				_protocolArchitecture = xdrStream.ReadInt32();
				_protocolMinimunType = xdrStream.ReadInt32();
				if (_protocolVersion < 0)
				{
					_protocolVersion = (ushort)(_protocolVersion & -32769) | 0x8000;
				}
				if (_compression && (_protocolMinimunType & 0x100) == 0)
				{
					_compression = false;
				}
				if (operation != 98 && operation != 94)
				{
					return;
				}
				byte[] data = xdrStream.ReadBuffer();
				string acceptPluginName = xdrStream.ReadString();
				bool num = xdrStream.ReadBoolean();
				xdrStream.ReadString();
				if (num)
				{
					return;
				}
				if (!(acceptPluginName == "Srp"))
				{
					if (!(acceptPluginName == "Win_Sspi"))
					{
						throw new ArgumentOutOfRangeException();
					}
					_authData = _sspi.GetClientSecurity(data);
				}
				else
				{
					_authData = Encoding.ASCII.GetBytes(_srp.ClientProof(_userID, _password, data).ToHexString());
				}
				return;
			}
			case 9:
				throw ((GenericResponse)ProcessOperation(operation, xdrStream)).Exception;
			}
			try
			{
				Disconnect();
			}
			catch
			{
			}
			finally
			{
				throw IscException.ForErrorCode(335544421);
			}
		}
		catch (IOException ex)
		{
			throw IscException.ForErrorCode(335544721, ex);
		}
		finally
		{
			_srp = null;
			_sspi?.Dispose();
			_sspi = null;
		}
	}

	public XdrStream CreateXdrStream()
	{
		return CreateXdrStream(_compression);
	}

	public virtual void Disconnect()
	{
		_networkStream?.Dispose();
		_networkStream = null;
		_socket?.Dispose();
		_socket = null;
	}

	private IPAddress GetIPAddress(string dataSource, AddressFamily addressFamily)
	{
		IPAddress ipaddress = null;
		if (IPAddress.TryParse(dataSource, out ipaddress))
		{
			return ipaddress;
		}
		IPAddress[] addresses = Dns.GetHostEntry(dataSource).AddressList;
		IPAddress[] array = addresses;
		foreach (IPAddress address in array)
		{
			if (address.AddressFamily == addressFamily)
			{
				return address;
			}
		}
		return addresses[0];
	}

	private byte[] UserIdentificationData()
	{
		using MemoryStream result = new MemoryStream();
		string userString = Environment.GetEnvironmentVariable("USERNAME") ?? Environment.GetEnvironmentVariable("USER") ?? string.Empty;
		byte[] user = Encoding.UTF8.GetBytes(userString);
		result.WriteByte(1);
		result.WriteByte((byte)user.Length);
		result.Write(user, 0, user.Length);
		byte[] host = Encoding.UTF8.GetBytes(Dns.GetHostName());
		result.WriteByte(4);
		result.WriteByte((byte)host.Length);
		result.Write(host, 0, host.Length);
		result.WriteByte(6);
		result.WriteByte(0);
		if (!string.IsNullOrEmpty(_userID))
		{
			_srp = new SrpClient();
			byte[] login = Encoding.UTF8.GetBytes(_userID);
			result.WriteByte(9);
			result.WriteByte((byte)login.Length);
			result.Write(login, 0, login.Length);
			byte[] pluginName2 = Encoding.ASCII.GetBytes("Srp");
			result.WriteByte(8);
			result.WriteByte((byte)pluginName2.Length);
			result.Write(pluginName2, 0, pluginName2.Length);
			result.WriteByte(10);
			result.WriteByte((byte)pluginName2.Length);
			result.Write(pluginName2, 0, pluginName2.Length);
			byte[] specificData2 = Encoding.ASCII.GetBytes(_srp.PublicKeyHex);
			WriteMultiPartHelper(result, 7, specificData2);
		}
		else
		{
			_sspi = new SspiHelper();
			byte[] pluginName = Encoding.ASCII.GetBytes("Win_Sspi");
			result.WriteByte(8);
			result.WriteByte((byte)pluginName.Length);
			result.Write(pluginName, 0, pluginName.Length);
			result.WriteByte(10);
			result.WriteByte((byte)pluginName.Length);
			result.Write(pluginName, 0, pluginName.Length);
			byte[] specificData = _sspi.InitializeClientSecurity();
			WriteMultiPartHelper(result, 7, specificData);
		}
		result.WriteByte(11);
		result.WriteByte(4);
		result.Write(new byte[4], 0, 4);
		return result.ToArray();
	}

	private XdrStream CreateXdrStream(bool compression)
	{
		return new XdrStream(_networkStream, _characterSet, compression, ownsStream: false);
	}

	public static IResponse ProcessOperation(int operation, XdrStream xdr)
	{
		return operation switch
		{
			9 => new GenericResponse(xdr.ReadInt32(), xdr.ReadInt64(), xdr.ReadBuffer(), xdr.ReadStatusVector()), 
			66 => new FetchResponse(xdr.ReadInt32(), xdr.ReadInt32()), 
			78 => new SqlResponse(xdr.ReadInt32()), 
			90 => new AuthResponse(xdr.ReadBuffer()), 
			_ => null, 
		};
	}

	private static void WriteMultiPartHelper(Stream stream, byte code, byte[] data)
	{
		int part = 0;
		for (int i = 0; i < data.Length; i += 254)
		{
			stream.WriteByte(code);
			int length = Math.Min(data.Length - i, 254);
			stream.WriteByte((byte)(length + 1));
			stream.WriteByte((byte)part);
			stream.Write(data, i, length);
			part++;
		}
	}
}
