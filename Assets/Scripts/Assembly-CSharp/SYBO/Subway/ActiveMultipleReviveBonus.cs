using System.Collections.Generic;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway
{
	public class ActiveMultipleReviveBonus : BaseActiveReviveBonus
	{
		public RewardItemData[] BonusDatas;

		public List<RewardItemData> UnlockedBonusDatas;

		public override bool HasBonus => false;

		public override bool HasMultipleRewards => false;

		public ActiveMultipleReviveBonus(ReviveData reviveData, RewardItemData[] bonusDatas)
			: base(null)
		{
		}

		public void UnlockBonus(int unlockedIndex)
		{
		}
	}
}
