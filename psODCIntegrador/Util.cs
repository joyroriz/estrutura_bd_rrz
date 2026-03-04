using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Management;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using Microsoft.Win32;
using psODCIntegrador.webserviceODC;

namespace psODCIntegrador;

public static class Util
{
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
	private class MEMORYSTATUSEX
	{
		public uint dwLength;

		public uint dwMemoryLoad;

		public ulong ullTotalPhys;

		public ulong ullAvailPhys;

		public ulong ullTotalPageFile;

		public ulong ullAvailPageFile;

		public ulong ullTotalVirtual;

		public ulong ullAvailVirtual;

		public ulong ullAvailExtendedVirtual;

		public MEMORYSTATUSEX()
		{
			dwLength = (uint)Marshal.SizeOf(this);
		}
	}

	public static bool ativaProxy = false;

	public static string servidorProxy = "";

	public static string usuarioProxy = "";

	public static string senhaProxy = "";

	public static string dominioProxy = "";

	private static byte[] bIV = new byte[16]
	{
		80, 8, 241, 221, 222, 60, 242, 24, 68, 116,
		25, 44, 83, 73, 171, 188
	};

	private const string cryptoKey = "Q3JpcHRvZ3JhZmlhcyBjb20gUmluamRhZWwgLyBBRVM=";

	public static string LinhaDigitavel(string barra)
	{
		try
		{
			string text = barra.Replace("[^0-9]", "");
			if (text.Length != 44)
			{
				return null;
			}
			string text2 = text.Substring(0, 4) + text.Substring(19, 1) + "." + text.Substring(20, 4);
			string text3 = text.Substring(24, 5) + "." + text.Substring(29, 5);
			string text4 = text.Substring(34, 5) + "." + text.Substring(39, 5);
			string text5 = text.Substring(4, 1);
			string text6 = text.Substring(5, 14);
			int num = DigitoModulo11(text.Substring(0, 4) + text.Substring(5, 39));
			if (num == 0)
			{
				num = 1;
			}
			if (num != Convert.ToInt32(text5))
			{
				return null;
			}
			return text2 + DigitoModulo10(text2) + " " + text3 + DigitoModulo10(text3) + " " + text4 + DigitoModulo10(text4) + " " + text5 + " " + text6;
		}
		catch
		{
			return "";
		}
	}

	public static int DigitoModulo10(string numero)
	{
		numero = SomenteNumeros(numero.Replace("[^0-9]", ""));
		int num = 0;
		int num2 = 2;
		int num3 = 0;
		while (num3 >= 0)
		{
			int num4 = Convert.ToInt32(numero.Substring(num3, 1)) * num2;
			if (num4 >= 10)
			{
				num4 = 1 + (num4 - 10);
			}
			num += num4;
			num2 = ((num2 == 2) ? 1 : 2);
			num3++;
			if (num3 == numero.Length - 1)
			{
				break;
			}
		}
		int num5 = 10 - num % 10;
		if (num5 == 10)
		{
			num5 = 0;
		}
		return num5;
	}

	public static int DigitoModulo11(string strText)
	{
		int[] array = new int[16]
		{
			2, 3, 4, 5, 6, 7, 8, 9, 2, 3,
			4, 5, 6, 7, 8, 9
		};
		int num = 0;
		int num2 = 0;
		for (int num3 = strText.Length - 1; num3 >= 0; num3--)
		{
			num += Convert.ToInt32(strText[num3].ToString()) * array[num2];
			num2++;
			if (num2 == 8)
			{
				num2 = 0;
			}
		}
		int num4 = num * 10 % 11;
		int num5 = num4;
		if (num5 >= 10)
		{
			num5 = 0;
		}
		return num5;
	}

	public static int FatorVencimento(DateTime vencimento)
	{
		string text = vencimento.ToShortDateString();
		string[] array = text.Split('/');
		DateTime dateTime = new DateTime(int.Parse(array[2]), int.Parse(array[1]), int.Parse(array[0]));
		DateTime dateTime2 = new DateTime(1997, 10, 7);
		return (dateTime - dateTime2).Days;
	}

	public static DateTime DataHoraAtual()
	{
		Thread.CurrentThread.CurrentCulture = new CultureInfo("pt-BR");
		Thread.CurrentThread.CurrentUICulture = new CultureInfo("pt-BR");
		DateTime now = DateTime.Now;
		try
		{
			return GetNetworkTime();
		}
		catch
		{
			try
			{
				return GetNetworkTime("pool.ntp.org");
			}
			catch
			{
				try
				{
					atualizacao atualizacao = new atualizacao();
					string value = atualizacao.DataHoraServidor();
					return Convert.ToDateTime(value);
				}
				catch
				{
					return DateTime.Now;
				}
			}
		}
	}

	public static DateTime GetNetworkTime(string ntpServer = "time.windows.com")
	{
		byte[] array = new byte[48];
		array[0] = 27;
		IPAddress[] addressList = Dns.GetHostEntry(ntpServer).AddressList;
		IPEndPoint remoteEP = new IPEndPoint(addressList[0], 123);
		using (Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp))
		{
			socket.Connect(remoteEP);
			socket.ReceiveTimeout = 3000;
			socket.Send(array);
			socket.Receive(array);
			socket.Close();
		}
		ulong x = BitConverter.ToUInt32(array, 40);
		ulong x2 = BitConverter.ToUInt32(array, 44);
		x = SwapEndianness(x);
		x2 = SwapEndianness(x2);
		ulong num = x * 1000 + x2 * 1000 / 4294967296uL;
		return new DateTime(1900, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddMilliseconds((long)num).ToLocalTime();
	}

	private static uint SwapEndianness(ulong x)
	{
		return (uint)(((x & 0xFF) << 24) + ((x & 0xFF00) << 8) + ((x & 0xFF0000) >> 8) + ((x & 0xFF000000u) >> 24));
	}

	public static string FormataBanco(this string texto, int tamanho, string tipo = "S", bool removerCaracteresEspeciais = true)
	{
		return Formata(texto, tamanho, tipo, removerCaracteresEspeciais);
	}

	public static string Formata(string texto, int tamanho, string tipo = "S", bool removerCaracteresEspeciais = true)
	{
		if (string.IsNullOrEmpty(texto))
		{
			texto = "";
		}
		if (removerCaracteresEspeciais)
		{
			texto = RemoveCaracteres(texto);
		}
		if (texto.Length > tamanho)
		{
			texto = texto.Substring(0, tamanho);
			return texto;
		}
		string text = "";
		if (tipo == "S")
		{
			for (int i = texto.Length; i < tamanho; i++)
			{
				texto += " ";
			}
		}
		else
		{
			for (int j = texto.Length; j < tamanho; j++)
			{
				text += "0";
			}
			texto = text + texto;
		}
		return texto;
	}

	public static string RemoveCaracteres(string texto, bool convertParaMaiusculo = false)
	{
		if (convertParaMaiusculo)
		{
			texto = texto.ToUpper();
		}
		texto = texto.Replace("á", "a").Replace("é", "e").Replace("í", "i")
			.Replace("ó", "o")
			.Replace("ú", "u");
		texto = texto.Replace("Á", "A").Replace("É", "E").Replace("Í", "I")
			.Replace("Ó", "O")
			.Replace("Ú", "U");
		texto = texto.Replace("à", "a").Replace("è", "e").Replace("ì", "i")
			.Replace("ò", "o")
			.Replace("ù", "u");
		texto = texto.Replace("À", "A").Replace("È", "E").Replace("Ì", "I")
			.Replace("Ò", "O")
			.Replace("Ù", "U");
		texto = texto.Replace("â", "a").Replace("ê", "e").Replace("î", "i")
			.Replace("ô", "o")
			.Replace("û", "u");
		texto = texto.Replace("Â", "A").Replace("Ê", "E").Replace("Î", "I")
			.Replace("Ô", "O")
			.Replace("Û", "U");
		texto = texto.Replace("ä", "a").Replace("ë", "e").Replace("ï", "i")
			.Replace("ö", "o")
			.Replace("ü", "u");
		texto = texto.Replace("Ä", "A").Replace("Ë", "E").Replace("Ï", "I")
			.Replace("Ö", "O")
			.Replace("Ü", "U");
		texto = texto.Replace("Ã", "A").Replace("ã", "a").Replace("Õ", "O")
			.Replace("õ", "o")
			.Replace("Ç", "C")
			.Replace("ç", "c");
		texto = texto.Replace('\t', ' ');
		texto = Regex.Replace(texto, "[^a-zA-Z0-9\\.\\,\\:\\;\\?\\@\\[\\]\\-\\{\\}\\<\\>\\=\\!\\#\\$\\%\\&\\(\\)\\*\\/+_\\s]", string.Empty);
		return texto;
	}

	public static string FormataCPFCNPJ(string doc)
	{
		doc = SomenteNumeros(doc);
		string text = "";
		if (doc.Length == 14)
		{
			text = Convert.ToUInt64(doc).ToString("00\\.000\\.000\\/0000\\-00");
		}
		else if (doc.Length < 14)
		{
			text = Convert.ToUInt64(doc).ToString("000\\.000\\.000\\-00");
		}
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		return doc;
	}

	public static string ToSha1(this string str, string salt = null)
	{
		SHA1CryptoServiceProvider sHA1CryptoServiceProvider = new SHA1CryptoServiceProvider();
		if (!string.IsNullOrEmpty(salt))
		{
			str += salt;
		}
		byte[] array = sHA1CryptoServiceProvider.ComputeHash(Encoding.UTF8.GetBytes(str));
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < array.Length; i++)
		{
			stringBuilder.Append(array[i].ToString("x2"));
		}
		return stringBuilder.ToString();
	}

	public static string GetVersionTeamViewer()
	{
		try
		{
			string name = (Environment.Is64BitOperatingSystem ? "SOFTWARE\\Wow6432Node\\TeamViewer" : "SOFTWARE\\TeamViewer");
			RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(name);
			if (registryKey == null)
			{
				return "00";
			}
			object value = registryKey.GetValue("Version");
			if (value != null)
			{
				return value.ToString();
			}
			foreach (string item in registryKey.GetSubKeyNames().Reverse())
			{
				value = registryKey.OpenSubKey(item).GetValue("Version");
				if (value != null)
				{
					return value.ToString();
				}
			}
			return "00";
		}
		catch
		{
			return "00";
		}
	}

	[DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool GlobalMemoryStatusEx([In][Out] MEMORYSTATUSEX lpBuffer);

	public static atualizacao webServiceGenerico(string Unidade)
	{
		atualizacao atualizacao = new atualizacao();
		atualizacao.Timeout = 960000;
		ValidationSoapHeader validationSoapHeader = new ValidationSoapHeader();
		atualizacao.Url = "http://integradorodc.pontualsistemas.net.br/atualizacao.asmx";
		validationSoapHeader.UnidadeLogada = Unidade;
		if (ativaProxy)
		{
			WebProxy webProxy = new WebProxy();
			Uri uri2 = (webProxy.Address = new Uri(servidorProxy));
			if (dominioProxy != "")
			{
				webProxy.Credentials = new NetworkCredential(usuarioProxy, senhaProxy, dominioProxy);
			}
			else
			{
				webProxy.Credentials = new NetworkCredential(usuarioProxy, senhaProxy);
			}
			atualizacao.Proxy = webProxy;
		}
		string text = atualizacao.DataHoraServidor();
		string text2 = Convert.ToDateTime(text, new CultureInfo("pt-BR")).Second.ToString();
		validationSoapHeader.ChaveAcesso = Encrypt(text, text2);
		validationSoapHeader.Sec = text2;
		atualizacao.ValidationSoapHeaderValue = validationSoapHeader;
		return atualizacao;
	}

	public static string Encrypt(string text, string ChavedeCriptografia = "")
	{
		try
		{
			if (!string.IsNullOrEmpty(ChavedeCriptografia))
			{
				if (isNumeric(ChavedeCriptografia.Replace(",", "")) && ChavedeCriptografia.Contains(","))
				{
					for (int i = 0; i < 16; i++)
					{
						bIV[i] = Convert.ToByte(ChavedeCriptografia.Split(',')[i]);
					}
				}
				else
				{
					if (ChavedeCriptografia.Length < 16)
					{
						ChavedeCriptografia += "000000000000000000";
					}
					ChavedeCriptografia = ChavedeCriptografia.Substring(0, 16);
					bIV = Encoding.ASCII.GetBytes(ChavedeCriptografia);
				}
				Rfc2898DeriveBytes rfc2898DeriveBytes = new Rfc2898DeriveBytes(ChavedeCriptografia, bIV);
				ChavedeCriptografia = Convert.ToBase64String(rfc2898DeriveBytes.Salt);
			}
			string text2 = ChavedeCriptografia;
			string s = "Q3JpcHRvZ3JhZmlhcyBjb20gUmluamRhZWwgLyBBRVM=";
			if (!string.IsNullOrEmpty(text2))
			{
				s = text2;
			}
			if (!string.IsNullOrEmpty(text))
			{
				byte[] rgbKey = Convert.FromBase64String(s);
				byte[] bytes = new UTF8Encoding().GetBytes(text);
				Rijndael rijndael = new RijndaelManaged();
				rijndael.KeySize = 256;
				MemoryStream memoryStream = new MemoryStream();
				CryptoStream cryptoStream = new CryptoStream(memoryStream, rijndael.CreateEncryptor(rgbKey, bIV), CryptoStreamMode.Write);
				cryptoStream.Write(bytes, 0, bytes.Length);
				cryptoStream.FlushFinalBlock();
				return Convert.ToBase64String(memoryStream.ToArray());
			}
			return null;
		}
		catch (Exception innerException)
		{
			throw new ApplicationException("Erro ao criptografar", innerException);
		}
	}

	public static string Decrypt(string text, string ChavedeCriptografia = "")
	{
		try
		{
			if (!string.IsNullOrEmpty(ChavedeCriptografia))
			{
				if (isNumeric(ChavedeCriptografia.Replace(",", "")) && ChavedeCriptografia.Contains(","))
				{
					for (int i = 0; i < 16; i++)
					{
						bIV[i] = Convert.ToByte(ChavedeCriptografia.Split(',')[i]);
					}
				}
				else
				{
					if (ChavedeCriptografia.Length < 16)
					{
						ChavedeCriptografia += "000000000000000000";
					}
					ChavedeCriptografia = ChavedeCriptografia.Substring(0, 16);
					bIV = Encoding.ASCII.GetBytes(ChavedeCriptografia);
				}
				Rfc2898DeriveBytes rfc2898DeriveBytes = new Rfc2898DeriveBytes(ChavedeCriptografia, bIV);
				ChavedeCriptografia = Convert.ToBase64String(rfc2898DeriveBytes.Salt);
			}
			string text2 = ChavedeCriptografia;
			string s = "Q3JpcHRvZ3JhZmlhcyBjb20gUmluamRhZWwgLyBBRVM=";
			if (!string.IsNullOrEmpty(text2))
			{
				s = text2;
			}
			if (!string.IsNullOrEmpty(text))
			{
				byte[] rgbKey = Convert.FromBase64String(s);
				byte[] array = Convert.FromBase64String(text);
				Rijndael rijndael = new RijndaelManaged();
				rijndael.KeySize = 256;
				MemoryStream memoryStream = new MemoryStream();
				using CryptoStream cryptoStream = new CryptoStream(memoryStream, rijndael.CreateDecryptor(rgbKey, bIV), CryptoStreamMode.Write);
				cryptoStream.Write(array, 0, array.Length);
				cryptoStream.FlushFinalBlock();
				UTF8Encoding uTF8Encoding = new UTF8Encoding();
				return uTF8Encoding.GetString(memoryStream.ToArray());
			}
			return null;
		}
		catch (Exception innerException)
		{
			throw new ApplicationException("Erro ao descriptografar", innerException);
		}
	}

	public static string NomeArquivo(string arquivo, bool MantemExtensao = true)
	{
		try
		{
			string[] array = arquivo.Split('\\');
			arquivo = array[array.Count() - 1];
			if (arquivo.Contains(".") && !MantemExtensao)
			{
				array = arquivo.Split('.');
				arquivo = "";
				for (int i = 0; i < array.Count() - 1; i++)
				{
					arquivo += array[i].ToString();
				}
			}
			return arquivo;
		}
		catch
		{
			return arquivo;
		}
	}

	public static string SomenteNumeros(string numero, bool pararEncotroTexto = false)
	{
		try
		{
			string text = "";
			if (numero == null)
			{
				return "";
			}
			if (numero.Trim() == "")
			{
				return "";
			}
			int result = 0;
			for (int i = 0; i < numero.Length; i++)
			{
				if (int.TryParse(numero.Substring(i, 1), out result))
				{
					text += numero.Substring(i, 1);
				}
				else if (pararEncotroTexto)
				{
					break;
				}
			}
			return text;
		}
		catch
		{
			return "";
		}
	}

	public static bool isNumeric(string numero)
	{
		try
		{
			if (numero.Trim() == "")
			{
				return false;
			}
			int result = 0;
			for (int i = 0; i < numero.Length; i++)
			{
				if (!int.TryParse(numero.Substring(i, 1), out result))
				{
					return false;
				}
			}
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	public static string PegarIPInterno(StreamWriter wr = null)
	{
		wr?.WriteLine("Pegando IP Interno");
		string text = "";
		string text2 = "";
		string text3 = "";
		try
		{
			text = Dns.GetHostName();
		}
		catch
		{
		}
		try
		{
			IPAddress[] hostAddresses = Dns.GetHostAddresses(text);
			for (int i = 0; i < hostAddresses.Length; i++)
			{
				text2 = text2 + "|" + hostAddresses[i].ToString();
			}
			if (text2.Length > 0)
			{
				text2 = text2.Substring(1, text2.Length - 1);
			}
		}
		catch
		{
		}
		try
		{
			text3 = Environment.UserName;
		}
		catch
		{
		}
		return text + "§" + text2 + "§" + text3;
	}

	public static string DadosLog(string pasta, StreamWriter wr = null)
	{
		string text = "";
		try
		{
			text = Environment.OSVersion.ToString();
		}
		catch
		{
		}
		wr?.WriteLine("NomeOK");
		return PegarIPInterno(wr) + "§" + PegarIPExterno(wr) + "§" + text + "§" + PegarMemoria(wr) + "§" + PegarProcessador(wr) + "§" + PegarDisco(wr) + "§" + DateTime.Now.ToString() + "§" + PegarTipoConexao(wr) + "§" + PegarTempoAtividade(wr) + "§§" + PegarTamanhoDados(pasta, wr);
	}

	public static string PegarIPExterno(StreamWriter wr = null)
	{
		wr?.WriteLine("Pegando IP Externo");
		try
		{
			WebRequest webRequest = WebRequest.Create(new Uri("http://checkip.dyndns.org"));
			webRequest.Method = "GET";
			if (ativaProxy)
			{
				WebProxy webProxy = new WebProxy();
				Uri uri2 = (webProxy.Address = new Uri(servidorProxy));
				if (dominioProxy != "")
				{
					webProxy.Credentials = new NetworkCredential(usuarioProxy, senhaProxy, dominioProxy);
				}
				else
				{
					webProxy.Credentials = new NetworkCredential(usuarioProxy, senhaProxy);
				}
				webRequest.Proxy = webProxy;
			}
			WebResponse response = webRequest.GetResponse();
			Stream responseStream = response.GetResponseStream();
			byte[] array = new byte[response.ContentLength];
			responseStream.Read(array, 0, (int)response.ContentLength);
			string @string = Encoding.UTF8.GetString(array);
			string text = @string.Substring(@string.IndexOf("Current IP Address:"), @string.Length - @string.IndexOf("Current IP Address:")).Trim();
			string text2 = "";
			string text3 = text.Split(':')[1].Trim();
			for (int i = 0; i < text.Length; i++)
			{
				if (isNumeric(text3[i].ToString()) || text3[i].ToString() == ".")
				{
					text2 += text3[i];
					continue;
				}
				try
				{
					IPAddress iPAddress = IPAddress.Parse(text2);
				}
				catch
				{
					text2 = "";
					continue;
				}
				break;
			}
			if (text2 == "")
			{
				text2 = text;
			}
			return text2;
		}
		catch (Exception)
		{
			return "";
		}
	}

	public static string PegarMemoria(StreamWriter wr = null)
	{
		wr?.WriteLine("Pegando Memória");
		try
		{
			MEMORYSTATUSEX mEMORYSTATUSEX = new MEMORYSTATUSEX();
			string result = "";
			if (GlobalMemoryStatusEx(mEMORYSTATUSEX))
			{
				uint dwLength = mEMORYSTATUSEX.dwLength;
				uint dwMemoryLoad = mEMORYSTATUSEX.dwMemoryLoad;
				ulong ullTotalPhys = mEMORYSTATUSEX.ullTotalPhys;
				ulong ullAvailPhys = mEMORYSTATUSEX.ullAvailPhys;
				ulong ullTotalPageFile = mEMORYSTATUSEX.ullTotalPageFile;
				ulong ullAvailPageFile = mEMORYSTATUSEX.ullAvailPageFile;
				ulong ullTotalVirtual = mEMORYSTATUSEX.ullTotalVirtual;
				ulong ullAvailVirtual = mEMORYSTATUSEX.ullAvailVirtual;
				ulong ullAvailExtendedVirtual = mEMORYSTATUSEX.ullAvailExtendedVirtual;
				decimal num = (decimal)ullTotalPhys / 1073741824m;
				decimal num2 = (decimal)ullAvailPhys / 1073741824m;
				decimal num3 = num - num2;
				result = "Memória Total: " + num.ToString("N1") + "GB - Uso: " + num3.ToString("N1") + "GB - Disponível: " + num2.ToString("N1");
			}
			return result;
		}
		catch
		{
			return "";
		}
	}

	public static string PegarProcessador(StreamWriter wr = null)
	{
		wr?.WriteLine("Pegando Processador");
		try
		{
			string text = "";
			using (ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("select * from Win32_Processor"))
			{
				using (new ManagementObjectSearcher("select * from Win32_ComputerSystem"))
				{
					using (new ManagementObjectSearcher("select * from Win32_PhysicalMemory"))
					{
						foreach (ManagementObject item in managementObjectSearcher.Get())
						{
							foreach (PropertyData property in item.Properties)
							{
								if (property.Name.ToLower() == "addresswidth" && !string.IsNullOrEmpty(property.Value.ToString()))
								{
									text = text + property.Name + " = " + property.Value.ToString() + Environment.NewLine;
								}
								if (property.Name.ToLower() == "caption" && !string.IsNullOrEmpty(property.Value.ToString()))
								{
									text = text + property.Name + " = " + property.Value.ToString() + Environment.NewLine;
								}
								if (property.Name.ToLower() == "description" && !string.IsNullOrEmpty(property.Value.ToString()))
								{
									text = text + property.Name + " = " + property.Value.ToString() + Environment.NewLine;
								}
								if (property.Name.ToLower() == "l2cachesize" && !string.IsNullOrEmpty(property.Value.ToString()))
								{
									text = text + property.Name + " = " + property.Value.ToString() + Environment.NewLine;
								}
								if (property.Name.ToLower() == "l3cachesize" && !string.IsNullOrEmpty(property.Value.ToString()))
								{
									text = text + property.Name + " = " + property.Value.ToString() + Environment.NewLine;
								}
								if (property.Name.ToLower() == "manufacturer" && !string.IsNullOrEmpty(property.Value.ToString()))
								{
									text = text + property.Name + " = " + property.Value.ToString() + Environment.NewLine;
								}
								if (property.Name.ToLower() == "maxclockspeed" && !string.IsNullOrEmpty(property.Value.ToString()))
								{
									text = text + property.Name + " = " + property.Value.ToString() + Environment.NewLine;
								}
								if (property.Name.ToLower() == "name" && !string.IsNullOrEmpty(property.Value.ToString()))
								{
									text = text + property.Name + " = " + property.Value.ToString() + Environment.NewLine;
								}
								if (property.Name.ToLower() == "numberofcores" && !string.IsNullOrEmpty(property.Value.ToString()))
								{
									text = text + property.Name + " = " + property.Value.ToString() + Environment.NewLine;
								}
								if (property.Name.ToLower() == "numberofenabledcore" && !string.IsNullOrEmpty(property.Value.ToString()))
								{
									text = text + property.Name + " = " + property.Value.ToString() + Environment.NewLine;
								}
								if (property.Name.ToLower() == "numberoflogicalprocessors" && !string.IsNullOrEmpty(property.Value.ToString()))
								{
									text = text + property.Name + " = " + property.Value.ToString() + Environment.NewLine;
								}
								if (property.Name.ToLower() == "status" && !string.IsNullOrEmpty(property.Value.ToString()))
								{
									text = text + property.Name + " = " + property.Value.ToString() + Environment.NewLine;
								}
								if (property.Name.ToLower() == "threadcount" && !string.IsNullOrEmpty(property.Value.ToString()))
								{
									text = text + property.Name + " = " + property.Value.ToString() + Environment.NewLine;
								}
								if (property.Name.ToLower() == "version" && !string.IsNullOrEmpty(property.Value.ToString()))
								{
									text = text + property.Name + " = " + property.Value.ToString() + Environment.NewLine;
								}
								if (property.Name.ToLower() == "virtualizationfirmwareenabled" && !string.IsNullOrEmpty(property.Value.ToString()))
								{
									text = text + property.Name + " = " + property.Value.ToString() + Environment.NewLine;
								}
								if (property.Name.ToLower() == "vmmonitormodeextensions" && !string.IsNullOrEmpty(property.Value.ToString()))
								{
									text = text + property.Name + " = " + property.Value.ToString() + Environment.NewLine;
								}
							}
						}
					}
				}
			}
			return text;
		}
		catch
		{
			return "";
		}
	}

	public static string PegarDisco(StreamWriter wr = null)
	{
		wr?.WriteLine("Pegando Disco");
		try
		{
			string text = "";
			DriveInfo[] drives = DriveInfo.GetDrives();
			DriveInfo[] array = drives;
			foreach (DriveInfo driveInfo in array)
			{
				if (driveInfo.IsReady)
				{
					decimal num = (decimal)driveInfo.TotalSize / 1073741824m;
					decimal num2 = (decimal)driveInfo.TotalFreeSpace / 1073741824m;
					decimal num3 = num - num2;
					text = text + "Disco: " + driveInfo.Name + Environment.NewLine + "Label: " + driveInfo.VolumeLabel + Environment.NewLine + "Formato: " + driveInfo.DriveFormat + Environment.NewLine + "Diretório Raiz: " + driveInfo.RootDirectory?.ToString() + Environment.NewLine + "Tamanho Disco: " + num.ToString("N1") + "GB" + Environment.NewLine + "Uso: " + num3.ToString("N1") + "GB" + Environment.NewLine + "Livre: " + num2.ToString("N1") + "GB" + Environment.NewLine + Environment.NewLine;
				}
				else
				{
					text = text + "Disco: " + driveInfo.Name + Environment.NewLine + Environment.NewLine;
				}
			}
			return text;
		}
		catch
		{
			return "";
		}
	}

	public static string PegarTipoConexao(StreamWriter wr = null)
	{
		wr?.WriteLine("Pegando Conexão");
		try
		{
			string text = "";
			NetworkInterface[] allNetworkInterfaces = NetworkInterface.GetAllNetworkInterfaces();
			NetworkInterface[] array = allNetworkInterfaces;
			foreach (NetworkInterface networkInterface in array)
			{
				IPInterfaceProperties iPProperties = networkInterface.GetIPProperties();
				text = text + "Adaptador: " + networkInterface.Description + Environment.NewLine + "Nome: " + networkInterface.Name + Environment.NewLine + " Tipo: " + networkInterface.NetworkInterfaceType.ToString() + Environment.NewLine + "Status: " + networkInterface.OperationalStatus.ToString() + Environment.NewLine + "Multicast: " + networkInterface.SupportsMulticast + Environment.NewLine + "Velocidade: " + ((networkInterface.Speed > 0) ? ((networkInterface.Speed / 1000 / 1000).ToString("N1") + "Mbps") : networkInterface.Speed.ToString()) + Environment.NewLine + "DNS suffix: " + iPProperties.DnsSuffix + Environment.NewLine + "DNS enabled: " + iPProperties.IsDnsEnabled + Environment.NewLine + "Dynamically configured DNS: " + iPProperties.IsDynamicDnsEnabled + Environment.NewLine + Environment.NewLine;
			}
			return text;
		}
		catch
		{
			return "";
		}
	}

	public static string PegarTempoAtividade(StreamWriter wr = null)
	{
		return "";
	}

	public static string PegarProcessos()
	{
		try
		{
			string text = "";
			Process[] processes = Process.GetProcesses();
			Process[] array = processes;
			foreach (Process process in array)
			{
				double num = -1.0;
				double num2 = -1.0;
				try
				{
					PerformanceCounter performanceCounter = new PerformanceCounter("Process", "% Processor Time", process.ProcessName, readOnly: true);
					num = Math.Round(performanceCounter.NextValue() / (float)Environment.ProcessorCount, 2);
				}
				catch
				{
				}
				try
				{
					PerformanceCounter performanceCounter2 = new PerformanceCounter("Process", "Private Bytes", process.ProcessName, readOnly: true);
					num2 = Math.Round(performanceCounter2.NextValue() / 1024f / 1024f, 2);
				}
				catch
				{
				}
				text = text + "Nome: " + process.ProcessName + " ID: " + process.Id + " Sessão: " + process.SessionId + " Threads: " + process.Threads.Count + ((num >= 0.0) ? (" Uso CPU: " + num + "%") : "") + ((num2 >= 0.0) ? (" Uso RAM: " + num2 + "MB") : "") + Environment.NewLine;
			}
			return text;
		}
		catch
		{
			return "";
		}
	}

	public static string PegarTamanhoDados(string pasta, StreamWriter wr = null)
	{
		wr?.WriteLine("Pegando Tamanho Dados");
		try
		{
			long num = 0L;
			DirectoryInfo directoryInfo = new DirectoryInfo(pasta);
			FileInfo[] files = directoryInfo.GetFiles();
			FileInfo[] array = files;
			foreach (FileInfo fileInfo in array)
			{
				if (fileInfo.Extension.ToLower() == ".fdb" || fileInfo.Extension.ToLower() == ".gdb" || fileInfo.Extension.ToLower().EndsWith("fdb") || fileInfo.Extension.ToLower().EndsWith("gdb"))
				{
					num += fileInfo.Length;
				}
			}
			return (num / 1024 / 1024).ToString("N1") + "MB";
		}
		catch
		{
			return "";
		}
	}

	public static string NomePC()
	{
		try
		{
			return Environment.MachineName;
		}
		catch
		{
			return "";
		}
	}
}
