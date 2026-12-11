using System;
using SYBO.Ads.RewardedAd;
using SYBO.Core.Logging;

namespace SYBO.Ads.Mediation.Ironsource.RewardedAd;

public class IronSourceRewardedAd : AbstractRewardedAd
{
	private const int CloseDelayTimeInMills = 2000;

	private readonly Action _onClose;

	private bool adIsClosing;

	private bool delayCloseRewardedVideoAd;

	public IronSourceRewardedAd(Log logger, string placementName, IRewardedAdListener listener, Action onAdClosed)
		: base(null, null, null)
	{
	}

	protected override void PresentAd()
	{
	}

	private void OnRewardedVideoAdRewardedEvent(IronSourcePlacement ironSourcePlacement)
	{
	}

	private void OnRewardedVideoAdClosed()
	{
	}

	private void OnRewardedVideoAdShowFailedEvent(IronSourceError error)
	{
	}

	protected override void Dispose()
	{
	}
}
