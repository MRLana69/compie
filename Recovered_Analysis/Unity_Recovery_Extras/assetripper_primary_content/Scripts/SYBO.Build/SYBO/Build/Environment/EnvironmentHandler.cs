using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using SYBO.Core.Logging;
using SYBO.Vendor.BetterStreamingAssets;

namespace SYBO.Build.Environment;

public class EnvironmentHandler : IEnvironmentHandler
{
	private readonly Log _logger;

	private readonly IAssetReader _streamingAssetsReader;

	private Task _loadingTask;

	[CompilerGenerated]
	private static Action<BuildEnvironment> m_OnBuildEnvironmentLoaded;

	public static BuildEnvironment CachedBuildEnvironment { get; private set; }

	public bool IsEnvironmentsLoaded => false;

	private static event Action<BuildEnvironment> OnBuildEnvironmentLoaded
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public EnvironmentHandler(Log logger, IAssetReader reader)
	{
	}

	public void LoadEnvironments()
	{
	}

	public void UnloadBuildEnvironment()
	{
	}

	public static void RequestBuildEnvironment(Action<BuildEnvironment> callback)
	{
	}

	public static void RequestClientEnvironment(Action<ClientEnvironment> callback)
	{
	}

	private Task<BuildEnvironment> LoadBuildEnvironmentInternal()
	{
		return null;
	}

	private void UpdateEnvironment(Task<BuildEnvironment> task)
	{
	}
}
