using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace SYBO.Tower;

public interface IGamedataWriter
{
	Task WriteManifest(GamedataIdentifier identifier, Stream data, CancellationToken ct);

	Task WriteObject(GamedataObjectIdentifier identifier, Stream data, CancellationToken ct);
}
