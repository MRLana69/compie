using System;
using SYBO.Components.Localization.UIIntegration;
using SYBO.Components.UI;
using SYBO.Subway.Meta.Data;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class ProductShopWidget : ShopWidget
	{
		[SerializeField]
		protected ProductWidget _productWidget;

		[SerializeField]
		protected GameObject _alreadyOwned;

		[SerializeField]
		private TextMeshProLocalized _promotionHeaderText;

		[SerializeField]
		private TextMeshProLocalized _promotionBodyText;

		[SerializeField]
		protected TMP_Text _timeLeftText;

		[SerializeField]
		protected SYBOButton _purchaseButton;

		[SerializeField]
		protected SYBOButton _viewButton;

		private TimeSpan _previousTimeLeft;

		protected float _timeLeft;

		protected ScheduledPromotionData ScheduledPromotionData { get; private set; }

		protected PromotionData PromotionData { get; private set; }

		protected ShopPromotionDisplayData PromotionDisplayData { get; private set; }

		protected virtual bool IsAlreadyOwned => false;

		public override void BuildElement(ShopWidgetData data, int index = -1, Action<ShopWidget> onUpdateLayout = null)
		{
		}

		public override void SetRenderElements(Camera renderCamera, Transform modelRoot, Camera orthoCamera = null, Action<bool> _onViewportCatcherChange = null)
		{
		}

		protected override void RefreshWidget()
		{
		}

		public override void CleanupElement()
		{
		}

		protected void CleanupPreviousProduct()
		{
		}

		protected virtual void BuildPromotion()
		{
		}

		private void UpdatePromotionInfo()
		{
		}

		private void SetLowerPanelButtons()
		{
		}

		protected virtual void BuildProduct()
		{
		}

		public override bool ShouldShowWidget(ShopWidgetData data)
		{
			return false;
		}

		private void UpdateTimeLeftText()
		{
		}

		private void Update()
		{
		}

		protected override void OnDestroy()
		{
		}

		public virtual void HandleOnClickViewButton()
		{
		}
	}
}
