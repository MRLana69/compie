namespace System.Net;

internal struct IPv6AddressFormatter(ushort[] addr, long scopeId)
{
	private ushort[] address = null;

	private long scopeId = 0L;

	private static ushort SwapUShort(ushort number)
	{
		return 0;
	}

	private uint AsIPv4Int()
	{
		return 0u;
	}

	private bool IsIPv4Compatible()
	{
		return false;
	}

	private bool IsIPv4Mapped()
	{
		return false;
	}

	public override string ToString()
	{
		return null;
	}
}
