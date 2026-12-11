using System.Runtime.Serialization;

namespace System.IO;

[Serializable]
public sealed class FileInfo : FileSystemInfo
{
	private string _name;

	public override string Name => null;

	public long Length => 0L;

	public string DirectoryName => null;

	public DirectoryInfo Directory => null;

	public bool IsReadOnly
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public override bool Exists => false;

	public FileInfo(string fileName)
	{
	}

	private void Init(string fileName, bool checkHost)
	{
	}

	private string GetDisplayPath(string originalPath)
	{
		return null;
	}

	private FileInfo(SerializationInfo info, StreamingContext context)
	{
	}

	internal FileInfo(string fullPath, bool ignoreThis)
	{
	}

	public StreamReader OpenText()
	{
		return null;
	}

	public StreamWriter CreateText()
	{
		return null;
	}

	public StreamWriter AppendText()
	{
		return null;
	}

	public FileInfo CopyTo(string destFileName)
	{
		return null;
	}

	public FileInfo CopyTo(string destFileName, bool overwrite)
	{
		return null;
	}

	public FileStream Create()
	{
		return null;
	}

	public override void Delete()
	{
	}

	public void Decrypt()
	{
	}

	public void Encrypt()
	{
	}

	public FileStream Open(FileMode mode)
	{
		return null;
	}

	public FileStream Open(FileMode mode, FileAccess access)
	{
		return null;
	}

	public FileStream Open(FileMode mode, FileAccess access, FileShare share)
	{
		return null;
	}

	public FileStream OpenRead()
	{
		return null;
	}

	public FileStream OpenWrite()
	{
		return null;
	}

	public void MoveTo(string destFileName)
	{
	}

	public FileInfo Replace(string destinationFileName, string destinationBackupFileName)
	{
		return null;
	}

	public FileInfo Replace(string destinationFileName, string destinationBackupFileName, bool ignoreMetadataErrors)
	{
		return null;
	}

	public override string ToString()
	{
		return null;
	}
}
