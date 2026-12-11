namespace Microsoft.Win32;

internal static class Win32Native
{
	internal class WIN32_FIND_DATA
	{
		internal int dwFileAttributes;

		internal string cFileName;
	}

	public static string GetMessage(int hr)
	{
		return null;
	}

	public static int MakeHRFromErrorCode(int errorCode)
	{
		return 0;
	}
}
