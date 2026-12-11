using SYBO.Components.Localization.UIIntegration;
using SYBO.Components.UI;
using SYBO.Subway.Meta.Data;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class MultiplierUpgradeSlice : Slice
	{
		[SerializeField]
		private TMP_Text _headerText;

		[SerializeField]
		private TMP_Text _descriptionText;

		[SerializeField]
		private PriceDisplay _priceDisplay;

		[SerializeField]
		private MultiplierUpgradeWidget _multiplierWidget;

		[SerializeField]
		private SeasonHuntTokenImageLoader _tokenLoader;

		[SerializeField]
		private TextMeshProLocalized _durationTimeField;

		[SerializeField]
		private GameObject _iconContainer;

		[SerializeField]
		private ImageLoader _iconLoader;

		private PurchaseFlowController _purchaseFlowController;

		private MultiplierUpgradeStateInfo _info;

		public override void PrepareShow()
		{
		}

		public override void PrepareHide()
		{
		}

		private void HandlePurchaseCompleted(ProductData obj)
		{
		}

		private string GetRemainingTime()
		{
			return null;
		}

		private ModifierSubType GetMultipliedType()
		{
			return ModifierSubType.Coin;
		}

		public void OnPurchasedClicked()
		{
		}
	}
}
