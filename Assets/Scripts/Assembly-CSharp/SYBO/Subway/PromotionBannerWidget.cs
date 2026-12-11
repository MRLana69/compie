using SYBO.Subway.Meta.Data;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class PromotionBannerWidget : ShopWidget
	{
		[SerializeField]
		private TextMeshProUGUI _headerText;

		[SerializeField]
		private TextMeshProUGUI _descriptionText;

		[SerializeField]
		private UITimeIndicator _timeIndicator;

		[SerializeField]
		private UIElementColorReceiver _colorSchemaReceiver;

		protected PromotionData _promotionData;

		protected ScheduledPromotionData _scheduledPromotionData;

		public override bool ShouldShowWidget(ShopWidgetData data)
		{
			return false;
		}

		protected override void RefreshWidget()
		{
		}

		protected void ApplyPromotionData()
		{
		}

		private void ApplyColorSchema(string schemaID)
		{
		}

		protected virtual ShopPromotionDisplayData GetPromotionDisplayData()
		{
			return null;
		}
	}
}
