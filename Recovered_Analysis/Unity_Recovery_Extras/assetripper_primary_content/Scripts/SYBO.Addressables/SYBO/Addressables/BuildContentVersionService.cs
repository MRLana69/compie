using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SYBO.Core.Logging;

namespace SYBO.Addressables;

public class BuildContentVersionService
{
	private BuildContentVersionReadWriter _buildContentVersionReadWriter;

	private Dictionary<string, string> _buildContentVersionData;

	private bool _initialized;

	public BuildContentVersionService(Log log)
	{
	}

	private Task Initialize(CancellationToken ctx)
	{
		return null;
	}

	public Task<string> GetBuildContentTag(string buildId, CancellationToken ctx)
	{
		return null;
	}

	public Task AddBuildContentTag(string buildId, string tag, CancellationToken ctx)
	{
		return null;
	}
}
