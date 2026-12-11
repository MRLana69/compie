using SYBO.Components.UI;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class TimeLimitedShopWidget : ShopWidget
	{
		[SerializeField]
		protected SYBOButton _mainButton;

		[SerializeField]
		private ProductWidget _productWidget;

		[SerializeField]
		[Space]
		private UITimeUpdater _uiTimer;

		[SerializeField]
		private GameObject _activeState;

		[SerializeField]
		private GameObject _normalState;

		[Space]
		[SerializeField]
		private PurchaseDisplay _purchaseDisplay;

		protected bool showsActiveState;

		public override void InitializeElement()
		{
		}

		public override bool ShouldShowWidget(ShopWidgetData data)
		{
			return false;
		}

		protected override void RefreshWidget()
		{
		}

		protected virtual bool ShouldShowActiveState()
		{
			return false;
		}

		protected virtual long GetRemainingActiveTime()
		{
			return 0L;
		}

		protected virtual void OnActiveStateChanged()
		{
		}

		private void OnTimerExpired()
		{
		}

		protected override void OnDestroy()
		{
		}
	}
}
