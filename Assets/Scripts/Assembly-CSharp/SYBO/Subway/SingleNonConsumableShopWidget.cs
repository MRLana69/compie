using System;
using System.Collections.Generic;
using SYBO.Components.Localization.UIIntegration;
using SYBO.Components.UI;
using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class SingleNonConsumableShopWidget : ShopWidget
	{
		[SerializeField]
		private PriceDisplay _priceDisplay;

		[SerializeField]
		private TextMeshProLocalized _nonConsumableName;

		[SerializeField]
		private AddedMultiplierWidget _multiplierWidget;

		[SerializeField]
		private bool _showWhenOwned;

		[SerializeField]
		private GameObject[] _objectsToActivateOnOwned;

		[SerializeField]
		private GameObject[] _objectsToDeactivateOnOwned;

		[SerializeField]
		private SYBOButton _button;

		[SerializeField]
		private BreadcrumbNotificationNode _notificationNode;

		[SerializeField]
		private PromotionSingleItemColorReceiver _colorReceiver;

		private PromotionData _promotionData;

		protected virtual string ProductName => null;

		private Currency GetCost => null;

		protected virtual bool IsAlreadyOwned(ProductData product)
		{
			return false;
		}

		protected virtual IReadOnlyList<AddedScoreMultiplier> GetAddedMultipliers()
		{
			return null;
		}

		public override void BuildElement(ShopWidgetData data, int index = -1, Action<ShopWidget> onUpdateLayout = null)
		{
		}

		protected override void RefreshWidget()
		{
		}

		public override bool ShouldShowWidget(ShopWidgetData data)
		{
			return false;
		}

		private void UpdateOwnedState(ShopWidgetData data)
		{
		}

		private void UpdateColors()
		{
		}

		private void SetName()
		{
		}

		private string GetProductName()
		{
			return null;
		}

		public virtual void HandleOnClickButton()
		{
		}

		private void UpdateMultiplier()
		{
		}

		protected virtual string GetNotificationPath()
		{
			return null;
		}

		public void UpdateNotification()
		{
		}

		protected override void OnDestroy()
		{
		}
	}
}
