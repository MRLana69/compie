using System.IO;
using System.Threading;
using System.Threading.Tasks;
using SYBO.Core.Logging;
using SYBO.Core.Storage;

namespace SYBO.Tower;

public class StoredGamedataReadWriter : IGamedataReadWritePruner, IGamedataReader, IGamedataWriter, IGamedataPruner
{
	private readonly Log _logger;

	private readonly IStorage _manifestStorage;

	private readonly IStorage _objectStorage;

	public StoredGamedataReadWriter(Log logger, IStorage manifestStorage, IStorage objectStorage)
	{
	}

	public Task<Stream> ReadManifest(GamedataIdentifier identifier, CancellationToken ct)
	{
		return null;
	}

	public Task WriteManifest(GamedataIdentifier identifier, Stream stream, CancellationToken ct)
	{
		return null;
	}

	public Task<Stream> ReadObject(GamedataObjectIdentifier identifier, CancellationToken ct)
	{
		return null;
	}

	public Task WriteObject(GamedataObjectIdentifier identifier, Stream stream, CancellationToken ct)
	{
		return null;
	}

	public Task PruneManifests(GamedataIdentifier[] keepIdentifiers, CancellationToken ct)
	{
		return null;
	}

	public Task PruneObjects(GamedataObjectIdentifier[] keepIdentifiers, CancellationToken ct)
	{
		return null;
	}

	private static string ObjectKey(GamedataObjectIdentifier i)
	{
		return null;
	}
}
