namespace System.Security.Cryptography;

public class CryptoConfig
{
	public static bool AllowOnlyFipsAlgorithms => false;

	public static byte[] EncodeOID(string str)
	{
		return null;
	}

	private static byte[] EncodeLongNumber(long x)
	{
		return null;
	}

	public static void AddAlgorithm(Type algorithm, params string[] names)
	{
	}

	public static void AddOID(string oid, params string[] names)
	{
	}

	public static object CreateFromName(string name)
	{
		return null;
	}

	public static object CreateFromName(string name, params object[] args)
	{
		return null;
	}

	internal static string MapNameToOID(string name, object arg)
	{
		return null;
	}

	public static string MapNameToOID(string name)
	{
		return null;
	}
}
