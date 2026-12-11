using SYBO.Ads.Services;

namespace SYBO.Ads.Interstitial.Services;

public class BaseInterstitialAdService : BaseAdService
{
	public override bool IsValidInstance()
	{
		return false;
	}
}
