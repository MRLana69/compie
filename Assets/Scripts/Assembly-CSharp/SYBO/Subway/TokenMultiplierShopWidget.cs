using System;
using SYBO.Components.Localization.UIIntegration;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class TokenMultiplierShopWidget : TimeLimitedShopWidget
	{
		[SerializeField]
		private TextMeshProLocalized _durationTimeField;

		[SerializeField]
		private SeasonHuntTokenImageLoader _tokenLoader;

		[SerializeField]
		private RectTransform _tooltipAnchor;

		[SerializeField]
		private MultiplierUpgradeWidget _multiplierWidget;

		public override bool ShouldShowWidget(ShopWidgetData data)
		{
			return false;
		}

		protected override void RefreshWidget()
		{
		}

		protected override bool ShouldShowActiveState()
		{
			return false;
		}

		protected override long GetRemainingActiveTime()
		{
			return 0L;
		}

		protected override void OnActiveStateChanged()
		{
		}

		private string GetRemainingTime()
		{
			return null;
		}

		public override void SetRenderElements(Camera renderCamera, Transform modelRoot, Camera orthoCamera = null, Action<bool> _onViewportCatcherChange = null)
		{
		}

		public override void HandleOnClickPurchaseButton()
		{
		}
	}
}
