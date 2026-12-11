using System;
using SYBO.Components.UI;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class TokenBoxShopWidget : LootBoxProductShopWidget
	{
		[SerializeField]
		private SYBOButton _freePurchaseButton;

		public override void BuildElement(ShopWidgetData data, int index = -1, Action<ShopWidget> onUpdateLayout = null)
		{
		}

		protected override void RefreshWidget()
		{
		}

		public void GiveFreeTokenBox()
		{
		}

		protected override void HandlePurchaseCompleted(ProductData data)
		{
		}

		protected override bool InterestedInProduct(ProductData data)
		{
			return false;
		}

		public override string GetBreadcrumbNotificationPath(ShopWidgetData data)
		{
			return null;
		}

		public override void CleanupElement()
		{
		}
	}
}
