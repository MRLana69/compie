using SYBO.Components.UI;
using SYBO.Subway.Meta.Data;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class SingleProductPromotionPopup : PromotionPopup
	{
		[SerializeField]
		private Image _promotionIcon;

		[SerializeField]
		private Image _promotionWidgetImage;

		[SerializeField]
		private ImageLoader _promotionIconLoader;

		[SerializeField]
		private ImageLoader _promotionImageLoader;

		[SerializeField]
		private ProductWidget _productWidget;

		[SerializeField]
		private PriceDisplay _priceDisplay;

		[SerializeField]
		private SYBOButton _viewButton;

		public override void PrepareShow()
		{
		}

		private void OnLastRewardShown()
		{
		}

		private void OnPurchasedItem(ProductData data)
		{
		}

		public override void Hide()
		{
		}

		protected override void ApplyStateInfo(ProductPromotionStateInfo stateInfo)
		{
		}

		private void LoadImages()
		{
		}

		private void UpdateButton(PopupPromotionDisplayData displayData, ScheduledPromotionData data)
		{
		}

		protected virtual void SetProducts()
		{
		}
	}
}
