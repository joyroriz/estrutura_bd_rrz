using System.Collections.Generic;

namespace FirebirdSql.Data.Client.Managed;

internal static class ProtocolsSupported
{
	internal class Protocol
	{
		public int Version { get; }

		public int MinPType { get; }

		public int MaxPType { get; }

		public Protocol(int version, int minPType, int maxPType)
		{
			Version = version;
			MinPType = minPType;
			MaxPType = maxPType;
		}
	}

	public static ICollection<Protocol> Get(bool compression)
	{
		return new Protocol[4]
		{
			new Protocol(10, 2, 3),
			new Protocol(32779, 2, 5),
			new Protocol(32780, 2, 5),
			new Protocol(32781, 2, 5 | (compression ? 256 : 0))
		};
	}
}
