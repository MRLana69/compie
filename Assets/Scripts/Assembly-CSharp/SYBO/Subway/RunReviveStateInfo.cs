using SYBO.Components.UI;

namespace SYBO.Subway
{
	public class RunReviveStateInfo : StateInfo
	{
		public bool ReviveForKeys;

		public bool ReviveForAds;

		public int CurrentKeys;

		public int KeyCost;

		public BaseActiveReviveBonus Bonus;

		public bool HasMultipleRewards => false;

		public RunReviveStateInfo(BaseActiveReviveBonus bonus)
		{
		}
	}
}
