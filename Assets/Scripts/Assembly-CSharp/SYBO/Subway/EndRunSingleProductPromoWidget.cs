using System;
using SYBO.Components.Localization.UIIntegration;
using SYBO.Components.UI;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class EndRunSingleProductPromoWidget : MonoBehaviour
	{
		[SerializeField]
		private TextMeshProLocalized _headlineText;

		[SerializeField]
		private SYBOButton _button;

		[SerializeField]
		private GameObject _badgeRoot;

		[SerializeField]
		private TextMeshProLocalized _badgeText;

		[Space]
		[SerializeField]
		private ImageLoader _promoImageLoader;

		[SerializeField]
		private ThumbnailsElasticRowWidget _thumbnailsElasticRowWidget;

		[SerializeField]
		private PromotionColorSchemaReceiver _colorSchemaReceiver;

		private ScheduledPromotionData _scheduledPromotionData;

		private PromotionData _data;

		private BasePromotionDisplayData _displayData;

		private PurchaseFlowController _purchaseFlowController;

		private Action _purchaseCallback;

		public void SetData(BasePromotionDisplayData displayData, ScheduledPromotionData data, Action purchaseCallback = null)
		{
		}

		public void Cleanup()
		{
		}

		private void Refresh()
		{
		}

		private void ApplyColorSchema()
		{
		}

		private void UpdateThumbnails()
		{
		}

		private void RefreshBadge()
		{
		}

		public void RemoveListeners()
		{
		}
	}
}
