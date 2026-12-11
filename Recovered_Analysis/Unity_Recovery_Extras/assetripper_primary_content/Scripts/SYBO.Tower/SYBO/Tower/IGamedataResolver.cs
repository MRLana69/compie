using System.Threading;
using System.Threading.Tasks;

namespace SYBO.Tower;

public interface IGamedataResolver
{
	Task<GamedataIdentifier> Resolve(GamedataIdentifier identifier, CancellationToken ct);
}
