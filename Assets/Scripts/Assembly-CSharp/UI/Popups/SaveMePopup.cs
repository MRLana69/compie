using System.Collections;
using JetBrains.Annotations;
using Kiloo.Common.Ads;
using UI.Generic.Layout;
using UI.Popups.SaveMePopupInternal;
using UnityEngine;

namespace UI.Popups
{
	public class SaveMePopup : UIPopup
	{
		public const float TIMEOUT_ANIMATION_DURATION = 4f;

		[SerializeField]
		private SaveMeAnimateClock _saveMeAnimateClock;

		[SerializeField]
		private UILabel _saveMeButtonLabel;

		[SerializeField]
		private UILabel _keyCostLabel;

		[SerializeField]
		private HorizontalLayout _keyHorizontalLayout;

		[SerializeField]
		private UILabel _freeLabel;

		[SerializeField]
		private UIWidget _bgFill;

		[SerializeField]
		private VerticalLayout _buttonLayout;

		[SerializeField]
		private GameObject _watchAdButton;

		[SerializeField]
		private GameObject _keyButton;

		[SerializeField]
		private UIWidget _animatedTVIconContainer;

		[SerializeField]
		private GameObject _animatedTVIconPrefab;

		private Coroutine _countdownCoroutine;

		private float _timeOutAnimationDuration;

		private readonly Vector3 _coinboxOffset;

		private GameObject _coinboxInstance;

		private const int BACKGROUND_DEFAULT_HEIGHT = 233;

		private const int VIDEO_BUTTON_HEIGHT = 76;

		private const int KEY_BUTTON_HEIGHT = 62;

		public float animTimeLeft { get; private set; }

		protected override void Init()
		{
		}

		protected override void Show()
		{
		}

		private string GetVideoStatus()
		{
			return null;
		}

		protected override void Hide()
		{
		}

		public override void BackButtonPressed()
		{
		}

		public override bool ShouldShowTopBar()
		{
			return false;
		}

		private void CreateTVIcon()
		{
		}

		private void CreateCoinbox()
		{
		}

		private void OnApplicationResumed()
		{
		}

		private void UpdateButtonStates()
		{
		}

		private void LogAttemptToShowButton()
		{
		}

		public void StartCountdown()
		{
		}

		private IEnumerator StartClockAnimation()
		{
			return null;
		}

		private void OnVideoOverlayClosed()
		{
		}

		private void OnShowVideoFailure(AdCacheSlotInfo adCacheSlotInfo, AdLocationInfo adLocationInfo)
		{
		}

		[UsedImplicitly]
		public void OnWatchAdClicked()
		{
		}

		[UsedImplicitly]
		public void OnSpendKeysClicked()
		{
		}

		private void ReviveWithKeys()
		{
		}
	}
}
