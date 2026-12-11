using System.IO;
using System.Threading;
using System.Threading.Tasks;
using SYBO.Core.Logging;
using SYBO.Vendor.BetterStreamingAssets;

namespace SYBO.Tower;

public class StreamingAssetsGamedataReader : IGamedataReaderStatic, IGamedataReader, IGamedataStatic
{
	private readonly Log _logger;

	private readonly IAssetReader _reader;

	private bool _loaded;

	private byte[] _manifestRaw;

	private string _manifestHash;

	public StreamingAssetsGamedataReader(Log logger, IAssetReader reader)
	{
	}

	private Task EnsureLoaded(CancellationToken ct)
	{
		return null;
	}

	public Task<string> ReadManifestKey(CancellationToken ct)
	{
		return null;
	}

	public Task<Stream> ReadManifest(GamedataIdentifier identifier, CancellationToken ct)
	{
		return null;
	}

	public Task<Stream> ReadObject(GamedataObjectIdentifier identifier, CancellationToken ct)
	{
		return null;
	}

	private Stream TryLoad(string path)
	{
		return null;
	}
}
