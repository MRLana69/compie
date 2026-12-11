using System.Diagnostics;
using SYBO.Ads.Configuration;
using SYBO.Ads.Services;

namespace SYBO.Ads.Interstitial.Services;

public class EditorInterstitialAdService : BaseInterstitialAdService
{
	private Stopwatch _watch;

	private EditorAdConfiguration.InterstitialRequestConfiguration _configuration;

	protected override void OnStartRequest(AdRequest request)
	{
	}

	protected override bool IsRequestCompleted(AdRequest request)
	{
		return false;
	}

	protected override AdResponse GenerateNewResponse(ResponseStatus status, int id)
	{
		return null;
	}

	public override bool IsValidInstance()
	{
		return false;
	}
}
