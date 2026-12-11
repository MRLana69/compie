using System.IO;
using System.Threading;
using System.Threading.Tasks;
using SYBO.Core.Logging;
using SYBO.Core.Storage;

namespace SYBO.Tower;

public class StoredClientManifestReader : IClientManifestReadWriter, IClientManifestReader, IClientManifestWriter
{
	private readonly Log _logger;

	private readonly IStorage _storage;

	public StoredClientManifestReader(Log logger, IStorage storage)
	{
	}

	public Task<Stream> ReadClientManifest(ClientIdentifier identifier, CancellationToken ct)
	{
		return null;
	}

	public Task WriteClientManifest(ClientIdentifier identifier, Stream stream, CancellationToken ct)
	{
		return null;
	}

	private string ManifestKey(ClientIdentifier identifier)
	{
		return null;
	}
}
