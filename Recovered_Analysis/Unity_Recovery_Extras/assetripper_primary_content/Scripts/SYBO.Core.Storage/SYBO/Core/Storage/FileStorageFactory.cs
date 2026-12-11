using SYBO.Core.Logging;

namespace SYBO.Core.Storage;

public class FileStorageFactory
{
	private readonly Log _logger;

	private readonly string _root;

	public FileStorageFactory(Log logger, string path)
	{
	}

	public IStorage Create(params string[] paths)
	{
		return null;
	}
}
