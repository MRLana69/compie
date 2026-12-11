using System.Threading;
using System.Threading.Tasks;

namespace SYBO.Tower;

public interface IGamedataManager
{
	Task<(GamedataSet, GamedataObjects)> Load(GamedataIdentifier identifier, string[] objectNames, CancellationToken ct);

	Task<GamedataSet> Pull(GamedataIdentifier identifier, CancellationToken ct);

	Task Prune(GamedataIdentifier identifier, CancellationToken ct);
}
