using SYBO.Components.UI;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class DynamicBundleShopWidget : ProductShopWidget
	{
		[SerializeField]
		private PurchaseDisplay _purchaseDisplay;

		[SerializeField]
		private SYBOButton _purchaseFlowButton;

		public override bool ShouldShowWidget(ShopWidgetData data)
		{
			return false;
		}

		protected override void RefreshWidget()
		{
		}

		protected override void HandlePurchaseCompleted(ProductData data)
		{
		}

		public override void CleanupElement()
		{
		}
	}
}
