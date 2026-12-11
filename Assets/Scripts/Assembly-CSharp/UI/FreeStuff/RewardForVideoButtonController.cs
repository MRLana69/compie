using System;
using System.Collections;
using Kiloo.Common.Ads;
using UI.Generic;

namespace UI.FreeStuff
{
	public class RewardForVideoButtonController
	{
		private enum VideoState
		{
			Ready = 0,
			Loading = 1,
			NoFill = 2
		}

		private VideoButtonPayload _payload;

		private VideoState _state;

		private bool _subscribed;

		private int _cachedRewardAmount;

		private ButtonPressedColorChange[] _colorPressedManager;

		private IEnumerator _cacheCoroutine;

		public Action setButtonToActiveState;

		public Action setButtonToLoadingState;

		public Action setButtonToInactiveState;

		private const float CHECK_CACHE_STATE_TIMEOUT = 10f;

		private const int CHECK_CACHE_STATE_COUNT = 3;

		private const string FLURRY_PARAMETER_VALUE_FORMAT = "{0};{1}";

		public int cachedRewardAmount => 0;

		public RewardForVideoButtonController(VideoButtonPayload payload)
		{
		}

		public void Init()
		{
		}

		private void RefreshState()
		{
		}

		private void SetState(VideoState state)
		{
		}

		public void OnClick()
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

		public void Subscribe()
		{
		}

		private void OnCachedVideo(AdCacheSlotInfo adCacheSlotInfo, bool wasAlreadyCached)
		{
		}

		private void OnFailedToCacheVideo(AdCacheSlotInfo adCacheSlotInfo)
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
	}
}
