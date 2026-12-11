using SYBO.Subway.Meta.Data;

namespace SYBO.Subway
{
	public interface IRewardViewProvider
	{
		ViewConfigId View { get; }

		bool ShouldUseView(RewardType rewardType, RewardPlacement placement);
	}
}
