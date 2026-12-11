using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace SYBO.Tower;

public interface IClientManifestWriter
{
	Task WriteClientManifest(ClientIdentifier identifier, Stream stream, CancellationToken ct);
}
