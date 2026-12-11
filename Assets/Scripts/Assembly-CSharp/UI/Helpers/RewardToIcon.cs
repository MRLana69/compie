using System.Collections.Generic;
using Info;
using UI.Screens.RewardManagement;

namespace UI.Helpers
{
	public static class RewardToIcon
	{
		public class IconData
		{
			public string SpriteName;

			public UpgradeType UpgradeType;
		}

		private static Dictionary<CelebrationRewardType, string> _rewardData;

		private static IconData[] _upgradeIcons;

		static RewardToIcon()
		{
		}

		public static string GetSpriteNameFromType(CelebrationRewardType rewardType, UpgradeType upgradeType = UpgradeType._notset)
		{
			return null;
		}
	}
}
