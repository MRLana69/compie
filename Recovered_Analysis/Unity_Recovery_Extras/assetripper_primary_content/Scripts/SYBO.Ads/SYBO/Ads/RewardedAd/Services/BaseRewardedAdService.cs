using SYBO.Ads.Services;

namespace SYBO.Ads.RewardedAd.Services;

public class BaseRewardedAdService : BaseAdService
{
	public override bool IsValidInstance()
	{
		return false;
	}
}
