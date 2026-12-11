using System.Collections;
using SYBO.Components.UI;
using SYBO.Subway.Analytics;
using SYBO.Subway.Meta;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public abstract class RunReviveScreen : Slice
	{
		[SerializeField]
		private GameObject[] _timerGameObjects;

		[SerializeField]
		private Image _timerImage;

		[SerializeField]
		private TextMeshProUGUI _useKeysButtonText;

		[SerializeField]
		private TextMeshProUGUI _keyCountText;

		[SerializeField]
		protected GameObject _keysButton;

		[SerializeField]
		private AdsButtonWidget _adStatusButton;

		[SerializeField]
		private TextMeshProUGUI _defaultHeadlineRoot;

		[SerializeField]
		private SYBOButton _outsideHitBox;

		[SerializeField]
		private BaseReviveHintDisplay _reviveHintDisplay;

		[SerializeField]
		private GameObject _hintRoot;

		[SerializeField]
		private ChallengeHeaderWidget _challengeHeader;

		[SerializeField]
		protected Animation[] _bonusAnimations;

		[SerializeField]
		protected float _bonusAnimationDelay;

		private NotEnoughCurrencySystem _notEnoughCurrencySystem;

		protected ReviveSystem _reviveSystem;

		protected RunReviveStateInfo _stateInfo;

		private ReviveChoiceInfo _choiceInfo;

		private Coroutine _waitToPlayBonusRoutine;

		private float _outsideClickTime;

		private float _autoDismissTime;

		private float _timeToAutoDismiss;

		private float _delayForUserDismiss;

		private bool _revived;

		private bool _countdownPaused;

		private bool _waitingForAdReward;

		private bool _dismissed;

		private BaseActiveReviveBonus _activeBonus;

		protected T GetBonusAs<T>() where T : BaseActiveReviveBonus
		{
			return null;
		}

		protected void DisableCountdown()
		{
		}

		protected void ForceHeadlineNoHint(string text)
		{
		}

		public override void PrepareShow()
		{
		}

		protected virtual void SetNoKeyRevive()
		{
		}

		protected virtual void SetNoActiveAds()
		{
		}

		protected virtual void SetNoActiveBonus()
		{
		}

		private IEnumerator PlayBonusAnimation()
		{
			return null;
		}

		protected virtual void OnBonusAnimationPlay()
		{
		}

		private float GetBonusAnimationDelay()
		{
			return 0f;
		}

		protected abstract void SetupBonusInformation();

		private void UpdateReviveHint()
		{
		}

		private void UpdateChallengeBanner()
		{
		}

		public override void PrepareHide()
		{
		}

		public override void UpdateSlice()
		{
		}

		protected void Dismiss()
		{
		}

		private void CancelAd()
		{
		}

		public void ReviveWithKeys()
		{
		}

		protected void NotifyOfReviveChoice(ReviveChoiceInfo reviveChoiceInfo, bool actualRevive)
		{
		}

		public void StartWatchAd()
		{
		}

		private void OnAdClicked()
		{
		}

		private void HandlePurchaseFlowComplete(bool success)
		{
		}

		private void OnAdStarted()
		{
		}

		protected abstract bool ShouldRaiseAdEvents();

		private void OnAdWatchedFailure()
		{
		}

		protected abstract void OnAdWatchedSuccess();

		protected void BeginRevive()
		{
		}

		protected abstract ReviveChoiceType GetBonusAdType();

		private void OnKeyCountChanged(Currency currency, int i, RewardOrigin arg3)
		{
		}

		private void HandleReviveChoice(ReviveChoiceType choice, bool revived)
		{
		}

		protected abstract void NotifyAnalytics(ReviveChoiceInfo info);

		private void UserClickOutside()
		{
		}

		protected abstract void OnUserClickOutside();
	}
}
