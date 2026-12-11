using Kiloo.Common.Ads;
using UI.Screens;
using UnityEngine;

public class BreadCrumbHelper : MonoBehaviour
{
	private enum BreadCrumbStates
	{
		inactive = 0,
		giftCharacter = 1,
		giftBoard = 2,
		boardEventActive = 3,
		expiredLimitedCharacter = 4,
		biggerJackpot = 5,
		earnKeys = 6,
		collectAward = 7,
		expiredLimitedBoard = 8,
		topRun = 9,
		characterDay = 10,
		facebookGift = 11,
		sale = 12,
		specialSale = 13,
		collectableCharacter = 14,
		dailyGift = 15
	}

	private enum BreadCrumbLocations
	{
		meButton = 0,
		shopButton = 1,
		hoverboardsButton = 2,
		charactersButton = 3,
		upgradesFooter = 4,
		upgradesScroll = 5,
		earnCoinsFooterButton = 6,
		earnCoinsVideoButton = 7,
		mysteryBoxPrizeList = 8,
		awardsButton = 9,
		friendsButton = 10,
		topRunButton = 11,
		topRunTab = 12,
		facebookGiftButton = 13,
		characterCollectButton = 14
	}

	[SerializeField]
	private UISprite _sticker;

	[SerializeField]
	private UISprite _stickerShadow;

	[SerializeField]
	private UISprite _giftIcon;

	[SerializeField]
	private UISprite _earnKeysIcon;

	[SerializeField]
	private UISprite _eventIcon;

	[SerializeField]
	private UISprite _awardIcon;

	[SerializeField]
	private UISprite _topRunIcon;

	[SerializeField]
	private UISprite _collectableCharacterIcon;

	[SerializeField]
	private GameObject _notification;

	[SerializeField]
	private GameObject _discount;

	private BreadCrumbStates _currentState;

	[SerializeField]
	private BreadCrumbLocations _currentLocation;

	private bool _isApplicationResuming;

	private bool _dailyGiftScrolled;

	private bool _biggerJackpotScrolled;

	private bool _saleScrolled;

	public bool IsAnyBreadCrumbActive => false;

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void OnApplicationPause(bool paused)
	{
	}

	private void OnApplicationFocus(bool focus)
	{
	}

	private void _PauseApplication(bool paused)
	{
	}

	private void LateUpdate()
	{
	}

	private void OnVideoStateChanged(AdCacheSlotInfo adCacheSlotInfo)
	{
	}

	private void OnVideoStateChanged(AdCacheSlotInfo adCacheSlotInfo, bool wasAlreadyCached)
	{
	}

	private void SetupBreadCrumbStateGameOverTab(GameOverScreen.ActiveTabState tabState)
	{
	}

	public void SetupBreadCrumbState()
	{
	}

	private void SetMeBreadcrumbState()
	{
	}

	private void SetHoverboardBreadcrumbState()
	{
	}

	private void SetCharacterBreadcrumbState()
	{
	}

	private void SetAwardsBreadcrumbState()
	{
	}

	private void SetUpgradesBreadcrumbState(bool isPopup)
	{
	}

	private void SetShopBreadcrumbState()
	{
	}

	private void SetEarnCoinsBreadcrumbState()
	{
	}

	private void SetEarnCoinsVideoBreadcrumbState()
	{
	}

	private void SetFacebookGiftBreadcrumbState()
	{
	}

	private void SetTopRunBreadcrumbState()
	{
	}

	private void SetCharacterCollectButtonState()
	{
	}

	private bool ShouldShowBoardsGiftSticker()
	{
		return false;
	}

	private bool ShouldShowCharactersGiftSticker()
	{
		return false;
	}

	private bool ShouldShowCollectableCharacterSticker()
	{
		return false;
	}

	private void SetupBreadCrumb()
	{
	}

	private void TrySetColor(UIWidget widget, Color color)
	{
	}

	private bool TrySetActive(GameObject go, bool state)
	{
		return false;
	}

	private bool TrySetActive(UIWidget widget, bool state)
	{
		return false;
	}

	private void EnableBreadCrumbElements()
	{
	}

	private void DisableBreadCrumbElements()
	{
	}

	private void DisableEventBreadcrumb()
	{
	}

	private void Update()
	{
	}
}
