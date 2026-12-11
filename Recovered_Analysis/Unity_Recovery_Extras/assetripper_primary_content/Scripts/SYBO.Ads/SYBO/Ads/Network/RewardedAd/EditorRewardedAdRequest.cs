using System;
using System.Threading;
using SYBO.Ads.Configuration;
using SYBO.Ads.Services;

namespace SYBO.Ads.Network.RewardedAd;

public class EditorRewardedAdRequest : AdRequest
{
	public EditorAdConfiguration.RewardedAdRequestConfiguration Configuration { get; private set; }

	public EditorRewardedAdRequest(string placementName, Action<AdResponse> OnResponse, CancellationTokenSource tokenSource, RequestType type, int retries, EditorAdConfiguration.RewardedAdRequestConfiguration config)
		: base(null, null, null, RequestType.Single)
	{
	}
}
