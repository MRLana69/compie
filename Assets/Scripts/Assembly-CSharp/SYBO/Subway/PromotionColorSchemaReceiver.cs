using SYBO.Subway.UI.Schemas;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class PromotionColorSchemaReceiver : UIElementColorReceiver
	{
		[SerializeField]
		private TimerColorReceiver _timerColorReceiver;

		[SerializeField]
		private DiscountBadgeColorReceiver _discountBadgeColorReceiver;

		[SerializeField]
		private StripedBackgroundColorReceiver[] _backgroundColorReceivers;

		[SerializeField]
		private TextMeshProUGUI _headlineText;

		[SerializeField]
		private TextMeshProUGUI _descriptionText;

		[SerializeField]
		private TextMeshProUGUI _priceText;

		[SerializeField]
		private TextMeshProUGUI _purchaseInspectText;

		[SerializeField]
		private Image _purchaseOrInspectRibbon;

		[SerializeField]
		private Image[] _rewardBackgrounds;

		[SerializeField]
		private TextMeshProUGUI[] _rewardTexts;

		[SerializeField]
		private ThumbnailsContainerColorReceiver _thumbnailsContainerColorReceiver;

		[SerializeField]
		private Image _ribbonBackground;

		[SerializeField]
		private TextMeshProUGUI _ribbonText;

		private PromotionMixedContentWidgetColorSchema _schema;

		public override void ApplySchema(string schemaID)
		{
		}

		public override void ApplySchema(UIColorSchema schema)
		{
		}
	}
}
