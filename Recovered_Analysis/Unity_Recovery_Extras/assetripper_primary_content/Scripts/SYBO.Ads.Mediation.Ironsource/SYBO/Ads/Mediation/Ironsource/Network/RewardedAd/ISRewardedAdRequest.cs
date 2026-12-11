using System;
using System.Threading;
using SYBO.Ads.Network.RewardedAd;
using SYBO.Ads.Services;

namespace SYBO.Ads.Mediation.Ironsource.Network.RewardedAd;

public class ISRewardedAdRequest : MobileRewardedAdRequest
{
	public Action OnManualLoadTriggered;

	public bool ManualAdLoadEnabled { get; }

	public ISRewardedAdRequest(string placementName, Action<AdResponse> response, CancellationTokenSource tokenSource, RequestType type, bool manualLoadEnabled)
		: base(null, null, null, RequestType.Single)
	{
	}

	public ISRewardedAdRequest(string placementName, Action<AdResponse> response, CancellationTokenSource tokenSource, int retries, int timeout, RequestType type = RequestType.Multiple, bool manualLoadEnabled = false)
		: base(null, null, null, RequestType.Single)
	{
	}
}
