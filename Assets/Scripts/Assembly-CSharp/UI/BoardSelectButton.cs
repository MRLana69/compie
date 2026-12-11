using System;
using Data.Managers;
using Info;
using Kiloo.Common.Ads;
using UI.Generic.Layout;
using UnityEngine;

namespace UI
{
	public class BoardSelectButton : MonoBehaviour
	{
		private enum ButtonStates
		{
			Buy = 0,
			Select = 1,
			Trial = 2,
			BuyWithInapp = 3,
			Unselect = 4,
			LockedTheme = 5,
			WatchVideo = 6,
			GetNow = 7,
			NoAvailableVideo = 8,
			View = 9
		}

		private enum StickerType
		{
			None = 0,
			Event = 1,
			Limited = 2,
			Gift = 3
		}

		private enum VideoState
		{
			Ready = 0,
			Failed = 1,
			Loading = 2
		}

		[SerializeField]
		private GameObject _buy;

		[SerializeField]
		private UILabel _priceLabel;

		[SerializeField]
		private UISprite _keySprite;

		[SerializeField]
		private UISprite _coinSprite;

		[SerializeField]
		private HorizontalLayout _buyLayout;

		[SerializeField]
		private GameObject _select;

		[SerializeField]
		private UILabel _labelSelected;

		[SerializeField]
		private GameObject _watchVideo;

		[SerializeField]
		private GameObject _videoSprite;

		[SerializeField]
		private UISprite _loadingSprite;

		[SerializeField]
		private UISprite _spacingSprite;

		[SerializeField]
		private UILabel _watchVideoLabel;

		[SerializeField]
		private UILabel _watchVideoSubLabel;

		[SerializeField]
		private HorizontalLayout _watchVideoLayout;

		[SerializeField]
		private VerticalLayout _watchVideoLabelLayout;

		[Space]
		[SerializeField]
		private GameObject _lockedBoardContent;

		[SerializeField]
		private UILabel _progressLabel;

		[SerializeField]
		private UISprite _tokenSprite;

		[SerializeField]
		private HorizontalLayout _lockedBoardLayout;

		[SerializeField]
		private GameObject _trial;

		[SerializeField]
		private UILabel _labelTry;

		[SerializeField]
		private GameObject _buyWithInapp;

		[SerializeField]
		private UILabel _labelBuyWithInapp;

		[SerializeField]
		private GameObject _unselect;

		[SerializeField]
		private UILabel _labelUnselect;

		[SerializeField]
		private GameObject _lockedThemeContent;

		[SerializeField]
		private UISprite _lockedKeySprite;

		[SerializeField]
		private UISprite _lockedCoinSprite;

		[SerializeField]
		private UILabel _notAvailableThemeAmount;

		[SerializeField]
		private UILabel _notAvailableThemeFeedback;

		[SerializeField]
		private HorizontalLayout _themeToplayout;

		[SerializeField]
		private HorizontalLayout _themeBottomLayout;

		[SerializeField]
		private GameObject _getNowContent;

		[SerializeField]
		private GameObject _viewContent;

		[SerializeField]
		private UILabel _viewLabel;

		[SerializeField]
		private UISprite _backgroundSticker;

		[SerializeField]
		private UISprite _eventIcon;

		[SerializeField]
		private UISprite _giftIcon;

		[SerializeField]
		private UISprite _limitedIcon;

		public Action onPurchaseSuccessful;

		public Action onPurchaseFailed;

		private Boards.BoardId _boardId;

		private int _currentThemeIndex;

		private UIButtonOverlayOff _uiButtonOverlayOff;

		private bool _purchaseInProgress;

		private bool _hasInited;

		private bool _shouldShowEventIndicatorsForTryBoardsEvent;

		private bool _shouldShowEventIndicatorsForBuyLimitedBoardsEvent;

		private bool _shouldShowExpirationTimeForBoardBundleSale;

		private int _videoCacheRetry;

		private bool _didWatchVideo;

		private bool _shouldLogWatchVideoData;

		private VideoState _currentVideoState;

		private BoardManager.ScreenContext _screenContext;

		private ButtonStates _activeState;

		public void SetCurrentThemeIndex(int index)
		{
		}

		public void UpdateCurrentThemeIndex()
		{
		}

		private void SetSticker(StickerType type)
		{
		}

		public void UpdateSticker(Boards.BoardId boardId, int themeIndex)
		{
		}

		private bool IsBoardOrThemeFree(Boards.BoardId boardId, int themeIndex = -1)
		{
			return false;
		}

		private void SetButtonState(ButtonStates state)
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		public void SendFlurryLogForBirthdayBoard()
		{
		}

		public void InitButton(BoardManager.ScreenContext newContext)
		{
		}

		public bool DoesCurrentBoardMatchEvent()
		{
			return false;
		}

		private bool CurrentlyShownBoardMatchesTrySpecialPowerBoard()
		{
			return false;
		}

		private bool CurrentlyShownBoardMatchesLimitedExpiredBoardEvent()
		{
			return false;
		}

		private bool CurrentlyShownBoardMatchesBoardBundleEvent()
		{
			return false;
		}

		private void OnChangedCurrentlyShownBoardModel()
		{
		}

		private void SetTryHoverboardUI()
		{
		}

		private void SetSelectHoverboardUI()
		{
		}

		private void SetBuyHoverboardUI()
		{
		}

		private void SetBuyBoardThemeUI()
		{
		}

		private void SetSelectBoardThemeUI()
		{
		}

		private void SetUnselectBoardThemeUI()
		{
		}

		private void SetSelectLockedTheme()
		{
		}

		private void BuyHoverboardWithInapp()
		{
		}

		private void SetToSelectGreenState()
		{
		}

		private void SetToViewState()
		{
		}

		private void SetToSelectedBlueState()
		{
		}

		private void SetToUnselectBlueState()
		{
		}

		private void SetToLockedBoard()
		{
		}

		private void SetWatchVideo()
		{
		}

		public void OnClick()
		{
		}

		private void ActivateTheme(Boards.BoardId boardId, int themeIndex, bool allowSignatureAnimation)
		{
		}

		private void DeactivateTheme(Boards.BoardId boardId, int themeIndex)
		{
		}

		private void OnFailedToCacheVideo(AdCacheSlotInfo adCacheSlotInfo)
		{
		}

		private void OnCachedVideo(AdCacheSlotInfo adCacheSlotInfo, bool wasAlreadyCached)
		{
		}

		private void OnFinishedWatchingVideo()
		{
		}

		public void PurchaseSuccessful(bool isBoardTheme = false, int themeIndex = 0)
		{
		}

		private void BoardPurchaseSuccessful()
		{
		}

		private void BoardThemePurchaseSuccessful(int themeIndex)
		{
		}

		public void PurchaseFailure()
		{
		}
	}
}
