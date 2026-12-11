using System;
using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using Kiloo.Common.Ads;
using TopRun;
using UI.Generic.Layout;
using UI.Screens.FrontScreenInternal;
using UnityEngine;

namespace UI.Screens
{
	public class FrontScreen : RunStartScreen
	{
		private enum AnimatingButton
		{
			MyTourButton = 0,
			BottomMenuButtons = 1,
			EventButton = 2,
			QuickVideoButton = 3,
			OfferwallButton = 4,
			BoardBundleButton = 5,
			FirstPurchaseBonusButton = 6,
			PromotionButton = 7,
			WelcomePackButton = 8,
			TokenMysteryBoxButton = 9
		}

		[SerializeField]
		private GameObject[] _tweenButtons;

		[SerializeField]
		private UIWidget[] _widgetFrames;

		[SerializeField]
		private GameObject _discountStickerNormal;

		[SerializeField]
		private GameObject _discountStickerSpecialSale;

		[SerializeField]
		private UISprite _sticker;

		[SerializeField]
		private UISprite _stickerSpecialSale;

		[SerializeField]
		private UISprite _stickerSpecialSaleOutline;

		[SerializeField]
		private BoxCollider _startButtonCollider;

		[SerializeField]
		private Layout _topLeftLayout;

		[SerializeField]
		private GameObject _showEventsPopupButton;

		[SerializeField]
		private UIWidget _myTourContainer;

		[SerializeField]
		private GameObject _myTourButton;

		[SerializeField]
		private Layout _topRightLayout;

		[SerializeField]
		private GameObject _quickVideoButton;

		[SerializeField]
		private GameObject _quickVideoButtonPrefab;

		[SerializeField]
		private GameObject _offerWallButton;

		[SerializeField]
		private GameObject _firstPurchaseBonusButtonPrefab;

		[SerializeField]
		private GameObject _welcomePackButtonPrefab;

		[SerializeField]
		private GameObject _tokenMysteryBoxButtonPrefab;

		private GameObject _promotionButton;

		private GameObject _firstPurchaseBonusButton;

		private GameObject _welcomePackButton;

		private GameObject _tokenMysteryBoxButton;

		private QuickVideoButtonHelper _quickVideoButtonHelper;

		[SerializeField]
		private GameObject _bottomParent;

		[SerializeField]
		private UILabel _shopDiscountLabel1;

		[SerializeField]
		private UILabel _shopDiscountLabel2;

		[SerializeField]
		private UILabel _shopDiscountLabelSingleLine;

		[SerializeField]
		private UILabel _shopDiscountLabelSpecialSale;

		[SerializeField]
		private GuidelineButton _guidelineButtonShop;

		[SerializeField]
		private UILabel _tapToPlayLabel;

		private const int MY_TOUR_WIDE_RIGHT_OFFSET = -106;

		private DateTime _frontScreenShowTimeStamp;

		private const float DEFAULT_INTERSTITIAL_SHOW_ONCACHE_TIMEFRAME = 1.5f;

		private const string INTERSTITIAL_FRONTSCREEN_SHOW_ONCACHE_TIMEFRAME = "interstitial_frontscreen_show_oncache_timeframe";

		private bool _buttonsHaveTweened;

		private Dictionary<AnimatingButton, IEnumerator> _buttonAnimationCoroutines;

		private bool _hasShownConflictStateThisSession;

		private static bool _firstTimeShown;

		private const float LEFT_SLIDEIN_BUTTON_START_OFFSET = -60f;

		private const float RIGHT_SLIDEIN_BUTTON_START_OFFSET = 60f;

		private const float TOP_SLIDEIN_BUTTON_START_OFFSET = 70f;

		private const float BOTTOM_SLIDEIN_BUTTON_START_OFFSET = -110f;

		private float _safeAreaTopOffset;

		private float _safeAreaBottomOffset;

		private bool _hasShownBefore;

		private bool _animationsAllowed;

		private bool _wasAnimationInterrupted;

		private readonly List<AnimatingButton> _completedButtonAnimations;

		private readonly List<AnimatingButton> _isButtonAnimatingNow;

		private bool _hasFlashedVideoButtonInSessionOnce;

		private bool _videoButtonIsFlashing;

		private bool _isApplicationResuming;

		public override string GetFlurryName()
		{
			return null;
		}

		protected override void Init()
		{
		}

		private void OnDestroy()
		{
		}

		protected override void Show()
		{
		}

		protected override void Hide()
		{
		}

		public override void BackButtonPressed()
		{
		}

		private void HookEvents()
		{
		}

		private void UnhookEvents()
		{
		}

		private void CheckForCloudSaveReminder()
		{
		}

		private void CheckForCloudSaveConflict()
		{
		}

		public void HandleConflictsAfterAppResume()
		{
		}

		private void CheckForCloudSaveIntroduction()
		{
		}

		private void CheckForCloudSaveWelcomeSlideIn()
		{
		}

		public IEnumerator WelcomeSlideInCoroutine()
		{
			return null;
		}

		private void AnimateButtons()
		{
		}

		private void AnimateEventButton()
		{
		}

		public void AnimateQuickVideoButton()
		{
		}

		private void FlashVideoButtonIfNecessary()
		{
		}

		private void ResetVideoButtonFlashScale()
		{
		}

		private IEnumerator FlashVideoButtonScale()
		{
			return null;
		}

		private void AnimatePromotionButton()
		{
		}

		private void AnimateFirstPurchaseBonusButton()
		{
		}

		private void AnimateWelcomePackButton()
		{
		}

		private void OnItemRestored(string result)
		{
		}

		private void AnimateOfferwallButton()
		{
		}

		private void AnimateMyTourButton()
		{
		}

		private void AnimateTokenMysteryBoxButton()
		{
		}

		private void AnimateBottomButtons()
		{
		}

		private void StartAnimation(AnimatingButton b)
		{
		}

		private void SkipAnimationTween(AnimatingButton b)
		{
		}

		private void InterruptCurrentButtonAnimations()
		{
		}

		private void OnAnimationsComplete()
		{
		}

		private bool IsAnimating(AnimatingButton b)
		{
			return false;
		}

		private bool HasCompletedAnimation(AnimatingButton b)
		{
			return false;
		}

		private void CompleteAnimation(AnimatingButton b)
		{
		}

		private void ResetAnimation(AnimatingButton b)
		{
		}

		private void RetriggerSlideinAnimations()
		{
		}

		private IEnumerator AnimateButtonVertical(GameObject button, float delay, float offset, Action onComplete)
		{
			return null;
		}

		private IEnumerator AnimateButtonHorizontal(GameObject button, float delay, float offset, Action onComplete)
		{
			return null;
		}

		private static IEnumerator AnimateSlideInButton(Transform t, float start, float end, bool horizontal)
		{
			return null;
		}

		public override bool ShouldShowTopBar()
		{
			return false;
		}

		private void HandleSafeArea()
		{
		}

		private void TournamentChanged(object sender, TournamentChangedEventArgs eventArg)
		{
		}

		private static bool ShouldDisplayChangeLog()
		{
			return false;
		}

		private static string FormatVersionNumber(string oldVersionNumber)
		{
			return null;
		}

		private void OnPopupClosed(string popupName)
		{
		}

		private void HandleOnVideoStateChanged(AdCacheSlotInfo adCacheSlotInfo, AdLocationInfo adLocationInfo)
		{
		}

		private void HandleOnVideoStateChanged(AdCacheSlotInfo adCacheSlotInfo, bool wasAlreadyCached)
		{
		}

		private void HandleOnVideoStateChanged(AdCacheSlotInfo adCacheSlotInfo)
		{
		}

		private void HandleOnVideoStateChanged(AdCacheSlotInfo adCacheSlotInfo, AdLocationInfo adLocationInfo, bool wasAlreadyCached)
		{
		}

		private void HandleOnLastPopupClosed()
		{
		}

		private bool CanShowInterstitial()
		{
			return false;
		}

		private void HandleOnCachedInterstitial(AdCacheSlotInfo adCacheSlotInfo)
		{
		}

		private void HandleOnQuickVideoStarted()
		{
		}

		private void HandleOnMenuScreenShown()
		{
		}

		private void OnOnlineSettingsFinishedDownloading()
		{
		}

		private void OnOfferWallOffersRecieved()
		{
		}

		private void CheckForDiscountButton()
		{
		}

		private void SetDefaultSaleStickerColors()
		{
		}

		private void InitializeAdSystemForEditor()
		{
		}

		private void _PauseApplication(bool paused)
		{
		}

		private void OnApplicationPause(bool paused)
		{
		}

		private void OnApplicationFocus(bool focus)
		{
		}

		private void LateUpdate()
		{
		}

		private void HandlePopups()
		{
		}

		[UsedImplicitly]
		public void EventsButtonClicked()
		{
		}

		[UsedImplicitly]
		public void OfferWallButtonClicked()
		{
		}

		[UsedImplicitly]
		public void FirstPurchaseButtonClicked()
		{
		}

		private static void LogError(string msg, UnityEngine.Object context = null)
		{
		}

		private static void LogWarning(string msg, UnityEngine.Object context = null)
		{
		}

		private static void Log(string msg, UnityEngine.Object context = null)
		{
		}
	}
}
