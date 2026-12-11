namespace System.Net;

public static class Dns
{
	private static bool GetHostByName_internal(string host, out string h_name, out string[] h_aliases, out string[] h_addr_list, int hint)
	{
		h_name = null;
		h_aliases = null;
		h_addr_list = null;
		return false;
	}

	private static bool GetHostByAddr_internal(string addr, out string h_name, out string[] h_aliases, out string[] h_addr_list, int hint)
	{
		h_name = null;
		h_aliases = null;
		h_addr_list = null;
		return false;
	}

	private static bool GetHostName_internal(out string h_name)
	{
		h_name = null;
		return false;
	}

	private static void Error_11001(string hostName)
	{
	}

	private static IPHostEntry hostent_to_IPHostEntry(string originalHostName, string h_name, string[] h_aliases, string[] h_addrlist)
	{
		return null;
	}

	private static IPHostEntry GetHostByAddressFromString(string address, bool parse)
	{
		return null;
	}

	public static IPHostEntry GetHostEntry(string hostNameOrAddress)
	{
		return null;
	}

	public static IPHostEntry GetHostEntry(IPAddress address)
	{
		return null;
	}

	[Obsolete]
	public static IPHostEntry GetHostByName(string hostName)
	{
		return null;
	}

	public static string GetHostName()
	{
		return null;
	}
}
