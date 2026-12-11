using SYBO.Ads.Data;

namespace SYBO.Ads.RewardedAd;

public interface IRewardedAdListener
{
	void OnRewardedAdClosed(RewardedAdStatus status, Placement placement);

	void OnRewardedAdWatchFailure();
}
