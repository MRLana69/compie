using SYBO.Components.Localization.UIIntegration;
using SYBO.Subway.Meta.Data;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class SurpriseGiftRewardedPopupSlice : RewardedPopupSlice<SurpriseGiftRewardedPopupData>
	{
		private const string HeaderTextKey = "ui.popups.surpriseGiftHeader";

		[SerializeField]
		private TextMeshProLocalized _headerText;

		[SerializeField]
		private Image _lootboxImage;

		private UIItemVisualsSystem _itemVisualsSystem;

		private RewardItemData _reward;

		protected override void InitializeRewardedPopup()
		{
		}

		protected override void HandleOnWatchedAdSuccess()
		{
		}
	}
}
