using System.Threading;
using System.Threading.Tasks;

namespace SYBO.Tower;

public interface IGamedataStatic
{
	Task<string> ReadManifestKey(CancellationToken ct);
}
