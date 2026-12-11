using UI.Screens.RewardManagement;

namespace UI.VideoAdPrizes
{
	public class VideoAdPrize
	{
		public VideoAdPrizeType prizeType { get; private set; }

		private int amount { get; set; }

		public bool hasBeenRewarded { get; private set; }

		public VideoAdPrize(VideoAdPrizeType prizeType, int amount = 1)
		{
		}

		private CelebrationReward CreateCelebrationReward()
		{
			return null;
		}

		private CelebrationReward CreateMysteryBox(MysteryBox.Type mysteryBoxType, CelebrationRewardOrigin celebrationRewardOrigin)
		{
			return null;
		}

		private CelebrationReward CreateCurrencyReward(int amountOfCurrencyToGive, CelebrationRewardType celebrationRewardType)
		{
			return null;
		}

		public void GiveReward(UnlockItemSource rewardSource)
		{
		}

		public string AsString()
		{
			return null;
		}

		private string GetPrizeTypeAsString()
		{
			return null;
		}
	}
}
