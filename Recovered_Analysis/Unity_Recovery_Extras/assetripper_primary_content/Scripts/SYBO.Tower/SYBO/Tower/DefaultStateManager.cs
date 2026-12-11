using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SYBO.Core.Logging;
using SYBO.Core.Storage;

namespace SYBO.Tower;

public class DefaultStateManager : IStateManager
{
	private readonly Log _logger;

	private readonly IStorage _storage;

	private readonly Dictionary<string, object> _cache;

	public DefaultStateManager(Log logger, IStorage storage)
	{
	}

	public Task<T> Read<T>(string key, T fallback, CancellationToken token)
	{
		return null;
	}

	public T Read<T>(string key, T fallback)
	{
		return default;
	}

	public Task Write<T>(string key, T value, CancellationToken token)
	{
		return null;
	}

	public Task Clear(string key, CancellationToken ct)
	{
		return null;
	}
}
