using System.Threading;
using System.Threading.Tasks;

namespace SYBO.Tower;

public interface IStateManager
{
	Task<T> Read<T>(string key, T fallback, CancellationToken token);

	T Read<T>(string key, T fallback);

	Task Write<T>(string key, T value, CancellationToken token);

	Task Clear(string key, CancellationToken token);
}
