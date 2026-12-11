using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SYBO.Core.Logging;
using SYBO.Core.Storage;

namespace SYBO.Addressables;

public class BuildContentVersionReadWriter
{
	private readonly IStorage _storage;

	private readonly Log _logger;

	public BuildContentVersionReadWriter(IStorage storage, Log log)
	{
	}

	public BuildContentVersionReadWriter(Log log)
	{
	}

	public Task<Dictionary<string, string>> ReadBuildContentVersionData(CancellationToken ct)
	{
		return null;
	}

	public Task WriteBuildContentVersionData(Dictionary<string, string> buildContentVersionData, CancellationToken ct)
	{
		return null;
	}
}
