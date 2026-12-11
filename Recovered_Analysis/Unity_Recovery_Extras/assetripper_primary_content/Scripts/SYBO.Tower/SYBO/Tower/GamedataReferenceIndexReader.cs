using SYBO.Core.Logging;

namespace SYBO.Tower;

public class GamedataReferenceIndexReader : IGamedataReferenceIndexReader
{
	public struct Configuration
	{
		public string Hostname;

		public static Configuration Default => default;
	}

	private readonly IDownloader _downloader;

	private readonly Log _logger;

	private readonly Configuration _config;

	public GamedataReferenceIndexReader(Log logger, IDownloader downloader, Configuration config)
	{
	}
}
