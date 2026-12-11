using System.Diagnostics;
using SYBO.Ads.Data;
using SYBO.Core.Logging;

namespace SYBO.Ads.RewardedAd;

public abstract class AbstractRewardedAd
{
	private IRewardedAdListener _listener;

	protected readonly Log _logger;

	private readonly Stopwatch _watch;

	private Placement _placement;

	protected string placementName;

	public string PlacementName => null;

	public RewardedAdStatus Status { get; private set; }

	public bool IsActive => false;

	public bool IsAdPlaying => false;

	public long LoadingTimeMS { get; private set; }

	public AbstractRewardedAd(Log logger, string placementName, IRewardedAdListener listener)
	{
	}

	public void RemoveListener()
	{
	}

	protected abstract void Dispose();

	internal bool Play()
	{
		return false;
	}

	protected abstract void PresentAd();

	protected void OnRewardedAdShown()
	{
	}

	protected void OnRewardedAdSuccess(Placement placement)
	{
	}

	protected void OnRewardedAdClosed()
	{
	}

	protected void OnRewardedAdFailure()
	{
	}
}
