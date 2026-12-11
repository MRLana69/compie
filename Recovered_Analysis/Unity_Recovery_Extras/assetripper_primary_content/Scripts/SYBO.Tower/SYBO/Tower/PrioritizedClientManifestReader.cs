using System.IO;
using System.Threading;
using System.Threading.Tasks;
using SYBO.Core.Logging;

namespace SYBO.Tower;

public class PrioritizedClientManifestReader : IClientManifestReader
{
	private readonly IClientManifestReader[] _readers;

	private readonly Log _logger;

	public PrioritizedClientManifestReader(Log logger, params IClientManifestReader[] readers)
	{
	}

	public Task<Stream> ReadClientManifest(ClientIdentifier identifier, CancellationToken ct)
	{
		return null;
	}
}
