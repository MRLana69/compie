using System.Threading;
using System.Threading.Tasks;
using SYBO.Core.Logging;

namespace SYBO.Tower;

public class DefaultGamedataManager : IGamedataManager, IGamedataStatic
{
	private readonly Log _logger;

	private readonly IGamedataResolver _resolver;

	private readonly IGamedataReadWritePruner _stored;

	private readonly IGamedataStatic _static;

	private readonly IGamedataReader _loader;

	private readonly IGamedataReader _source;

	public DefaultGamedataManager(Log logger, IGamedataResolver resolver, IGamedataReadWritePruner stored, IGamedataReaderStatic builtin, IGamedataReader remote)
	{
	}

	public Task<string> ReadManifestKey(CancellationToken ct)
	{
		return null;
	}

	public Task<(GamedataSet, GamedataObjects)> Load(GamedataIdentifier ident, string[] objectNames, CancellationToken ct)
	{
		return null;
	}

	private Task<GamedataManifest> LoadManifest(GamedataIdentifier identifier, CancellationToken ct)
	{
		return null;
	}

	private Task<GamedataObject> LoadObject(GamedataObjectIdentifier identifier, CancellationToken ct)
	{
		return null;
	}

	public Task Prune(GamedataIdentifier ident, CancellationToken ct)
	{
		return null;
	}

	public Task<GamedataSet> Pull(GamedataIdentifier ident, CancellationToken ct)
	{
		return null;
	}

	private Task<GamedataManifest> PullManifest(GamedataIdentifier identifier, CancellationToken ct)
	{
		return null;
	}

	private Task PullObject(GamedataObjectIdentifier identifier, CancellationToken ct)
	{
		return null;
	}
}
