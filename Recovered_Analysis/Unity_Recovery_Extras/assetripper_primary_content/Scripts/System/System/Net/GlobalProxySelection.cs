namespace System.Net;

[Obsolete]
public class GlobalProxySelection
{
	public static IWebProxy Select => null;

	public static IWebProxy GetEmptyWebProxy()
	{
		return null;
	}
}
