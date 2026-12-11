using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using SYBO.Core.Logging;

namespace SYBO.Tower;

public class ReferenceGamedataResolver : IGamedataResolver
{
	public struct Configuration
	{
		public string Hostname;
	}

	private readonly IDownloader _downloader;

	private readonly Log _logger;

	private readonly Configuration _config;

	private readonly Dictionary<string, string> _cache;

	private readonly Regex _sha1;

	public ReferenceGamedataResolver(Log logger, IDownloader downloader, Configuration config)
	{
	}

	public Task<GamedataIdentifier> Resolve(GamedataIdentifier identifier, CancellationToken ct)
	{
		return null;
	}
}
