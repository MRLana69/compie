using SYBO.Ads.RewardedAd.Services;
using SYBO.Ads.Services;

namespace SYBO.Ads.Mediation.Ironsource.RewardedAd.Services;

public class IronSourceRewardedAdService : BaseRewardedAdService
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
