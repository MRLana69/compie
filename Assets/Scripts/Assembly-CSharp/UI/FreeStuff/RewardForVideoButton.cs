using System.Collections;
using JetBrains.Annotations;
using Kiloo.Common.Ads;
using UI.Generic;
using UI.Generic.Layout;
using UI.Screens.RewardManagement;
using UnityEngine;

namespace UI.FreeStuff
{
	public class RewardForVideoButton : MonoBehaviour
	{
		private enum VideoState
		{
			Ready = 0,
			Loading = 1,
			NoFill = 2
		}

		[SerializeField]
		private UISprite _firstFill;

		[SerializeField]
		private UISprite _firstFillHighlight;

		[SerializeField]
		private UISprite _secondFill;

		[SerializeField]
		private UISprite _secondFillHighlight;

		[SerializeField]
		private UISprite _rewardIcon;

		[SerializeField]
		private UISprite _rewardIconBackground;

		[SerializeField]
		private UILabel _title;

		[SerializeField]
		private UILabel _description;

		[SerializeField]
		private UILabel _loadingLabel;

		[SerializeField]
		private UILabel _noVideosLabel;

		[SerializeField]
		private UILabel _noVideosTryAgainLabel;

		[SerializeField]
		private GameObject _activeState;

		[SerializeField]
		private GameObject _loadingState;

		[SerializeField]
		private GameObject _noFillState;

		[SerializeField]
		[Space]
		private UILabel _bonusSticker;

		[SerializeField]
		private HorizontalLayout _multiplierLayout;

		[SerializeField]
		private UILabel _multiplierRewardLabel;

		[SerializeField]
		private UISprite _rewardSprite;

		[SerializeField]
		private int _rewardSpriteWidth;

		[SerializeField]
		private UILabel _btnGetLabel;

		private VideoButtonPayload _payload;

		private VideoState _state;

		private bool _subscribed;

		private int _cachedRewardAmount;

		private ButtonPressedColorChange[] _colorPressedManager;

		private IEnumerator _cacheCoroutine;

		private bool _buttonClicked;

		private bool _canAutoplay;

		private const float CHECK_CACHE_STATE_TIMEOUT = 10f;

		private const int CHECK_CACHE_STATE_COUNT = 3;

		private const string FLURRY_PARAMETER_VALUE_FORMAT = "{0};{1}";

		public int cachedRewardAmount => 0;

		public void Init(VideoButtonPayload payload)
		{
		}

		private void SetupBasic()
		{
		}

		public void RefreshState()
		{
		}

		private void SetState(VideoState state)
		{
		}

		private void UpdateNoFillState()
		{
		}

		[UsedImplicitly]
		private void OnClick()
		{
		}

		private void PlayVideo()
		{
		}

		private void ResetButtonState()
		{
		}

		private void OnVideoWatched()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void Subscribe()
		{
		}

		private void OnCachedVideo(AdCacheSlotInfo adCacheSlotInfo, bool wasAlreadyCached)
		{
		}

		private void OnApplicationResumed()
		{
		}

		private void OnDismissedVideo(AdCacheSlotInfo adCacheSlotInfo, AdLocationInfo adLocationInfo)
		{
		}

		private void Unsubscribe()
		{
		}

		private IEnumerator CheckCacheState()
		{
			return null;
		}

		private void LogButtonShownToFlurry()
		{
		}

		private void LogButtonClickedToFlurry()
		{
		}

		private void LogButtonHasNoFill()
		{
		}

		private void LogToFlurryWithParameter(string parameter)
		{
		}

		private static void Log(string msg, Object obj = null)
		{
		}

		public void UpdateText(MysteryBox.Multipliers multiplier, CelebrationReward reward)
		{
		}

		private string GetIconName(CelebrationReward reward)
		{
			return null;
		}
	}
}
