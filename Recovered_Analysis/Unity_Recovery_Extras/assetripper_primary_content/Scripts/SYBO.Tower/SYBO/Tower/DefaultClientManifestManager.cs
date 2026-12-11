using System.IO;
using System.Threading;
using System.Threading.Tasks;
using SYBO.Core.Logging;

namespace SYBO.Tower;

public class DefaultClientManifestManager : IClientManifestManager
{
	private readonly Log _logger;

	private readonly IClientManifestReadWriter _stored;

	private readonly IClientManifestReader _source;

	private readonly IClientManifestReader _locals;

	public DefaultClientManifestManager(Log logger, IClientManifestReadWriter stored, IClientManifestReader builtin, IClientManifestReader remote)
	{
	}

	public Task<ClientManifest> Load(ClientIdentifier identifier, CancellationToken ct)
	{
		return null;
	}

	public Task<ClientManifest> Pull(ClientIdentifier identifier, CancellationToken ct)
	{
		return null;
	}

	private Task<Stream> PullAnyVersion(ClientIdentifier identifier, CancellationToken ct)
	{
		return null;
	}
}
