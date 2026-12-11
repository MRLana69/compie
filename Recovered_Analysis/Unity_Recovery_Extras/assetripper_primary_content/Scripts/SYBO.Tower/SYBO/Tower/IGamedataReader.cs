using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace SYBO.Tower;

public interface IGamedataReader
{
	Task<Stream> ReadManifest(GamedataIdentifier identifier, CancellationToken ct);

	Task<Stream> ReadObject(GamedataObjectIdentifier identifier, CancellationToken ct);
}
