using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace System.IO;

[Serializable]
public sealed class DirectoryInfo : FileSystemInfo
{
	private string current;

	private string parent;

	public override bool Exists => false;

	public override string Name => null;

	public DirectoryInfo Parent => null;

	public DirectoryInfo Root => null;

	public DirectoryInfo(string path)
	{
	}

	internal DirectoryInfo(string path, bool simpleOriginalPath)
	{
	}

	private DirectoryInfo(SerializationInfo info, StreamingContext context)
	{
	}

	private void Initialize()
	{
	}

	public void Create()
	{
	}

	public DirectoryInfo CreateSubdirectory(string path)
	{
		return null;
	}

	public FileInfo[] GetFiles()
	{
		return null;
	}

	public FileInfo[] GetFiles(string searchPattern)
	{
		return null;
	}

	public DirectoryInfo[] GetDirectories()
	{
		return null;
	}

	public DirectoryInfo[] GetDirectories(string searchPattern)
	{
		return null;
	}

	public FileSystemInfo[] GetFileSystemInfos()
	{
		return null;
	}

	public FileSystemInfo[] GetFileSystemInfos(string searchPattern)
	{
		return null;
	}

	public FileSystemInfo[] GetFileSystemInfos(string searchPattern, SearchOption searchOption)
	{
		return null;
	}

	private void InternalGetFileSystemInfos(string searchPattern, SearchOption searchOption, List<FileSystemInfo> infos)
	{
	}

	public override void Delete()
	{
	}

	public void Delete(bool recursive)
	{
	}

	public void MoveTo(string destDirName)
	{
	}

	public override string ToString()
	{
		return null;
	}

	public DirectoryInfo[] GetDirectories(string searchPattern, SearchOption searchOption)
	{
		return null;
	}

	internal int GetFilesSubdirs(ArrayList l, string pattern)
	{
		return 0;
	}

	public FileInfo[] GetFiles(string searchPattern, SearchOption searchOption)
	{
		return null;
	}

	internal void CheckPath(string path)
	{
	}
}
