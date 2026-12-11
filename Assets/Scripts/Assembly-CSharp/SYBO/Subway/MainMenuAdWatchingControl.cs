using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class MainMenuAdWatchingControl : DailyVideoAdWatchingControl
	{
		private const string ReadyAnimation = "DailyVideoButton_Ready";

		private const string ShowUpAnimation = "DailyVideoButton_ShowUp";

		public const string BackFromAdWatchKey = "BackFromAdWatchKey";

		[SerializeField]
		private Animation _buttonAnimation;

		[SerializeField]
		private UITimeUpdater _timer;

		[SerializeField]
		private GameObject _timerPadding;

		[SerializeField]
		private GameObject _goldBackground;

		private bool _wasTriggeredFromAFixedPrice;

		private void Awake()
		{
		}

		protected override void WatchAdButton_OnWatchedAdSuccess()
		{
		}

		protected override void WatchAdButton_OnAdStarted()
		{
		}

		public override void Initialize(AdPlacementData data)
		{
		}

		protected override void UpdateVisuals()
		{
		}

		private void OnAnyAdClosed()
		{
		}

		private void RefreshVisualState()
		{
		}

		private void OnOpenPopup()
		{
		}

		public void RefreshDailyVideo()
		{
		}

		public void PrepareDailyVideo()
		{
		}

		public void DismissDailyVideo()
		{
		}

		private void HandleAdWatchCancelled()
		{
		}

		private void HandleBackFromAdWatch(RewardItemData reward = null)
		{
		}

		private void OnClaimedRewards()
		{
		}

		public void SetBackFromAdWatch(bool back)
		{
		}

		private void PlayReadyAnimation()
		{
		}

		public void PlayShowUpAnimation()
		{
		}

		private void PlayAnimation(string anim)
		{
		}

		private void OnDestroy()
		{
		}
	}
}
