using SYBO.Components.Localization.UIIntegration;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class OfflineEarningsRewardedPopupSlice : RewardedPopupSlice<OfflineEarningsRewardedPopupData>
	{
		[SerializeField]
		private TextMeshProLocalized _coinText;

		[SerializeField]
		private TextMeshProLocalized _adButtonText;

		[SerializeField]
		private TextMeshProLocalized _multiplerText;

		private RewardItemData _reward;

		protected override void InitializeRewardedPopup()
		{
		}

		private string GetMultiplierAmountText()
		{
			return null;
		}

		private string GetAdButtonText()
		{
			return null;
		}

		public void HandleOnClaimRewards()
		{
		}

		protected override void HandleOnWatchedAdSuccess()
		{
		}

		protected override void ClosePopup()
		{
		}
	}
}
