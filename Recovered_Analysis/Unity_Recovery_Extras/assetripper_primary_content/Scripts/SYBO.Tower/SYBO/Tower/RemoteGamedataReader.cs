using System.IO;
using System.Threading;
using System.Threading.Tasks;
using SYBO.Core.Logging;

namespace SYBO.Tower;

public class RemoteGamedataReader : IGamedataReader
{
	public struct Configuration
	{
		public string Hostname;

		public static Configuration Default => default;
	}

	private readonly IDownloader _downloader;

	private readonly Log _logger;

	private readonly Configuration _config;

	public RemoteGamedataReader(Log logger, IDownloader downloader, Configuration config)
	{
	}

	public Task<Stream> ReadManifest(GamedataIdentifier identifier, CancellationToken ct)
	{
		return null;
	}

	public Task<Stream> ReadObject(GamedataObjectIdentifier identifier, CancellationToken ct)
	{
		return null;
	}
}
