using System.Threading;
using System.Threading.Tasks;

namespace SYBO.Tower;

public interface IGamedataPruner
{
	Task PruneManifests(GamedataIdentifier[] keepIdentifiers, CancellationToken ct);

	Task PruneObjects(GamedataObjectIdentifier[] keepIdentifiers, CancellationToken ct);
}
