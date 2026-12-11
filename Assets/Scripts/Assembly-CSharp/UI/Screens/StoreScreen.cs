using System;
using System.Collections.Generic;
using InApp;
using Kiloo.Common.Backend.PurchaseValidation;
using SYBO.Subway.Promotion;
using UI.Generic.Layout;
using UI.Helpers.WelcomePack;
using UI.Screens.StoreScreenInternal;
using UI.ShopInternal;
using UnityEngine;

namespace UI.Screens
{
	public class StoreScreen : UIScreen
	{
		protected const string ONLINE_SETTINGS_KEY_WEEKEND_SALE_NAME = "discount_deal_name";

		protected const string ONLINE_SETTINGS_KEY_WEEKEND_SALE_END_TIME = "discount_end_time";

		private const int SEGMENT_SPACING_HEIGHT = 13;

		private const int ELEMENT_SPACING_HEIGHT = 8;

		[SerializeField]
		private UIScrollView _scrollView;

		[SerializeField]
		private Layout _contentLayout;

		[SerializeField]
		private UITexture _coloredSpacing;

		[SerializeField]
		private ShopHeader _shopHeaderPrefab;

		private ShopHeader _shopHeaderInstance;

		[SerializeField]
		private SegmentDivider _segmentDividerPrefab;

		private SegmentDivider.SegmentDividerPayload _firstSegmentDivider;

		[SerializeField]
		private VerticalLayout _limitedDealsContainerLayoutPrefab;

		[SerializeField]
		private TableLayout _smallContainerLayoutPrefab;

		[SerializeField]
		private StoreContainerSmall _purchaseContainerPrefab;

		[SerializeField]
		private StoreEventContainerSmall _storeEventContainerSmallPrefab;

		[SerializeField]
		private StoreEventContainerSmall _storeEventContainerBigPrefab;

		[SerializeField]
		private StoreBundleContainer _storeBundleContainerPrefab;

		[SerializeField]
		private StoreEventFillerContainerSmall _smallTokenSaleEventPrefab;

		[SerializeField]
		private WelcomePackBannerHelper _welcomePackCellPrefab;

		[SerializeField]
		private WeekendSaleBanner _weekendSaleBanner;

		private WeekendSaleBanner _weekendSaleBannerInstance;

		[SerializeField]
		private DoubleCoinsCell _doubleCoinsPrefab;

		[SerializeField]
		private StarterPack _starterPackPrefab;

		[SerializeField]
		private GameObject _restorePrefab;

		[SerializeField]
		private string _promotionFolder;

		[SerializeField]
		private string _eventSaleFolder;

		private List<PromotionDefinition> _promotions;

		private List<StoreEventContainerPayload> _eventSales;

		private bool _dailyGiftCurrentlyAvailable;

		private static bool _refreshOnNextShow;

		private bool _subscribedToEvents;

		private bool _firstPurchaseBonusBannerShown;

		private bool _safeAreaHandled;

		private bool _tokensAvailablePreviously;

		private bool _freeTokenBoxAvailablePreviously;

		private bool _doubleCoinsOwnedPreviously;

		private bool _firstPurchaseCharacterOwnedPreviously;

		private TimeSpan _tempTimeLeft;

		private static StoreInterestPoint _interestPoint;

		private Transform _mysteryBoxObject;

		private Transform _saleObject;

		private Transform _limitedDealsObject;

		private SpringPanel sp;

		private static bool _scrollToInterestPoint;

		private float _scrollviewTopPosition;

		private bool refreshScreenPos;

		private List<string> _currentScreenContent;

		public static void RefreshOnNextShow()
		{
		}

		public static void ScrollToInterestPointOnNextShow(StoreInterestPoint newPoint)
		{
		}

		public override string GetFlurryName()
		{
			return null;
		}

		protected override void Init()
		{
		}

		protected override void Show()
		{
		}

		private bool ScreenContentChanged()
		{
			return false;
		}

		protected override void Hide()
		{
		}

		private void HandleSafeArea()
		{
		}

		public override void GainFocus()
		{
		}

		private void SubscribeToEvents()
		{
		}

		private void UnsubscribeFromEvents()
		{
		}

		private void CreateLimitedDeals()
		{
		}

		private void CreateSpecialDeals()
		{
		}

		private void CreateSpecialDealCells()
		{
		}

		private void CreatePurchases()
		{
		}

		private void CreateHeader()
		{
		}

		private void CreatePurchaseEntries(List<InAppItemModel> purchases, bool setSaleObject)
		{
		}

		private void CreateWeekendSaleBanner(WeekendSaleBanner.WeekendSaleType type)
		{
		}

		private void CreateSegmentDivider(SegmentDivider.SegmentDividerPayload payload)
		{
		}

		private void CreateSpacer(int height)
		{
		}

		private void RefreshContent()
		{
		}

		private void DestroyContent()
		{
		}

		private void FillTable()
		{
		}

		private void ScrollToInterestPoint()
		{
		}

		private List<string> CreateContentList()
		{
			return null;
		}

		private void CenterOnTransform(Transform target)
		{
		}

		private void OnProductRequestDone()
		{
		}

		private void OnPurchaseSuccess(string productId, bool wasRestored, IPurchaseValidationResult validationResult)
		{
		}

		private void OnOnlineSettingsFinishedDownloading()
		{
		}

		private void LogError(string message)
		{
		}
	}
}
