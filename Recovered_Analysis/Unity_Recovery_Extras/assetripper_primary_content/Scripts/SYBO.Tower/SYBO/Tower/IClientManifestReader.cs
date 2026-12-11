using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace SYBO.Tower;

public interface IClientManifestReader
{
	Task<Stream> ReadClientManifest(ClientIdentifier identifier, CancellationToken ct);
}
