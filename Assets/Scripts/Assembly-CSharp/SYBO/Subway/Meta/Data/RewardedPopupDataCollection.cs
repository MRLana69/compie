using System.Collections.Generic;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[ValidatableData]
	public class RewardedPopupDataCollection
	{
		[Required]
		public TimedRichesRewardedPopupData TimedRichesPopup;

		[Required]
		public OfflineEarningsRewardedPopupData OfflineEarningsPopup;

		[Required]
		public SurpriseGiftRewardedPopupData SurpriseGiftPopup;

		[Required]
		public TryItemPopupData[] TryItemPopups;

		private List<RewardedPopupData> _allPopups;

		public List<RewardedPopupData> GetAllPopups()
		{
			return null;
		}

		public RewardedPopupData GetRewardedPopupData(string rewardedPopupID)
		{
			return null;
		}
	}
}
