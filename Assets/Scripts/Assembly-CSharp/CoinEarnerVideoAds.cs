using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using Kiloo.Common.Ads;
using UI.Generic.Layout;
using UI.VideoAdPrizes;
using UnityEngine;

public class CoinEarnerVideoAds : MonoBehaviour
{
	private enum ButtonState
	{
		Loading = 0,
		NoVideo = 1,
		VideoReady = 2
	}

	[SerializeField]
	private UISprite _backgroundSprite;

	[SerializeField]
	private UISprite _outlineSprite;

	[SerializeField]
	private UISprite _glowSprite;

	[SerializeField]
	private GameObject _loadingSprite;

	[SerializeField]
	private GameObject _noConnectionSprite;

	[SerializeField]
	private GameObject _tvObject;

	[SerializeField]
	private GameObject _starPrefab;

	[SerializeField]
	private UIButtonOverlayOff _buttonOverlayController;

	[SerializeField]
	private GameObject _prizeContent;

	[SerializeField]
	private UILabel _title;

	[SerializeField]
	private UILabel _description;

	[SerializeField]
	private UILabel _buttonText;

	[SerializeField]
	private HorizontalLayout _buttonLayout;

	[SerializeField]
	private int _prizeIconDepth;

	[SerializeField]
	private UISprite _spritePrefab;

	[SerializeField]
	private float _starAnimationPause;

	[SerializeField]
	private List<EarnCoinButtonPrizeIconSetup> _prizeIconSetups;

	private const int EARN_CURRENCY_PROFILE_INDEX = 0;

	private ButtonState _currentButtonState;

	private List<UISprite> _prizeIcons;

	private bool _hasSubscribedToEvents;

	private VideoAdPrize _currentVideoAdPrize;

	private const float CHECK_CACHE_STATE_TIMEOUT = 10f;

	private const int CHECK_CACHE_STATE_COUNT = 3;

	private IEnumerator _checkCacheState;

	private bool _runAnimations;

	private GameObject _star;

	public void Init()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void OnDestroy()
	{
	}

	private void SubscribeToEvents()
	{
	}

	private void UnsubscribeToEvents()
	{
	}

	private void OnFinishedWatchingVideo(AdCacheSlotInfo adCacheSlotInfo, AdLocationInfo adLocationInfo)
	{
	}

	private void OnVideoCached(AdCacheSlotInfo adCacheSlotInfo, bool wasAlreadyCached)
	{
	}

	private ButtonState RefreshButton()
	{
		return ButtonState.Loading;
	}

	private void UIScreenController_OnApplicationResumed()
	{
	}

	[UsedImplicitly]
	public void OnClick()
	{
	}

	private void BaseSetup()
	{
	}

	private void SetButtonState(ButtonState state)
	{
	}

	private IEnumerator CheckCacheState()
	{
		return null;
	}

	private void SetPrizeIconState()
	{
	}

	private UISprite GetPrizeIcon(int index)
	{
		return null;
	}

	private IEnumerator ActivateStars()
	{
		return null;
	}

	private void LogButtonShownToFlurry(VideoAdPrize videoAdPrize)
	{
	}
}
