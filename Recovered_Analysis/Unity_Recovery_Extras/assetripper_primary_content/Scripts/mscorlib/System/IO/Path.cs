using System.Runtime.InteropServices;
using System.Text;

namespace System.IO;

public static class Path
{
	[Obsolete]
	public static readonly char[] InvalidPathChars;

	public static readonly char AltDirectorySeparatorChar;

	public static readonly char DirectorySeparatorChar;

	public static readonly char PathSeparator;

	internal static readonly string DirectorySeparatorStr;

	public static readonly char VolumeSeparatorChar;

	internal static readonly char[] PathSeparatorChars;

	private static readonly bool dirEqualsVolume;

	internal static readonly char[] trimEndCharsWindows;

	internal static readonly char[] trimEndCharsUnix;

	internal static string DirectorySeparatorCharAsString => null;

	internal static char[] TrimEndChars => null;

	public static string ChangeExtension(string path, string extension)
	{
		return null;
	}

	public static string Combine(string path1, string path2)
	{
		return null;
	}

	internal static string CleanPath(string s)
	{
		return null;
	}

	public static string GetDirectoryName(string path)
	{
		return null;
	}

	public static string GetExtension(string path)
	{
		return null;
	}

	public static string GetFileName(string path)
	{
		return null;
	}

	public static string GetFileNameWithoutExtension(string path)
	{
		return null;
	}

	public static string GetFullPath(string path)
	{
		return null;
	}

	internal static string GetFullPathInternal(string path)
	{
		return null;
	}

	[PreserveSig]
	private static extern int GetFullPathName(string path, int numBufferChars, StringBuilder buffer, ref IntPtr lpFilePartOrNull);

	internal static string GetFullPathName(string path)
	{
		return null;
	}

	internal static string WindowsDriveAdjustment(string path)
	{
		return null;
	}

	internal static string InsecureGetFullPath(string path)
	{
		return null;
	}

	internal static bool IsDirectorySeparator(char c)
	{
		return false;
	}

	public static string GetPathRoot(string path)
	{
		return null;
	}

	public static string GetTempPath()
	{
		return null;
	}

	private static string get_temp_path()
	{
		return null;
	}

	public static bool IsPathRooted(string path)
	{
		return false;
	}

	public static char[] GetInvalidFileNameChars()
	{
		return null;
	}

	public static char[] GetInvalidPathChars()
	{
		return null;
	}

	public static string GetRandomFileName()
	{
		return null;
	}

	private static int findExtension(string path)
	{
		return 0;
	}

	static Path()
	{
	}

	private static string GetServerAndShare(string path)
	{
		return null;
	}

	private static bool SameRoot(string root, string path)
	{
		return false;
	}

	private static string CanonicalizePath(string path)
	{
		return null;
	}

	public static string Combine(params string[] paths)
	{
		return null;
	}

	public static string Combine(string path1, string path2, string path3)
	{
		return null;
	}

	public static string Combine(string path1, string path2, string path3, string path4)
	{
		return null;
	}

	internal static void Validate(string path)
	{
	}

	internal static void Validate(string path, string parameterName)
	{
	}

	internal static void CheckSearchPattern(string searchPattern)
	{
	}

	internal static void CheckInvalidPathChars(string path, bool checkAdditional = false)
	{
	}

	internal static string InternalCombine(string path1, string path2)
	{
		return null;
	}
}
