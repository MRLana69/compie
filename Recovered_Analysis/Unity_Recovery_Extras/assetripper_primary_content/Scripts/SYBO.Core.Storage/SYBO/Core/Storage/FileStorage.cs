using System.IO;
using System.Threading;
using System.Threading.Tasks;
using SYBO.Core.Logging;

namespace SYBO.Core.Storage;

public class FileStorage : IStorage
{
	private readonly string _directory;

	private readonly Log _logger;

	public FileStorage(string directory)
	{
	}

	public FileStorage(string directory, Log logger)
	{
	}

	public bool Exists(string key)
	{
		return false;
	}

	public Task<Stream> ReadStream(string key, CancellationToken ct)
	{
		return null;
	}

	public Stream ReadStream(string key)
	{
		return null;
	}

	public Task Write(string key, Stream data, CancellationToken ct)
	{
		return null;
	}

	public void Write(string key, Stream data)
	{
	}

	public Task WriteTransactional(string key, Stream data, CancellationToken ct)
	{
		return null;
	}

	public void WriteTransactional(string key, Stream data)
	{
	}

	public Task Delete(string key, CancellationToken ct)
	{
		return null;
	}

	public void Delete(string key)
	{
	}

	public Task Clear(CancellationToken ct)
	{
		return null;
	}

	public void Clear()
	{
	}

	public Task Prune(string[] keysToKeep, CancellationToken ct)
	{
		return null;
	}

	public void Prune(string[] keysToKeep)
	{
	}

	private static string FilepathFromKey(string directory, string key)
	{
		return null;
	}

	private static string FilenameFromKey(string key)
	{
		return null;
	}

	private static string[] FilenamesFromKeys(string[] keys)
	{
		return null;
	}

	private static string DirectoryFromFilename(string filename)
	{
		return null;
	}
}
