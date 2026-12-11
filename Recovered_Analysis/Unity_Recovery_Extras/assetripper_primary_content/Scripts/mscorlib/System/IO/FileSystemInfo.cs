using System.Runtime.Serialization;

namespace System.IO;

[Serializable]
public abstract class FileSystemInfo : MarshalByRefObject, ISerializable
{
	internal MonoIOStat _data;

	internal int _dataInitialised;

	protected string FullPath;

	protected string OriginalPath;

	private string _displayPath;

	public virtual string FullName => null;

	public string Extension => null;

	public abstract string Name { get; }

	public abstract bool Exists { get; }

	public DateTime CreationTime
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public DateTime CreationTimeUtc
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public DateTime LastAccessTime
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public DateTime LastAccessTimeUtc
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public DateTime LastWriteTime
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public DateTime LastWriteTimeUtc
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public FileAttributes Attributes
	{
		get
		{
			return (FileAttributes)0;
		}
		set
		{
		}
	}

	internal string DisplayPath
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	protected FileSystemInfo()
	{
	}

	protected FileSystemInfo(SerializationInfo info, StreamingContext context)
	{
	}

	public abstract void Delete();

	public void Refresh()
	{
	}

	public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}
}
