using SYBO.Subway.UI.Schemas;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class CurrencySalesColorSchemaReceiver : UIElementColorReceiver
	{
		[SerializeField]
		private StripedBackgroundColorReceiver _backgroundColorReceiver;

		[SerializeField]
		private Image[] _bannerBg;

		[SerializeField]
		private TextMeshProUGUI _bannerText;

		[SerializeField]
		private Image _purchasedBannerBg;

		[SerializeField]
		private TextMeshProUGUI _purchasedBannerText;

		[SerializeField]
		private TextMeshProUGUI _productText;

		[SerializeField]
		private TextMeshProUGUI _productDiscountText;

		[SerializeField]
		private Image _crossingOutImage;

		[SerializeField]
		private TextMeshProUGUI _purchaseDisplayPriceText;

		[SerializeField]
		private TextMeshProUGUI _purchaseDisplayInspectText;

		[SerializeField]
		private Image _purchaseDisplayBackground;

		[SerializeField]
		private TextMeshProUGUI _headline;

		[SerializeField]
		private TextMeshProUGUI _description;

		[SerializeField]
		private TimerColorReceiver _timerColorReceiver;

		private CurrencySaleWidgetColorSchema _schema;

		public override void ApplySchema(string schemaID)
		{
		}

		public override void ApplySchema(UIColorSchema schema)
		{
		}
	}
}
