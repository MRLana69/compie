using System.Collections.Generic;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	public class SeasonHuntTier
	{
		public int TierIndex { get; private set; }

		private SeasonHuntRewardState MainRewardState { get; set; }

		public SeasonHuntRewardData MainRewardData { get; private set; }

		public bool IsTimeGated { get; private set; }

		public bool IsClaimable { get; private set; }

		public bool HasSpecialVisuals => false;

		public int TokensRequired => 0;

		public bool IsRepeatingTier { get; private set; }

		public SeasonHuntTier(int tierIndex, SeasonHuntRewardState state, SeasonHuntRewardData data, bool isRepeatingTier = false)
		{
		}

		public void RefreshRewardState(SeasonHuntModel huntState)
		{
		}

		public void Refresh(SeasonHunt hunt)
		{
		}

		public bool HasBeenUnlocked()
		{
			return false;
		}

		public bool IsMainRewardUnlockedOrClaimed()
		{
			return false;
		}

		public bool IsMainRewardClaimed()
		{
			return false;
		}

		public bool IsGift()
		{
			return false;
		}

		public List<SeasonRewardStatus> GetMainRewardStatus()
		{
			return null;
		}

		public RewardItemData[] GetClaimedRewards()
		{
			return null;
		}
	}
}
