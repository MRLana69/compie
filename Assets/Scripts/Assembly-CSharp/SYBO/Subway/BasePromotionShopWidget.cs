using System;
using SYBO.Components.Localization.UIIntegration;
using SYBO.Components.UI;
using SYBO.Subway.Meta.Data;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public abstract class BasePromotionShopWidget : ShopWidget
	{
		[SerializeField]
		private TextMeshProLocalized _promotionHeaderText;

		[SerializeField]
		private TextMeshProLocalized _promotionBodyText;

		[SerializeField]
		private Image _backgroundImage;

		[SerializeField]
		private ImageLoader _backgroundImageLoader;

		[SerializeField]
		private UITimeIndicator _timeIndicator;

		[SerializeField]
		private GameObject _badgeRoot;

		[SerializeField]
		private TextMeshProLocalized _badgeText;

		[SerializeField]
		protected SYBOButton _widgetButton;

		[SerializeField]
		protected PurchaseDisplay _purchaseDisplay;

		[SerializeField]
		protected PromotionColorSchemaReceiver _colorSchemaReceiver;

		protected ScheduledPromotionData ScheduledPromotionData { get; private set; }

		protected PromotionData PromotionData { get; private set; }

		protected ShopPromotionDisplayData PromotionDisplayData { get; private set; }

		public override void BuildElement(ShopWidgetData data, int index = -1, Action<ShopWidget> onUpdateLayout = null)
		{
		}

		protected override void RefreshWidget()
		{
		}

		protected void CleanupPrevious()
		{
		}

		protected virtual void BuildPromotion()
		{
		}

		protected void SetText(TextMeshProLocalized textDisplay, string localizationKey)
		{
		}

		private void SetBackgroundImage()
		{
		}

		private void ApplyColorSchema()
		{
		}

		protected virtual bool TryValidatePromotion()
		{
			return false;
		}

		protected abstract void BuildProducts();

		protected void SetLowerPurchaseDisplay()
		{
		}

		private void RefreshBadge()
		{
		}

		protected virtual bool ShouldShowAddedValueLabel()
		{
			return false;
		}

		public override bool ShouldShowWidget(ShopWidgetData data)
		{
			return false;
		}

		protected override void OnDestroy()
		{
		}

		protected virtual void HandleOnClickPromotionButton()
		{
		}
	}
}
