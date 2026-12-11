using SYBO.Components.Localization.UIIntegration;
using SYBO.Subway.Meta.Data;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class CurrencyShopWidget : ProductShopWidget
	{
		[SerializeField]
		private TextMeshProLocalized _previousProductName;

		[SerializeField]
		private TextMeshProLocalized _currentProductName;

		[SerializeField]
		private PurchaseDisplay _purchaseDisplay;

		[SerializeField]
		private GameObject _bannerGroup;

		[SerializeField]
		private TMP_Text _bannerText;

		[SerializeField]
		private UIElementColorReceiver _colorSchemaReceiver;

		private ShopPromotionDisplayData _promotionDisplayData;

		protected override void RefreshWidget()
		{
		}

		protected override void BuildProduct()
		{
		}

		private void ApplyColorSchema(string schemaID)
		{
		}

		public override string GetBreadcrumbNotificationPath(ShopWidgetData data)
		{
			return null;
		}
	}
}
