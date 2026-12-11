using System;
using System.Threading;
using SYBO.Ads.Services;

namespace SYBO.Ads.Network.RewardedAd;

public class MobileRewardedAdRequest : AdRequest
{
	public MobileRewardedAdRequest(string placementName, Action<AdResponse> response, CancellationTokenSource tokenSource, RequestType type)
		: base(null, null, null, RequestType.Single)
	{
	}

	public MobileRewardedAdRequest(string placementName, Action<AdResponse> response, CancellationTokenSource tokenSource, int retries, int timeout, RequestType type = RequestType.Multiple)
		: base(null, null, null, RequestType.Single)
	{
	}
}
