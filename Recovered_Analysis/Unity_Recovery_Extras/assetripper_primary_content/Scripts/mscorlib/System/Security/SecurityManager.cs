namespace System.Security;

public static class SecurityManager
{
	[Obsolete]
	public static bool SecurityEnabled => false;

	internal static bool CheckElevatedPermissions()
	{
		return false;
	}

	internal static void EnsureElevatedPermissions()
	{
	}
}
