namespace System.Net.NetworkInformation;

public abstract class IPGlobalProperties
{
	private static bool PlatformNeedsLibCWorkaround { get; }

	public abstract string DomainName { get; }

	public static IPGlobalProperties GetIPGlobalProperties()
	{
		return null;
	}

	internal static IPGlobalProperties InternalGetIPGlobalProperties()
	{
		return null;
	}
}
