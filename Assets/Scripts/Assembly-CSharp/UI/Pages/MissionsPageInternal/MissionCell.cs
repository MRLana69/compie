using System;
using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using Kiloo.Common.Ads;
using UnityEngine;

namespace UI.Pages.MissionsPageInternal
{
	public class MissionCell : MonoBehaviour, IBuyButton
	{
		public enum PayloadSource
		{
			PauseMenu = 0,
			ChallengesScreen = 1
		}

		public class MissionCellPayload
		{
			public int cellHeight;

			public int missionIndex;

			public int headerHeight;

			public MissionInfo missionInfo;

			public Action<int> onMissionCellAnimationComplete;

			public PayloadSource source;
		}

		[SerializeField]
		private GameObject[] _hideWhenPopupsActive;

		[SerializeField]
		private UISprite _headerSprite;

		[SerializeField]
		private UILabel _missionText;

		[SerializeField]
		private UILabel _missionSkipText;

		[SerializeField]
		private UILabel _skipCost;

		[SerializeField]
		private UILabel _videoLabel;

		[SerializeField]
		private UILabel _missionProgress;

		[SerializeField]
		private UISlider _progressSlider;

		[SerializeField]
		private GameObject _progressComplete;

		[SerializeField]
		private UISprite _progressFlashSprite;

		[SerializeField]
		private UILabel _completedLabel;

		[SerializeField]
		private UISprite _checkmarkSprite;

		[SerializeField]
		private List<UISprite> _completedGlows;

		[SerializeField]
		private UIButton _skipWithKeysButton;

		[SerializeField]
		private UIButton _skipWithVideoButton;

		[SerializeField]
		private UISprite _backgroundSprite;

		[SerializeField]
		private UIWidget _inProgressDisplay;

		[SerializeField]
		private UIWidget _completedDisplay;

		[SerializeField]
		[Space]
		private GameObject _animatedTVIconPrefab;

		[SerializeField]
		private UIWidget _animatedTVIconContainer;

		private MissionCellPayload _payload;

		private int _currentProgress;

		private bool _hasHookedUpEvents;

		private bool _isNewlyCreated;

		private const int MIN_BG_HEIGHT = 80;

		private const int MIN_BG_HEIGHT_FOR_CHALLENGES_SCREEN = 109;

		private const int BG_TRIGGER_HEIGHT = 88;

		private const int MIN_HEADER_HEIGHT = 45;

		public const int MAX_HEADER_HEIGHT = 50;

		public bool hasSkippedMission { get; private set; }

		public bool isVideoPlaying { get; private set; }

		public void Init(MissionCellPayload payload)
		{
		}

		private void HookEvents()
		{
		}

		private void UnhookEvents()
		{
		}

		private void OnDisable()
		{
		}

		private void OnLastPopupClosed()
		{
		}

		private void OnPopupShown(string popupName)
		{
		}

		private void AlignCompletedText()
		{
		}

		private void CreateTVIcon()
		{
		}

		private void OnDestroy()
		{
		}

		private bool IsBottomBoxActive()
		{
			return false;
		}

		private bool CanShowBottomPanel()
		{
			return false;
		}

		private void UpdateText()
		{
		}

		private static string AddNumberColor(int number)
		{
			return null;
		}

		private int CalculateHeaderHeight()
		{
			return 0;
		}

		private void UpdateProgress()
		{
		}

		private int GetSkipCost()
		{
			return 0;
		}

		[UsedImplicitly]
		public void OnBuyClicked()
		{
		}

		[UsedImplicitly]
		public void OnSkipWithVideoClicked()
		{
		}

		private void OnShowVideoFailure(AdCacheSlotInfo adCacheSlotInfo, AdLocationInfo adLocationInfo)
		{
		}

		private void OnVideoOverlayClosed()
		{
		}

		private void OnFinishedWatchingVideo()
		{
		}

		private void OnMissionProgress(int missionIndex, float completionFactor)
		{
		}

		public void OnPurchaseSuccessful()
		{
		}

		[UsedImplicitly]
		public void AnimateSkip()
		{
		}

		private void TrackSuccessfulSkipFlurry(bool skippedWithVideo = false)
		{
		}

		public void OnPurchaseFailure()
		{
		}

		public void RefreshIfNotNewlyCreated(MissionInfo info)
		{
		}

		public void Refresh()
		{
		}

		public void Refresh(MissionInfo info)
		{
		}

		private void RefreshState()
		{
		}

		private void ShowSkipButton()
		{
		}

		private void LogAttemptToShowButtonFlow()
		{
		}

		[UsedImplicitly]
		private void ResetAnimations()
		{
		}

		private IEnumerator AnimateBackgroundProgress(int finalProgress)
		{
			return null;
		}

		private IEnumerator CompleteAnimationInternal(int completedMissionsCount)
		{
			return null;
		}

		private IEnumerator AnimateProgressBarCoroutine(int finalProgress)
		{
			return null;
		}

		private IEnumerator AnimateBottomPanelCoroutine()
		{
			return null;
		}
	}
}
