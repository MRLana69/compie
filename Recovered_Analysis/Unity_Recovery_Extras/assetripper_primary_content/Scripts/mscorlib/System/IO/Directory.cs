using System.Collections.Generic;

namespace System.IO;

public static class Directory
{
	internal sealed class SearchData
	{
		public readonly string fullPath;

		public readonly string userPath;

		public readonly SearchOption searchOption;

		public SearchData(string fullPath, string userPath, SearchOption searchOption)
		{
		}
	}

	public static string[] GetFiles(string path)
	{
		return null;
	}

	public static string[] GetFiles(string path, string searchPattern)
	{
		return null;
	}

	public static string[] GetFiles(string path, string searchPattern, SearchOption searchOption)
	{
		return null;
	}

	private static string[] InternalGetFiles(string path, string searchPattern, SearchOption searchOption)
	{
		return null;
	}

	public static string[] GetDirectories(string path)
	{
		return null;
	}

	public static string[] GetDirectories(string path, string searchPattern)
	{
		return null;
	}

	public static string[] GetDirectories(string path, string searchPattern, SearchOption searchOption)
	{
		return null;
	}

	private static string[] InternalGetDirectories(string path, string searchPattern, SearchOption searchOption)
	{
		return null;
	}

	public static string[] GetFileSystemEntries(string path)
	{
		return null;
	}

	public static string[] GetFileSystemEntries(string path, string searchPattern)
	{
		return null;
	}

	private static string[] InternalGetFileSystemEntries(string path, string searchPattern, SearchOption searchOption)
	{
		return null;
	}

	internal static string[] InternalGetFileDirectoryNames(string path, string userPathOriginal, string searchPattern, bool includeFiles, bool includeDirs, SearchOption searchOption, bool checkHost)
	{
		return null;
	}

	public static IEnumerable<string> EnumerateDirectories(string path, string searchPattern, SearchOption searchOption)
	{
		return null;
	}

	private static IEnumerable<string> InternalEnumerateDirectories(string path, string searchPattern, SearchOption searchOption)
	{
		return null;
	}

	private static IEnumerable<string> EnumerateFileSystemNames(string path, string searchPattern, SearchOption searchOption, bool includeFiles, bool includeDirs)
	{
		return null;
	}

	public static string GetDirectoryRoot(string path)
	{
		return null;
	}

	public static DirectoryInfo CreateDirectory(string path)
	{
		return null;
	}

	private static DirectoryInfo CreateDirectoriesInternal(string path)
	{
		return null;
	}

	public static void Delete(string path)
	{
	}

	private static void RecursiveDelete(string path)
	{
	}

	public static void Delete(string path, bool recursive)
	{
	}

	public static bool Exists(string path)
	{
		return false;
	}

	public static DateTime GetLastAccessTime(string path)
	{
		return default;
	}

	public static DateTime GetLastAccessTimeUtc(string path)
	{
		return default;
	}

	public static DateTime GetLastWriteTime(string path)
	{
		return default;
	}

	public static DateTime GetLastWriteTimeUtc(string path)
	{
		return default;
	}

	public static DateTime GetCreationTime(string path)
	{
		return default;
	}

	public static DateTime GetCreationTimeUtc(string path)
	{
		return default;
	}

	public static string GetCurrentDirectory()
	{
		return null;
	}

	internal static string InsecureGetCurrentDirectory()
	{
		return null;
	}

	public static string[] GetLogicalDrives()
	{
		return null;
	}

	private static bool IsRootDirectory(string path)
	{
		return false;
	}

	public static DirectoryInfo GetParent(string path)
	{
		return null;
	}

	public static void Move(string sourceDirName, string destDirName)
	{
	}

	public static void SetCreationTime(string path, DateTime creationTime)
	{
	}

	public static void SetCreationTimeUtc(string path, DateTime creationTimeUtc)
	{
	}

	public static void SetCurrentDirectory(string path)
	{
	}

	public static void SetLastAccessTime(string path, DateTime lastAccessTime)
	{
	}

	public static void SetLastAccessTimeUtc(string path, DateTime lastAccessTimeUtc)
	{
	}

	public static void SetLastWriteTime(string path, DateTime lastWriteTime)
	{
	}

	public static void SetLastWriteTimeUtc(string path, DateTime lastWriteTimeUtc)
	{
	}

	internal static string GetDemandDir(string fullPath, bool thisDirOnly)
	{
		return null;
	}
}
