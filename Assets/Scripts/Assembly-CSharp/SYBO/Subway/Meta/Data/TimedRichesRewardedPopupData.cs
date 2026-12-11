using System;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class TimedRichesRewardedPopupData : RewardedPopupData
	{
		public float Countdown;

		public string LootTableFirstRewardId;

		public string LootTableSecondRewardId;

		public LootTableData LootTableFirstReward => null;

		public LootTableData LootTableSecondReward => null;
	}
}
