using System;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class DefaultPromotionShopWidget : BasePromotionShopWidget
	{
		[SerializeField]
		private ProductWidget _productWidget;

		public override void SetRenderElements(Camera renderCamera, Transform modelRoot, Camera orthoCamera = null, Action<bool> _onViewportCatcherChange = null)
		{
		}

		protected override bool TryValidatePromotion()
		{
			return false;
		}

		protected override void BuildProducts()
		{
		}

		private void OnClickPurchaseButton(ProductData productData)
		{
		}

		public override void CleanupElement()
		{
		}

		public override string GetBreadcrumbNotificationPath(ShopWidgetData data)
		{
			return null;
		}
	}
}
