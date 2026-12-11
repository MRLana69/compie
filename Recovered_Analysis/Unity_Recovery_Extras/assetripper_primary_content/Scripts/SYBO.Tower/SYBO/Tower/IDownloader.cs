using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace SYBO.Tower;

public interface IDownloader
{
	Task<Stream> Download(string url, CancellationToken ct);
}
