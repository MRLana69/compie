using System.Threading;
using System.Threading.Tasks;

namespace SYBO.Tower;

public interface IClientManifestManager
{
	Task<ClientManifest> Load(ClientIdentifier identifier, CancellationToken ct);

	Task<ClientManifest> Pull(ClientIdentifier identifier, CancellationToken ct);
}
