using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace SYBO.Core.Storage;

public interface IStorage
{
	bool Exists(string key);

	Task<Stream> ReadStream(string key, CancellationToken ct);

	Stream ReadStream(string key);

	Task Write(string key, Stream data, CancellationToken ct);

	Task WriteTransactional(string key, Stream data, CancellationToken ct);

	Task Delete(string key, CancellationToken ct);

	Task Prune(string[] keysToKeep, CancellationToken ct);

	Task Clear(CancellationToken ct);
}
