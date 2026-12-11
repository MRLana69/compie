using System;
using SYBO.Components.Localization.UIIntegration;
using SYBO.Components.UI;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class SingleItemProductShopWidget : ShopWidget
	{
		private enum OwnedTooltipMode
		{
			None = 0,
			ShowForConsumables = 1,
			ShowForNonConsumables = 2,
			AlwaysShow = 3
		}

		private const string OwnedTooltipText = "ui.store.alreadyPurchased";

		[SerializeField]
		private ModularRewardWidget _rewardWidget;

		[SerializeField]
		private PriceDisplay _priceDisplay;

		[SerializeField]
		private GameObject _viewTextRoot;

		[SerializeField]
		private bool _showWhenOwned;

		[SerializeField]
		private TextMeshProLocalized _ownedText;

		[SerializeField]
		private string _ownedTextConsumables;

		[SerializeField]
		private string _ownedTextNonConsumables;

		[SerializeField]
		private GameObject[] _objectsToActivateOnOwned;

		[SerializeField]
		private GameObject[] _objectsToDeactivateOnOwned;

		[SerializeField]
		private OwnedTooltipMode _ownedTooltipMode;

		[SerializeField]
		private RectTransform _ownedTooltipAnchor;

		[SerializeField]
		private SYBOButton _button;

		[SerializeField]
		private BreadcrumbNotificationNode _notificationNode;

		[SerializeField]
		private PromotionSingleItemColorReceiver _colorReceiver;

		[SerializeField]
		private CrewMultiplierWidget _crewMultiplierWidget;

		private PromotionData _promotionData;

		private string _ownedBannerTextKey;

		public override void BuildElement(ShopWidgetData data, int index = -1, Action<ShopWidget> onUpdateLayout = null)
		{
		}

		public override void SetRenderElements(Camera renderCamera, Transform modelRoot, Camera orthoCamera = null, Action<bool> _onViewportCatcherChange = null)
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		protected override void RefreshWidget()
		{
		}

		public override void CleanupElement()
		{
		}

		public override bool ShouldShowWidget(ShopWidgetData data)
		{
			return false;
		}

		private bool IsAlreadyOwned(ProductData product)
		{
			return false;
		}

		private void ShowPrice()
		{
		}

		private void UpdateOwnedState(ShopWidgetData data)
		{
		}

		private void UpdateCrewStars(RewardItemData rewardItemData)
		{
		}

		private void UpdateColors()
		{
		}

		private void HandleOnClickButton()
		{
		}

		private void ShowTooltip()
		{
		}

		private string GetTooltipText()
		{
			return null;
		}

		private bool ShouldShowTooltip()
		{
			return false;
		}

		private string GetNotificationPath()
		{
			return null;
		}

		public void UpdateNotification()
		{
		}

		private string GetOwnedText()
		{
			return null;
		}
	}
}
