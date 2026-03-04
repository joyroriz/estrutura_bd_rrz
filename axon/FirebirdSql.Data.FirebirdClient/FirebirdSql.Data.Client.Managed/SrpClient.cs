using System;
using System.Globalization;
using System.Linq;
using System.Numerics;
using System.Security.Cryptography;
using System.Text;
using FirebirdSql.Data.Common;

namespace FirebirdSql.Data.Client.Managed;

internal sealed class SrpClient
{
	public const string PluginName = "Srp";

	private const int SRP_KEY_SIZE = 128;

	private const int SRP_SALT_SIZE = 32;

	private static readonly BigInteger N = BigInteger.Parse("00E67D2E994B2F900C3F41F08F5BB2627ED0D49EE1FE767A52EFCD565CD6E768812C3E1E9CE8F0A8BEA6CB13CD29DDEBF7A96D4A93B55D488DF099A15C89DCB0640738EB2CBDD9A8F7BAB561AB1B0DC1C6CDABF303264A08D1BCA932D1F1EE428B619D970F342ABA9A65793B8B2F041AE5364350C16F735F56ECBCA87BD57B29E7", NumberStyles.HexNumber);

	private static readonly BigInteger g = new BigInteger(2);

	private static readonly BigInteger k = BigInteger.Parse("1277432915985975349439481660349303019122249719989");

	private static readonly byte[] SEPARATOR_BYTES = Encoding.UTF8.GetBytes(":");

	public BigInteger PublicKey { get; }

	public string PublicKeyHex => Pad(PublicKey).ToHexString();

	public BigInteger PrivateKey { get; }

	public byte[] Proof { get; private set; }

	public byte[] SessionKey { get; private set; }

	public SrpClient()
	{
		PrivateKey = GetSecret();
		PublicKey = BigInteger.ModPow(g, PrivateKey, N);
	}

	public byte[] ClientProof(string user, string password, byte[] salt, BigInteger serverPublicKey)
	{
		byte[] K = GetClientSessionKey(user, password, salt, serverPublicKey);
		BigInteger n1 = BigIntegerFromByteArray(ComputeHash(BigIntegerToByteArray(N)));
		BigInteger n2 = BigIntegerFromByteArray(ComputeHash(BigIntegerToByteArray(g)));
		n1 = BigInteger.ModPow(n1, n2, N);
		n2 = BigIntegerFromByteArray(ComputeHash(Encoding.UTF8.GetBytes(user.ToUpper())));
		byte[] M = ComputeHash(BigIntegerToByteArray(n1), BigIntegerToByteArray(n2), salt, BigIntegerToByteArray(PublicKey), BigIntegerToByteArray(serverPublicKey), K);
		SessionKey = K;
		Proof = M;
		return Proof;
	}

	public byte[] ClientProof(string user, string password, byte[] authData)
	{
		int saltLength = authData[0] + authData[1] * 256;
		byte[] salt = new byte[saltLength];
		Array.Copy(authData, 2, salt, 0, saltLength);
		int serverKeyStart = saltLength + 4;
		int serverKeyLength = authData.Length - saltLength - 4;
		byte[] hexServerPublicKey = new byte[serverKeyLength];
		Array.Copy(authData, serverKeyStart, hexServerPublicKey, 0, serverKeyLength);
		string hexServerPublicKeyString = Encoding.UTF8.GetString(hexServerPublicKey);
		BigInteger serverPublicKey = BigInteger.Parse($"00{hexServerPublicKeyString}", NumberStyles.HexNumber);
		return ClientProof(user.ToUpper(), password, salt, serverPublicKey);
	}

	public Tuple<BigInteger, BigInteger> ServerSeed(string user, string password, byte[] salt)
	{
		BigInteger v = BigInteger.ModPow(g, GetUserHash(user, password, salt), N);
		BigInteger b = GetSecret();
		BigInteger gb = BigInteger.ModPow(g, b, N);
		BigInteger.DivRem(k * v, N, out var kv);
		BigInteger.DivRem(BigInteger.Add(kv, gb), N, out var B);
		return Tuple.Create(B, b);
	}

	public byte[] GetServerSessionKey(string user, string password, byte[] salt, BigInteger A, BigInteger B, BigInteger b)
	{
		BigInteger u = GetScramble(A, B);
		BigInteger vu = BigInteger.ModPow(BigInteger.ModPow(g, GetUserHash(user, password, salt), N), u, N);
		BigInteger.DivRem(A * vu, N, out var Avu);
		BigInteger sessionSecret = BigInteger.ModPow(Avu, b, N);
		return ComputeHash(BigIntegerToByteArray(sessionSecret));
	}

	public byte[] GetSalt()
	{
		return GetRandomBytes(32);
	}

	private BigInteger GetSecret()
	{
		return new BigInteger(GetRandomBytes(16).Concat(new byte[1]).ToArray());
	}

	private byte[] GetClientSessionKey(string user, string password, byte[] salt, BigInteger serverPublicKey)
	{
		BigInteger scramble = GetScramble(PublicKey, serverPublicKey);
		BigInteger x = GetUserHash(user, password, salt);
		BigInteger gx = BigInteger.ModPow(g, x, N);
		BigInteger.DivRem(k * gx, N, out var kgx);
		BigInteger Bkgx = serverPublicKey - kgx;
		if (Bkgx < 0L)
		{
			Bkgx += N;
		}
		BigInteger.DivRem(Bkgx, N, out var diff);
		BigInteger.DivRem(scramble * x, N, out var ux);
		BigInteger.DivRem(PrivateKey + ux, N, out var aux);
		BigInteger sessionSecret = BigInteger.ModPow(diff, aux, N);
		return ComputeHash(BigIntegerToByteArray(sessionSecret));
	}

	private static BigInteger GetUserHash(string user, string password, byte[] salt)
	{
		byte[] userBytes = Encoding.UTF8.GetBytes(user.ToUpper());
		byte[] passwordBytes = Encoding.UTF8.GetBytes(password);
		byte[] hash1 = ComputeHash(userBytes, SEPARATOR_BYTES, passwordBytes);
		return BigIntegerFromByteArray(ComputeHash(salt, hash1));
	}

	private static BigInteger BigIntegerFromByteArray(byte[] b)
	{
		return new BigInteger(b.Reverse().Concat(new byte[1]).ToArray());
	}

	private static byte[] BigIntegerToByteArray(BigInteger n)
	{
		return n.ToByteArray().Reverse().SkipWhile((byte e, int i) => i == 0 && e == 0)
			.ToArray();
	}

	private static byte[] FromHexString(string s)
	{
		return (from i in Enumerable.Range(0, s.Length / 2)
			select Convert.ToByte(s.Substring(i * 2, 2), 16)).ToArray();
	}

	private static byte[] ComputeHash(params byte[][] ba)
	{
		using SHA1 hash = SHA1.Create();
		return hash.ComputeHash(ba.SelectMany((byte[] x) => x).ToArray());
	}

	private static byte[] Pad(BigInteger n)
	{
		byte[] bn = BigIntegerToByteArray(n);
		return bn.SkipWhile((byte _, int i) => i < bn.Length - 128).ToArray();
	}

	private static BigInteger GetScramble(BigInteger x, BigInteger y)
	{
		return BigIntegerFromByteArray(ComputeHash(Pad(x), Pad(y)));
	}

	private static byte[] GetRandomBytes(int count)
	{
		byte[] result = new byte[count];
		using RandomNumberGenerator random = RandomNumberGenerator.Create();
		random.GetBytes(result);
		return result;
	}
}
