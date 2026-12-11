using System;
using System.Threading;
using SYBO.Ads.Services;

namespace SYBO.Ads.Network.Interstitial;

public class MobileInterstitialRequest : AdRequest
{
	public MobileInterstitialRequest(string placementName, Action<AdResponse> OnResponse, CancellationTokenSource tokenSource, RequestType requestType = RequestType.Multiple)
		: base(null, null, null, RequestType.Single)
	{
	}

	public MobileInterstitialRequest(string placementName, Action<AdResponse> response, CancellationTokenSource tokenSource, int retries, int timeout, RequestType type = RequestType.Multiple)
		: base(null, null, null, RequestType.Single)
	{
	}
}
