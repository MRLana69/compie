using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class BundleShopWidget : ProductShopWidget
	{
		[SerializeField]
		private bool _isValuePack;

		public override bool ShouldShowWidget(ShopWidgetData data)
		{
			return false;
		}
	}
}
