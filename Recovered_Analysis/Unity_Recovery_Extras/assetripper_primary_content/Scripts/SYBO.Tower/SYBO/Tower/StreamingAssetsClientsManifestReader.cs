using System.IO;
using System.Threading;
using System.Threading.Tasks;
using SYBO.Core.Logging;
using SYBO.Vendor.BetterStreamingAssets;

namespace SYBO.Tower;

public class StreamingAssetsClientsManifestReader : IClientManifestReader
{
	private readonly Log _logger;

	private readonly IAssetReader _reader;

	public StreamingAssetsClientsManifestReader(Log logger, IAssetReader reader)
	{
	}

	public Task<Stream> ReadClientManifest(ClientIdentifier identifier, CancellationToken ct)
	{
		return null;
	}
}
