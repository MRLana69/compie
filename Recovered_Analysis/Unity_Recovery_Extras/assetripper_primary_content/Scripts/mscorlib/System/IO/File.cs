using System.Text;

namespace System.IO;

public static class File
{
	private static DateTime? defaultLocalFileTime;

	private static DateTime DefaultLocalFileTime => default;

	public static void AppendAllText(string path, string contents)
	{
	}

	public static void AppendAllText(string path, string contents, Encoding encoding)
	{
	}

	public static StreamWriter AppendText(string path)
	{
		return null;
	}

	public static void Copy(string sourceFileName, string destFileName)
	{
	}

	public static void Copy(string sourceFileName, string destFileName, bool overwrite)
	{
	}

	internal static string InternalCopy(string sourceFileName, string destFileName, bool overwrite, bool checkHost)
	{
		return null;
	}

	public static FileStream Create(string path)
	{
		return null;
	}

	public static FileStream Create(string path, int bufferSize)
	{
		return null;
	}

	public static StreamWriter CreateText(string path)
	{
		return null;
	}

	public static void Delete(string path)
	{
	}

	public static bool Exists(string path)
	{
		return false;
	}

	public static FileAttributes GetAttributes(string path)
	{
		return (FileAttributes)0;
	}

	public static DateTime GetCreationTime(string path)
	{
		return default;
	}

	public static DateTime GetCreationTimeUtc(string path)
	{
		return default;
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

	public static void Move(string sourceFileName, string destFileName)
	{
	}

	public static FileStream Open(string path, FileMode mode)
	{
		return null;
	}

	public static FileStream Open(string path, FileMode mode, FileAccess access)
	{
		return null;
	}

	public static FileStream Open(string path, FileMode mode, FileAccess access, FileShare share)
	{
		return null;
	}

	public static FileStream OpenRead(string path)
	{
		return null;
	}

	public static StreamReader OpenText(string path)
	{
		return null;
	}

	public static FileStream OpenWrite(string path)
	{
		return null;
	}

	public static void Replace(string sourceFileName, string destinationFileName, string destinationBackupFileName)
	{
	}

	public static void Replace(string sourceFileName, string destinationFileName, string destinationBackupFileName, bool ignoreMetadataErrors)
	{
	}

	public static void SetCreationTime(string path, DateTime creationTime)
	{
	}

	public static void SetCreationTimeUtc(string path, DateTime creationTimeUtc)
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

	public static byte[] ReadAllBytes(string path)
	{
		return null;
	}

	public static string[] ReadAllLines(string path)
	{
		return null;
	}

	public static string[] ReadAllLines(string path, Encoding encoding)
	{
		return null;
	}

	private static string[] ReadAllLines(StreamReader reader)
	{
		return null;
	}

	public static string ReadAllText(string path)
	{
		return null;
	}

	public static string ReadAllText(string path, Encoding encoding)
	{
		return null;
	}

	public static void WriteAllBytes(string path, byte[] bytes)
	{
	}

	public static void WriteAllLines(string path, string[] contents)
	{
	}

	public static void WriteAllLines(string path, string[] contents, Encoding encoding)
	{
	}

	private static void WriteAllLines(StreamWriter writer, string[] contents)
	{
	}

	public static void WriteAllText(string path, string contents)
	{
	}

	public static void WriteAllText(string path, string contents, Encoding encoding)
	{
	}

	public static void Encrypt(string path)
	{
	}

	public static void Decrypt(string path)
	{
	}

	internal static int FillAttributeInfo(string path, ref MonoIOStat data, bool tryagain, bool returnErrorOnNotFound)
	{
		return 0;
	}
}
