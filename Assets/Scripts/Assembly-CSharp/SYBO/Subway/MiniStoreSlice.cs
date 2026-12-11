using System.Collections.Generic;
using SYBO.Components.UI;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class MiniStoreSlice : Slice
	{
		private const string SingleCurrencyItemId = "singleCurrencyItems";

		[SerializeField]
		private Transform _scrollViewContent;

		[SerializeField]
		private ShopWidgetCollection _shopWidgetCollection;

		[SerializeField]
		private GameObject _boombotWidget;

		private PurchaseFlowController _purchaseFlowController;

		private List<ShopWidgetData> _coinWidgets;

		private List<ShopWidgetData> _keyWidgets;

		public override void PrepareShow()
		{
		}

		public override void PrepareHide()
		{
		}

		private void SelectValidWidgets(ShopWidgetData[] shopWidgetData)
		{
		}

		private void OnPurchaseSuccess(ProductData data)
		{
		}
	}
}
