using SYBO.Subway.Meta.Data;

namespace SYBO.Subway
{
	public class ActiveSingleReviveBonus : BaseActiveReviveBonus
	{
		public RewardItemData BonusData;

		public string ReviveBonus => null;

		public override bool HasBonus => false;

		public override bool HasMultipleRewards => false;

		public ActiveSingleReviveBonus(ReviveData reviveData, RewardItemData bonusData)
			: base(null)
		{
		}
	}
}
