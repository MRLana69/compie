using System;
using System.Collections.Generic;
using Info;
using Missions;
using SYBO.Subway.Info;

namespace UI.Screens.RewardManagement
{
	public class CelebrationReward
	{
		public CelebrationRewardOrigin CelebrationRewardOrigin;

		public CelebrationRewardType rewardType;

		public UnlockItemSource unlockItemSource;

		public int amount;

		public Characters.CharacterId characterId;

		public int characterOutfitIndex;

		public Boards.BoardId boardId;

		public Trophies.Trophy trophyType;

		public UpgradeType upgradeType;

		public long Uid;

		public AwardTierType awardTierType;

		public string awardTitle;

		public int rank;

		public int score;

		public int weekNumber;

		public Hoverboard.BoardAbility boardPower;

		public int characterEventCompleted;

		public string description;

		public List<HoverboardThemes.ThemeIdentifier> bundledThemes;

		public string kilooAnalyticsSourceId;

		public ObtainableItemSource syboAnalyticsSource;

		public long syboAnalyticsSourceId;

		public string syboAnalyticsSourceMetaOrNull;

		[Obsolete]
		public override string ToString()
		{
			return null;
		}

		[Obsolete]
		public void PopulateFromString(string rewardAsString)
		{
		}

		private void ResetToDefaultValues()
		{
		}
	}
}
