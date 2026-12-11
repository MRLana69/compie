using System.IO;
using System.Threading;
using System.Threading.Tasks;
using SYBO.Core.Logging;

namespace SYBO.Tower;

public class PrioritizedGamedataReader : IGamedataReader
{
	private readonly IGamedataReader[] _readers;

	private readonly Log _logger;

	public PrioritizedGamedataReader(Log logger, params IGamedataReader[] readers)
	{
	}

	public Task<Stream> ReadManifest(GamedataIdentifier identifier, CancellationToken ct)
	{
		return null;
	}

	public Task<Stream> ReadObject(GamedataObjectIdentifier identifier, CancellationToken ct)
	{
		return null;
	}
}
