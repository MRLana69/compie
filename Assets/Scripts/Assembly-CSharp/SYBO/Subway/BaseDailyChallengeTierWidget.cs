using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public abstract class BaseDailyChallengeTierWidget : BaseChallengeRewardWidget
	{
		[SerializeField]
		private ModularRewardWidget[] _rewardWidgets;

		[SerializeField]
		private ModularRewardWidget _uniqueRewardWidget;

		[SerializeField]
		protected GameObject _rewardsRoot;

		[SerializeField]
		private GameObject _uniqueRewardRoot;

		[SerializeField]
		private GameObject _upperTierElementsRoot;

		[SerializeField]
		private GameObject _lowerTierElementsRoot;

		public void SetWidgetIndex(int index, int totalWidgetCount)
		{
		}

		protected void RefreshRewards()
		{
		}

		private void RefreshRegularTier()
		{
		}

		private void RefreshReward(ModularRewardWidget widget, RewardItemData rewardData)
		{
		}

		public RectTransform GetRewardRootForFlyingSprite(RewardItemData rewardItemData)
		{
			return null;
		}
	}
}
