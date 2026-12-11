using System.IO;
using System.Threading;
using System.Threading.Tasks;
using SYBO.Core.Logging;
using SYBO.HTTP;

namespace SYBO.Tower;

public class HttpDownloader : IDownloader
{
	private readonly Log _logger;

	private readonly IHttpRequester _requester;

	public HttpDownloader(Log logger, IHttpRequester requester)
	{
	}

	public Task<Stream> Download(string url, CancellationToken ct)
	{
		return null;
	}
}
