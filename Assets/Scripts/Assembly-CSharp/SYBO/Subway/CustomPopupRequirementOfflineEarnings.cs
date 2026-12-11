using SYBO.Subway.Meta.Data;

namespace SYBO.Subway
{
	public class CustomPopupRequirementOfflineEarnings : CustomPopupRequirementRewardedpopup<OfflineEarningsRewardedPopupData>
	{
		protected override OfflineEarningsRewardedPopupData GetPopup()
		{
			return null;
		}

		protected override bool OnValidate(OfflineEarningsRewardedPopupData popupData)
		{
			return false;
		}

		private int GetOfflineEarnings(OfflineEarningsRewardedPopupData offlineEarningsData)
		{
			return 0;
		}
	}
}
