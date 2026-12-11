using System.Net.Sockets;

namespace System.Net;

[Serializable]
public class IPAddress
{
	public static readonly IPAddress Any;

	public static readonly IPAddress Loopback;

	public static readonly IPAddress Broadcast;

	public static readonly IPAddress None;

	internal const long LoopbackMask = 255L;

	internal long m_Address;

	[NonSerialized]
	internal string m_ToString;

	public static readonly IPAddress IPv6Any;

	public static readonly IPAddress IPv6Loopback;

	public static readonly IPAddress IPv6None;

	private AddressFamily m_Family;

	private ushort[] m_Numbers;

	private long m_ScopeId;

	private int m_HashCode;

	internal const int IPv4AddressBytes = 4;

	internal const int IPv6AddressBytes = 16;

	internal const int NumberOfLabels = 8;

	public AddressFamily AddressFamily => AddressFamily.Unspecified;

	public long ScopeId => 0L;

	public IPAddress(long newAddress)
	{
	}

	public IPAddress(byte[] address, long scopeid)
	{
	}

	private IPAddress(ushort[] address, uint scopeid)
	{
	}

	internal IPAddress(int newAddress)
	{
	}

	public static bool TryParse(string ipString, out IPAddress address)
	{
		address = null;
		return false;
	}

	public static IPAddress Parse(string ipString)
	{
		return null;
	}

	private static IPAddress InternalParse(string ipString, bool tryParse)
	{
		return null;
	}

	public byte[] GetAddressBytes()
	{
		return null;
	}

	public override string ToString()
	{
		return null;
	}

	public static bool IsLoopback(IPAddress address)
	{
		return false;
	}

	internal bool Equals(object comparandObj, bool compareScopeId)
	{
		return false;
	}

	public override bool Equals(object comparand)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public IPAddress MapToIPv6()
	{
		return null;
	}
}
