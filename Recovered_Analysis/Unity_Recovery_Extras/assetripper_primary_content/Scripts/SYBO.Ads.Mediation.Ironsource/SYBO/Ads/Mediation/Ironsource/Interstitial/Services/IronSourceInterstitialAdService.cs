using SYBO.Ads.Interstitial.Services;
using SYBO.Ads.Services;

namespace SYBO.Ads.Mediation.Ironsource.Interstitial.Services;

public class IronSourceInterstitialAdService : BaseInterstitialAdService
{
	protected override void OnStartRequest(AdRequest request)
	{
	}

	protected override bool IsRequestCompleted(AdRequest request)
	{
		return false;
	}

	public override bool IsValidInstance()
	{
		return false;
	}
}
