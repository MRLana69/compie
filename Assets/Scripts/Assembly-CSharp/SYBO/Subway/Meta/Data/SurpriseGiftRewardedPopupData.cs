using System;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class SurpriseGiftRewardedPopupData : RewardedPopupData
	{
		public string LootBoxDataId;

		public LootBoxData LootBoxData => null;
	}
}
