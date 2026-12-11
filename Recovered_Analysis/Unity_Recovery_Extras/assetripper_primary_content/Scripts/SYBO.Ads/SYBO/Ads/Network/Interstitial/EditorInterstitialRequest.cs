using System;
using System.Threading;
using SYBO.Ads.Configuration;
using SYBO.Ads.Services;

namespace SYBO.Ads.Network.Interstitial;

public class EditorInterstitialRequest : AdRequest
{
	public EditorAdConfiguration.InterstitialRequestConfiguration Configuration { get; set; }

	public EditorInterstitialRequest(string placement, Action<AdResponse> onResponse, CancellationTokenSource tokenSource, RequestType type, int retries, EditorAdConfiguration.InterstitialRequestConfiguration config)
		: base(null, null, null, RequestType.Single)
	{
	}
}
