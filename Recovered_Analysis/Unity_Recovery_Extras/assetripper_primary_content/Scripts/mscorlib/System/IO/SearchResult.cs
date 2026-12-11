using Microsoft.Win32;

namespace System.IO;

internal sealed class SearchResult
{
	private string fullPath;

	private string userPath;

	private Win32Native.WIN32_FIND_DATA findData;

	internal string UserPath => null;

	internal Win32Native.WIN32_FIND_DATA FindData => null;

	internal SearchResult(string fullPath, string userPath, Win32Native.WIN32_FIND_DATA findData)
	{
	}
}
