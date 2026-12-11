using System.Runtime.InteropServices;

namespace System;

internal static class Platform
{
	private static bool checkedOS;

	private static bool isMacOS;

	private static bool isFreeBSD;

	public static bool IsMacOS => false;

	[PreserveSig]
	private static extern int uname(IntPtr buf);

	private static void CheckOS()
	{
	}
}
