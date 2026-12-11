using InApp;
using JetBrains.Annotations;
using UI.ButtonHelpers;
using UI.FreeStuff;
using UI.Generic.Layout;
using UI.Helpers;
using UI.Screens.StoreScreenInternal;
using UnityEngine;

namespace UI.Popups
{
	public class NotEnoughCurrencyPopup : UIPopup
	{
		private enum PopupClosingAction
		{
			None = 0,
			Buy = 1,
			Cancel = 2,
			Ok = 3,
			VideoCoins = 4
		}

		[SerializeField]
		private UIPanel _popupPanel;

		[SerializeField]
		private UILabel _popupTitle;

		[SerializeField]
		private UILabel _popupDescription;

		[SerializeField]
		private GameObject _uiContentCoins;

		[SerializeField]
		private GameObject _uiContentKeys;

		[SerializeField]
		private VerticalLayout _contentVerticalLayout;

		[SerializeField]
		private Transform _dynamicContentRoot;

		[SerializeField]
		private VerticalLayout _dynamicContentVerticalLayout;

		[SerializeField]
		private TableLayout _smallContainerLayoutPrefab;

		[SerializeField]
		private StoreContainerSmall _purchaseContainerPrefab;

		[SerializeField]
		private BoomBotBanner _firstPurchaseBonusBannerPrefab;

		[SerializeField]
		private OkButtonHelper _okButtonPrefab;

		[SerializeField]
		private BuyMoreInStoreLabelHelper _buyMoreInStoreLabelPrefab;

		[SerializeField]
		private GameObject _emptySpaceAboveDynamicContent;

		[SerializeField]
		private GameObject _emptySpaceBelowDynamicContent;

		[SerializeField]
		private UIWidget _bgOutline;

		[SerializeField]
		private UIWidget _closeButton;

		private PopupClosingAction _closingAction;

		private static InAppManagerPopupData _popupData;

		private Layout _smallContainerLayoutInstance;

		private GameObject _coinsForAdButton;

		private GameObject _buyCurrencyButton;

		private GameObject _okButton;

		private GameObject _buyMoreInStorelabel;

		private BoomBotBanner _firstPurchaseBanner;

		private int _newCoinPrice;

		private const string STANDARD_VIDEO_REWARD = "-1";

		private const string VIDEO_AVAIL_YES = "Yes";

		private const string VIDEO_AVAIL_FAIL = "No_caching_failed";

		private const string VIDEO_AVAIL_NO_TRY = "No_caching_not_attempted";

		private const string BUTTON_NAME_CLOSE = "Closed";

		private const string BUTTON_NAME_IAP = "IAP";

		private const string BUTTON_NAME_VIDEO = "Video";

		private const string BUTTON_NO_COOLDOWN = "No Cooldown";

		private const string BUTTON_COOLDOWN = "Cooldown_{0}_watched";

		private string _flurryVideoAvailable;

		private string _flurryButtonName;

		private string _flurryVideoReward;

		private string _flurryCooldownStep;

		private bool _panelDepthHasBeenSet;

		private VideoButtonPayload _videoButtonPayload;

		private bool isInRun => false;

		protected override float screenOffset => 0f;

		public override bool ShouldShowTopBar()
		{
			return false;
		}

		protected override void Show()
		{
		}

		protected override void Hide()
		{
		}

		private void ClearDynamicCells()
		{
		}

		private void OnPurchaseItemClicked()
		{
		}

		private void RefreshPopupContent()
		{
		}

		private void UpdateAnchors()
		{
		}

		private void RefreshStaticContent()
		{
		}

		private void RefreshDynamicContent()
		{
		}

		public override string GetFlurryName()
		{
			return null;
		}

		[UsedImplicitly]
		public void OnOkClicked()
		{
		}

		public override void BackButtonPressed()
		{
		}

		[UsedImplicitly]
		public void OnCancelClicked()
		{
		}

		private void Payout(PopupClosingAction action)
		{
		}
	}
}
