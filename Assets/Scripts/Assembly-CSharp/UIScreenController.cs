using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AppRefresh;
using InApp;
using Info;
using JetBrains.Annotations;
using Kiloo.Common.Ads;
using Kiloo.Common.Backend.PurchaseValidation;
using SYBO.Subway.Info;
using UI;
using UI.Screens;
using UI.Screens.RewardManagement;
using UI.SlideIns;
using UnityEngine;

public class UIScreenController : MonoBehaviour
{
	private const string SCREEN_RESOURCE_PATH = "Prefabs/Screens/";

	private const string POPUP_RESOURCE_PATH = "Prefabs/Popups/";

	private const float CLOUD_OVERLAY_TIMEOUT_SECONDS = 20f;

	private static UIScreenController _instance;

	[SerializeField]
	private GameObject _backgroundLayer;

	[SerializeField]
	private GameObject _screenLayer;

	[SerializeField]
	private GameObject _popupLayer;

	[SerializeField]
	private GameObject _topLayer;

	[SerializeField]
	private GameObject _overlayLayer;

	[SerializeField]
	private GameObject _adsSystemDisableIndicator;

	[SerializeField]
	private Transform _topBarContainer;

	[SerializeField]
	private TopBar _topBarPrefab;

	private TopBar _topBar;

	private bool _hasSetTopBarContainer;

	public Camera Camera3D;

	public Camera CameraOverlay2dClipping;

	public Camera CameraOverlay2d;

	public Camera CameraCelebration;

	public Camera Camera2DNormal;

	public Camera Camera3DOverlay;

	public Camera Camera3DClip;

	public UIRoot root;

	public GameObject MenuElements3D;

	public bool LoadMenuOnStart;

	public Font FloatingTextFont;

	private Camera mainCamera;

	[SerializeField]
	private Font lilitaRegularFont;

	[SerializeField]
	private Font titanRegularFont;

	private bool _isApplicationFocused;

	private static readonly List<string> PAYOUT_DISALLOWED_SCREENS;

	private static bool _facebookPayoutPopupQueued;

	private Dictionary<string, UIScreen> _cachedScreens;

	private List<string> _screenStack;

	private List<string> _popupQueue;

	private List<string> _delayedPopups;

	private bool _popupActive;

	private List<UISlideIn> _allSlideIns;

	private List<string> _screenNamesWithoutBackground;

	public const string DEFAULT_CHARACTER_SET = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

	public const int DEFAULT_SIZE = 16;

	public const FontStyle DEFAULT_STYLE = FontStyle.Normal;

	public const string DOUBLE_UP_2X_TEXT = "2x";

	private bool _isApplicationResuming;

	private bool _isApplicationPaused;

	public bool justPaidOutTopRun;

	private bool _hasShownFrontScreenBefore;

	public List<InAppItemModel> coinAndKeyOffers;

	private bool _enabledMainCameraInThisFrame;

	private List<string> _excludedScreensFromClear;

	private List<string> _excludedScreensFromMemoryCleanup;

	public bool doSaveAndDelayRemainingPopups;

	public bool ignoreLastPopupClosed;

	private UISlideInMissionHelper _missionSlideIn;

	private UISlideInMissionSetHelper _missionSetSlideIn;

	private UISlideInLettersHelper _lettersSlideIn;

	private UISlideInUnlock _unlockSlideIn;

	private UISlideInErrorMessage _errorSlideIn;

	private UISlideInOfferPayoutHelper _offerWallSlideIn;

	private UISlideInItemHunt _weeklyHuntSlideIn;

	private UISlideInBrag _bragSlideIn;

	private UISlideInText _slideInText;

	private UISlideInVideoPayoutHelper _videoPayoutSlideIn;

	private UISlideInAwards _awardsSlideIn;

	private UISlideInFacebook _facebookSlideIn;

	private UISlideInTopRunTimer _topRunTimerSlideIn;

	private UISlideInCharacterEventHelper _characterEventSlideIn;

	private UISlideInCharacterEventRewardHelper _characterEventRewardSlideIn;

	private UISlideInAdsRemoved _adsRemovedSlideIn;

	private UISlideInGift _giftSlideIn;

	private UiSlideInFirstPurchaseBonus _firstPurchaseBonusSlideIn;

	private UISlideInCloudSave _cloudSaveSlideIn;

	private UISlideInCloudSaveMessage _cloudSaveMessageSlideIn;

	private List<SlideIn> _slideInQueue;

	private bool _slideInActive;

	private bool _slideHasPreloaded;

	private bool _allowShowingSlideIns;

	private List<SlideInData.SlideInType> _uniqueSlideInTypes;

	public UIMessageHelper messageHelper;

	private Queue<string> _messageQueue;

	private bool _messageShowing;

	public GameObject inAppPurchaseOverlay;

	public GameObject cloudSaveOverlay;

	public GameObject adsOverlay;

	[SerializeField]
	private GameObject transitionAdsOverlay;

	private IEnumerator _transitionAdsOverlayCoroutine;

	public GameObject videoAdsOverlay;

	public GameObject videoAdsOverlayCloseButton;

	public UILabel videoAdsOverlayLabel;

	private bool _allowInputOnVideoAdsOverlay;

	private string _provider;

	private AdCacheSlotInfo _adCacheSlotInfo;

	private AdLocationInfo _adLocationInfo;

	private IEnumerator _videoAdsOverlayInputCoroutine;

	[SerializeField]
	private GameObject generalDebugLabel;

	public static Vector3 popupDefaultPosition;

	[CompilerGenerated]
	private static Action<string> m_OnChangedScreen;

	[CompilerGenerated]
	private static Action<string> m_OnNavigatedToScreen;

	[CompilerGenerated]
	private static Action<string> m_OnWillShowScreen;

	[CompilerGenerated]
	private static Action<string> m_OnWillNavigateToScreen;

	[CompilerGenerated]
	private static Action m_OnAwake;

	[CompilerGenerated]
	private static Action m_OnApplicationPaused;

	[CompilerGenerated]
	private static Action m_OnApplicationResumed;

	[CompilerGenerated]
	private static Action<string> m_OnPopupShown;

	[CompilerGenerated]
	private static Action m_OnLastPopupClosed;

	[CompilerGenerated]
	private static Action<string> m_OnPopupClosed;

	[CompilerGenerated]
	private Action m_OnOverlayManuallyClosed;

	public static bool IsInstanced => false;

	public static UIScreenController Instance => null;

	public GameObject popupLayer => null;

	public TopBar topBar => null;

	public bool IsApplicationFocused => false;

	public bool IsApplicationPaused => false;

	public bool isShowingPopup => false;

	public static Vector3 screenDefaultPosition => default;

	public static event Action<string> OnChangedScreen
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public static event Action<string> OnNavigatedToScreen
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public static event Action<string> OnWillShowScreen
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public static event Action<string> OnWillNavigateToScreen
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public static event Action OnAwake
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public static event Action OnApplicationPaused
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public static event Action OnApplicationResumed
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public static event Action<string> OnPopupShown
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public static event Action OnLastPopupClosed
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public static event Action<string> OnPopupClosed
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public event Action OnOverlayManuallyClosed
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	[UsedImplicitly]
	private void Awake()
	{
	}

	public void RequestCharactersForDoubleUpButton()
	{
	}

	private void OnWillRefresh(RefreshType refreshType)
	{
	}

	private void OnHasRefreshed(RefreshType refreshType)
	{
	}

	private void PrepareSlideIns()
	{
	}

	private void OnDestroy()
	{
	}

	private void Start()
	{
	}

	private void LoadTopBar()
	{
	}

	private void _SetApplicationPause(bool isApplicationPaused)
	{
	}

	private void _SetApplicationFocus(bool _isApplicationFocus)
	{
	}

	public void DebugSetApplicationPause(bool isApplicationPaused)
	{
	}

	public void DebugSetApplicationFocus(bool isApplicationFocused)
	{
	}

	private void LateUpdate()
	{
	}

	private void Update()
	{
	}

	private void OnApplicationPause(bool isApplicationPaused)
	{
	}

	private void OnApplicationFocus(bool isFocused)
	{
	}

	private void UpdateNguiTouchThresholds()
	{
	}

	private void LogFlurry()
	{
	}

	public void FacebookLogIn(bool loggedIn)
	{
	}

	public void ShowMainMenu()
	{
	}

	private IEnumerator ShowMainMenuCoroutine()
	{
		return null;
	}

	public void GameOverTriggered()
	{
	}

	public void QueueMessage(string message)
	{
	}

	public void GoToMainMenuFromGame(GameObject sender)
	{
	}

	private void PayWeeklyHuntIfNeeded()
	{
	}

	public void PayoutCelebrationReward(CelebrationReward reward)
	{
	}

	public bool IsCelebrationPopupBlocked()
	{
		return false;
	}

	public string GetTopScreenName()
	{
		return null;
	}

	public string GetTopScreenFlurryName()
	{
		return null;
	}

	public UIScreen GetScreenFromCache(string screenName)
	{
		return null;
	}

	public void PushScreen(string screenName)
	{
	}

	public void PushScreen(GameObject sender, string screenOverride)
	{
	}

	public void BackToPrevious()
	{
	}

	private UIScreen _ActivateScreen(string screenName)
	{
		return null;
	}

	private void _ShowScreen(string screenName, UIScreen screen)
	{
	}

	public void SwitchScreen(string screenName)
	{
	}

	public void BackToPreviousScreen()
	{
	}

	private void ScreenDidChange(string newScreenName)
	{
	}

	private void _SetBackground(bool active)
	{
	}

	private IEnumerator DelayHideMainCamera()
	{
		return null;
	}

	private UIScreen _LoadScreenToCache(string screenName, GameObject destinationParent)
	{
		return null;
	}

	public static bool ShouldShowOnlineScreen()
	{
		return false;
	}

	private string Peek(List<string> list)
	{
		return null;
	}

	private string Pop(List<string> list)
	{
		return null;
	}

	private string QueuePeek(List<string> list)
	{
		return null;
	}

	private string Dequeue(List<string> list)
	{
		return null;
	}

	public void ShowUnlockAnimationForCharacter(Characters.CharacterId ctype, int themeIndex = 0)
	{
	}

	public void ShowUnlockAnimationForHoverboard(Boards.BoardId boardId, Hoverboard.BoardAbility boardPower = Hoverboard.BoardAbility.None)
	{
	}

	public void ShowRewardAnimationForBundlePurchase(List<InAppItemModel.BundleItem> bundleContent, string kilooAnalyticsSourceId)
	{
	}

	public void ShowUnlockAnimationForHoverboardBundle(Boards.BoardId boardId, List<HoverboardThemes.ThemeIdentifier> bundledThemes)
	{
	}

	private void ClearPopupsAndScreens()
	{
	}

	private void MemoryWarningClearUnusedPopupsAndScreens()
	{
	}

	private void ClearSlideIns()
	{
	}

	public string GetCurrentPopupName()
	{
		return null;
	}

	public bool IsPopupQueueEmpty()
	{
		return false;
	}

	public bool IsPopupInQueue(string popupName)
	{
		return false;
	}

	public bool IsPopupInQueue(params string[] popupNames)
	{
		return false;
	}

	public void PushPopup(GameObject sender)
	{
	}

	public void PushPopup(string popupName)
	{
	}

	public void QueuePopup(string popupName)
	{
	}

	private void _ActivateNextPopup(string oldPopupName = "")
	{
	}

	private void ActivateModelAnchors(bool active)
	{
	}

	public static void QueueFacebookPayoutPopup()
	{
	}

	private void TryQueuePayoutPopups()
	{
	}

	public void QueuePopupRightAfterCurrentActivePopup(string popupName)
	{
	}

	public void QueuePopup(GameObject sender)
	{
	}

	public void PushCelebrationPopup()
	{
	}

	public void CloseAllPopups()
	{
	}

	public void CloseActivePopups(string popupToStopAt)
	{
	}

	public void ClosePopup()
	{
	}

	[Obsolete]
	public void ClosePopup(GameObject go)
	{
	}

	public void ClosePopup(string screenName)
	{
	}

	public void DebugCloseAllPopups()
	{
	}

	private void _PauseAnimations(bool pause, Transform t)
	{
	}

	public void SaveAndDelayPopups()
	{
	}

	public void RequeueDelayedPopups()
	{
	}

	private void RemovePopup(string popupName = "")
	{
	}

	public int GetAmountOfCachedScreens()
	{
		return 0;
	}

	public void SpawnCollectText(Vector3 startPosition, string text)
	{
	}

	private IEnumerator AnimateCollectText(UILabel collectText)
	{
		return null;
	}

	private IEnumerator AnimateAlpha(UILabel label, float duration, float toAlpha)
	{
		return null;
	}

	private IEnumerator MoveTransform(Transform trans, float duration, Vector3 toPos)
	{
		return null;
	}

	public void SetCoinRewardAmount(int coins)
	{
	}

	private void PreloadAllSlideIn()
	{
	}

	private T InstantiateSlideIn<T>() where T : UISlideIn
	{
		return null;
	}

	private void OnPurchaseSuccess(string productId, bool wasRestored, IPurchaseValidationResult validationResult)
	{
	}

	private void OnMissionCompleted(string message, int missionIndex)
	{
	}

	private void OnMissionSetCompleted()
	{
	}

	private void OnLetterPickedUp()
	{
	}

	private void OnCharacterUnlocked(Characters.CharacterId id, bool unlockedByRestore)
	{
	}

	private void OnOutfitUnlocked(Characters.CharacterId id, int outfitIndex)
	{
	}

	private void OnWillNavigateToScreenHandler(string screen)
	{
	}

	private void SetMenuCamerasEnabled(bool state)
	{
	}

	public void QueueErrorMessageSlidein(string message)
	{
	}

	public void QueueSlideIn(SlideIn slideIn)
	{
	}

	private bool UniqueAlreadyInQueue(SlideInData.SlideInType type)
	{
		return false;
	}

	public void ReadyForNextSlide()
	{
	}

	private void ShowSlideIn()
	{
	}

	private UISlideIn GetCachedSlideIn(SlideInData.SlideInType slideType)
	{
		return null;
	}

	public void ReadyForNextMessage()
	{
	}

	private void _QueueMessage(string message)
	{
	}

	private void _ShowNextMessage()
	{
	}

	public void ShowInAppPurchaseOverlay(string overlayText)
	{
	}

	public void HideInAppPurchaseOverlay()
	{
	}

	public void DelayedHideInAppPurchaseOverlay()
	{
	}

	private IEnumerator HideInAppPurchaceOverlayDelayedCoroutine()
	{
		return null;
	}

	public bool IsInAppPurchaseOverlayVisible()
	{
		return false;
	}

	public void ShowCloudSaveOverlay(string overlayText)
	{
	}

	public void HideCloudSaveOverlay()
	{
	}

	public bool IsCloudSaveOverlayVisible()
	{
		return false;
	}

	public void ShowAdsOverlay()
	{
	}

	public void HideAdsOverlay()
	{
	}

	private IEnumerator HideAdsOverlayWithDelay(float delay)
	{
		return null;
	}

	public bool IsAdsOverlayVisible()
	{
		return false;
	}

	public void ShowTransitionAdsOverlay()
	{
	}

	private IEnumerator HideTransitionAdsOverlayWithDelay(float delay)
	{
		return null;
	}

	public void ShowDiskSpaceErrorOverlay()
	{
	}

	public void ShowVideoAdsOverlay(AdCacheSlotInfo adCacheSlotInfo)
	{
	}

	public void ShowVideoAdsTransitionOverlay(AdLocationInfo adLocationInfo)
	{
	}

	public void SetupVideoAdsOverlay()
	{
	}

	public void HideVideoAdsOverlay(bool forceHide = false)
	{
	}

	private IEnumerator DelayInputOnOverlay()
	{
		return null;
	}

	public bool IsVideoAdsOverlayVisible()
	{
		return false;
	}

	public bool IsAnyOverlayActive()
	{
		return false;
	}

	private void EnableGeneralDebugLabelIfNeeded()
	{
	}

	public void ToggleDebugLabelIfNeeded()
	{
	}

	public void EnableGeneralAdsSystemDisableIndicatorIfNeeded()
	{
	}

	public void SetViewportRectXForCamera(Camera camera, float x)
	{
	}

	public void SetViewportRectYForCamera(Camera camera, float y)
	{
	}

	public void SetViewportRectWidthForCamera(Camera camera, float width)
	{
	}

	public void SetViewportRectHeightForCamera(Camera camera, float height)
	{
	}

	public void RecalculateViewportRectForClipCamera(Camera camera, bool popupSizedClip)
	{
	}

	public void SetCameraToOrtographic(Camera camera, bool isOrtographic)
	{
	}

	public void CalculateCameraFieldOfView(Camera camera, float designedScreenWidth, float distanceToUI)
	{
	}

	public static void LogError(string msg, UnityEngine.Object context = null)
	{
	}

	public static void LogWarning(string msg, UnityEngine.Object context = null)
	{
	}

	public static void Log(string msg, UnityEngine.Object context = null)
	{
	}

	static UIScreenController()
	{
	}
}
