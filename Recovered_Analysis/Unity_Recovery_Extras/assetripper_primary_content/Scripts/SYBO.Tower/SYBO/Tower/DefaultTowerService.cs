using System;
using System.Runtime.Serialization;
using System.Threading;
using System.Threading.Tasks;
using SYBO.Core.Logging;

namespace SYBO.Tower;

public class DefaultTowerService
{
	[Serializable]
	public class PinnedGamedata
	{
		[DataMember]
		public string Version;

		[DataMember]
		public string Key;

		[DataMember]
		public ClientExperiment Experiment;
	}

	public class Configuration
	{
		public GamedataIdentifier ForcedGamedataReference;
	}

	private readonly Log _logger;

	private readonly ClientIdentifier _identifier;

	private readonly IClientManifestManager _manifestManager;

	private readonly IGamedataManager _gamedataManager;

	private readonly IGamedataResolver _gamedataResolver;

	private readonly IGamedataReferenceIndexReader _gamedataIndexReader;

	private readonly IStateManager _stateManager;

	private ClientExperiment _experimentTarget;

	private ClientExperiment _experimentLoaded;

	private ClientExperiment _experimentStaged;

	private GamedataIdentifier _gamedataLatest;

	private GamedataIdentifier _gamedataStaged;

	private GamedataIdentifier _gamedataForced;

	private GamedataSet _gamedataLoaded;

	public ClientExperiment ExperimentLoaded => null;

	public GamedataIdentifier GamedataLoaded => null;

	public DefaultTowerService(Log logger, ClientIdentifier clientIdentifier, IClientManifestManager manifestManager, IGamedataManager gamedataManager, IGamedataResolver gamedataResolver, IGamedataReferenceIndexReader gamedataIndexReader, IStateManager stateManager, Configuration configuration = null)
	{
	}

	public Task<ClientManifest> LoadManifest(CancellationToken ct)
	{
		return null;
	}

	public Task<GamedataObjects> LoadGamedata(CancellationToken ct)
	{
		return null;
	}

	public Task<GamedataObjects> LoadGamedata(string[] objectNames, CancellationToken ct)
	{
		return null;
	}

	public Task<(ClientExperiment, GamedataOrigin, GamedataSet, GamedataObjects)> LoadGamedataWithMetaInformation(string[] objectNames, CancellationToken ct)
	{
		return null;
	}

	public Task<(ClientManifest, bool)> UpdateManifest(CancellationToken ct)
	{
		return null;
	}

	public Task<GamedataSet> StageGamedataUpdate(CancellationToken ct)
	{
		return null;
	}

	public Task ApplyGamedataUpdate(CancellationToken ct)
	{
		return null;
	}

	public Task SetExperiment(ClientExperiment experiment, CancellationToken ct)
	{
		return null;
	}

	public Task ClearExperiment(CancellationToken ct)
	{
		return null;
	}

	public Task ClearOverride(CancellationToken ct)
	{
		return null;
	}

	private Task<GamedataIdentifier> ReadCurrentGamedataIdentifier(CancellationToken ct)
	{
		return null;
	}

	private Task<(string, ClientExperiment, GamedataOrigin)> ReadCurrentGamedataKey(CancellationToken ct)
	{
		return null;
	}
}
