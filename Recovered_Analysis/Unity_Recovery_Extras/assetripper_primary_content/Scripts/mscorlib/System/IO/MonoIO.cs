using System.Runtime.InteropServices;

namespace System.IO;

internal static class MonoIO
{
	public static readonly IntPtr InvalidHandle;

	private static bool dump_handles;

	public static IntPtr ConsoleOutput => (IntPtr)0;

	public static IntPtr ConsoleInput => (IntPtr)0;

	public static IntPtr ConsoleError => (IntPtr)0;

	public static char VolumeSeparatorChar => '\0';

	public static char DirectorySeparatorChar => '\0';

	public static char AltDirectorySeparatorChar => '\0';

	public static char PathSeparator => '\0';

	public static Exception GetException(MonoIOError error)
	{
		return null;
	}

	public static Exception GetException(string path, MonoIOError error)
	{
		return null;
	}

	private unsafe static bool CreateDirectory(char* path, out MonoIOError error)
	{
		error = default;
		return false;
	}

	public static bool CreateDirectory(string path, out MonoIOError error)
	{
		error = default;
		return false;
	}

	private unsafe static bool RemoveDirectory(char* path, out MonoIOError error)
	{
		error = default;
		return false;
	}

	public static bool RemoveDirectory(string path, out MonoIOError error)
	{
		error = default;
		return false;
	}

	public static string GetCurrentDirectory(out MonoIOError error)
	{
		error = default;
		return null;
	}

	private unsafe static bool SetCurrentDirectory(char* path, out MonoIOError error)
	{
		error = default;
		return false;
	}

	public static bool SetCurrentDirectory(string path, out MonoIOError error)
	{
		error = default;
		return false;
	}

	private unsafe static bool MoveFile(char* path, char* dest, out MonoIOError error)
	{
		error = default;
		return false;
	}

	public static bool MoveFile(string path, string dest, out MonoIOError error)
	{
		error = default;
		return false;
	}

	private unsafe static bool CopyFile(char* path, char* dest, bool overwrite, out MonoIOError error)
	{
		error = default;
		return false;
	}

	public static bool CopyFile(string path, string dest, bool overwrite, out MonoIOError error)
	{
		error = default;
		return false;
	}

	private unsafe static bool DeleteFile(char* path, out MonoIOError error)
	{
		error = default;
		return false;
	}

	public static bool DeleteFile(string path, out MonoIOError error)
	{
		error = default;
		return false;
	}

	private unsafe static bool ReplaceFile(char* sourceFileName, char* destinationFileName, char* destinationBackupFileName, bool ignoreMetadataErrors, out MonoIOError error)
	{
		error = default;
		return false;
	}

	public static bool ReplaceFile(string sourceFileName, string destinationFileName, string destinationBackupFileName, bool ignoreMetadataErrors, out MonoIOError error)
	{
		error = default;
		return false;
	}

	private unsafe static FileAttributes GetFileAttributes(char* path, out MonoIOError error)
	{
		error = default;
		return (FileAttributes)0;
	}

	public static FileAttributes GetFileAttributes(string path, out MonoIOError error)
	{
		error = default;
		return (FileAttributes)0;
	}

	private unsafe static bool SetFileAttributes(char* path, FileAttributes attrs, out MonoIOError error)
	{
		error = default;
		return false;
	}

	public static bool SetFileAttributes(string path, FileAttributes attrs, out MonoIOError error)
	{
		error = default;
		return false;
	}

	private static MonoFileType GetFileType(IntPtr handle, out MonoIOError error)
	{
		error = default;
		return MonoFileType.Unknown;
	}

	public static MonoFileType GetFileType(SafeHandle safeHandle, out MonoIOError error)
	{
		error = default;
		return MonoFileType.Unknown;
	}

	private unsafe static IntPtr FindFirstFile(char* pathWithPattern, out string fileName, out int fileAttr, out int error)
	{
		fileName = null;
		fileAttr = default;
		error = default;
		return (IntPtr)0;
	}

	public static IntPtr FindFirstFile(string pathWithPattern, out string fileName, out int fileAttr, out int error)
	{
		fileName = null;
		fileAttr = default;
		error = default;
		return (IntPtr)0;
	}

	public static bool FindNextFile(IntPtr hnd, out string fileName, out int fileAttr, out int error)
	{
		fileName = null;
		fileAttr = default;
		error = default;
		return false;
	}

	public static bool FindCloseFile(IntPtr hnd)
	{
		return false;
	}

	public static bool Exists(string path, out MonoIOError error)
	{
		error = default;
		return false;
	}

	public static bool ExistsFile(string path, out MonoIOError error)
	{
		error = default;
		return false;
	}

	public static bool ExistsDirectory(string path, out MonoIOError error)
	{
		error = default;
		return false;
	}

	public static bool ExistsSymlink(string path, out MonoIOError error)
	{
		error = default;
		return false;
	}

	private unsafe static bool GetFileStat(char* path, out MonoIOStat stat, out MonoIOError error)
	{
		stat = default;
		error = default;
		return false;
	}

	public static bool GetFileStat(string path, out MonoIOStat stat, out MonoIOError error)
	{
		stat = default;
		error = default;
		return false;
	}

	private unsafe static IntPtr Open(char* filename, FileMode mode, FileAccess access, FileShare share, FileOptions options, out MonoIOError error)
	{
		error = default;
		return (IntPtr)0;
	}

	public static IntPtr Open(string filename, FileMode mode, FileAccess access, FileShare share, FileOptions options, out MonoIOError error)
	{
		error = default;
		return (IntPtr)0;
	}

	public static bool Close(IntPtr handle, out MonoIOError error)
	{
		error = default;
		return false;
	}

	private static int Read(IntPtr handle, byte[] dest, int dest_offset, int count, out MonoIOError error)
	{
		error = default;
		return 0;
	}

	public static int Read(SafeHandle safeHandle, byte[] dest, int dest_offset, int count, out MonoIOError error)
	{
		error = default;
		return 0;
	}

	private static int Write(IntPtr handle, [In] byte[] src, int src_offset, int count, out MonoIOError error)
	{
		error = default;
		return 0;
	}

	public static int Write(SafeHandle safeHandle, byte[] src, int src_offset, int count, out MonoIOError error)
	{
		error = default;
		return 0;
	}

	private static long Seek(IntPtr handle, long offset, SeekOrigin origin, out MonoIOError error)
	{
		error = default;
		return 0L;
	}

	public static long Seek(SafeHandle safeHandle, long offset, SeekOrigin origin, out MonoIOError error)
	{
		error = default;
		return 0L;
	}

	private static long GetLength(IntPtr handle, out MonoIOError error)
	{
		error = default;
		return 0L;
	}

	public static long GetLength(SafeHandle safeHandle, out MonoIOError error)
	{
		error = default;
		return 0L;
	}

	private static bool SetLength(IntPtr handle, long length, out MonoIOError error)
	{
		error = default;
		return false;
	}

	public static bool SetLength(SafeHandle safeHandle, long length, out MonoIOError error)
	{
		error = default;
		return false;
	}

	private static bool SetFileTime(IntPtr handle, long creation_time, long last_access_time, long last_write_time, out MonoIOError error)
	{
		error = default;
		return false;
	}

	public static bool SetFileTime(SafeHandle safeHandle, long creation_time, long last_access_time, long last_write_time, out MonoIOError error)
	{
		error = default;
		return false;
	}

	public static bool SetCreationTime(string path, DateTime dateTime, out MonoIOError error)
	{
		error = default;
		return false;
	}

	public static bool SetLastAccessTime(string path, DateTime dateTime, out MonoIOError error)
	{
		error = default;
		return false;
	}

	public static bool SetLastWriteTime(string path, DateTime dateTime, out MonoIOError error)
	{
		error = default;
		return false;
	}

	public static bool SetFileTime(string path, int type, long creation_time, long last_access_time, long last_write_time, DateTime dateTime, out MonoIOError error)
	{
		error = default;
		return false;
	}

	private static void DumpHandles()
	{
	}

	public static bool RemapPath(string path, out string newPath)
	{
		newPath = null;
		return false;
	}
}
