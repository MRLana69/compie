using Microsoft.Win32;

namespace System.IO;

internal static class FileSystemEnumerableHelpers
{
	internal static bool IsDir(Win32Native.WIN32_FIND_DATA data)
	{
		return false;
	}

	internal static bool IsFile(Win32Native.WIN32_FIND_DATA data)
	{
		return false;
	}
}
