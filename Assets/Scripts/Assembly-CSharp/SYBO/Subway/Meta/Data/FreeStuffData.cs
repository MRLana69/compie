using System;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class FreeStuffData
	{
		[Required]
		public string WeeklyFacebookGiftTimeSlotId;

		[Required]
		public int FreeLootBoxTime;

		[Required]
		public int MaxAdLootBoxes;

		[Required]
		public RewardItemData[] AdditionalFacebookConnectRewards;

		public TimeSlotData WeeklyFacebookGiftTimeSlot => null;
	}
}
