using System.Collections;
using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace SYBO.Subway
{
	public class AchievementRewardSlice : BaseRewardSlice
	{
		private enum ScreenState
		{
			None = 0,
			ClosedBag = 1,
			SqueezingBag = 2,
			OpeningBag = 3,
			OpenBag = 4,
			Done = 5,
			Exiting = 6
		}

		private const string TapToContinueKey = "ui.openLootbox.tapToContinue";

		private const string TapToOpenKey = "ui.openLootbox.tapToOpen";

		private const string SqueezeTrigger = "Squeeze";

		private const string OpenTrigger = "Open";

		private const string ShineFxShowTrigger = "Show";

		[SerializeField]
		private Animator _rootAnimator;

		[SerializeField]
		private Animator _bagAnimator;

		[SerializeField]
		private GameObject _rewardTextGrouping;

		[SerializeField]
		private TextMeshProUGUI _tapToContinueText;

		[SerializeField]
		private TextMeshProUGUI _achievementNameText;

		[SerializeField]
		private TextMeshProUGUI _rewardTierText;

		[SerializeField]
		private TextMeshProUGUI _rewardAmountText;

		[SerializeField]
		private float _rewardDetailsDisplayTime;

		[SerializeField]
		private float _speedUpDelay;

		[SerializeField]
		private float _animatorBoostSpeed;

		[SerializeField]
		private float _tapToContinueTextDelay;

		[SerializeField]
		private float _tapToContinueDelay;

		[SerializeField]
		private UnityEvent _onLootboxSqueeze;

		[SerializeField]
		private UnityEvent _onLootboxOpen;

		[SerializeField]
		private UnityEvent _onAllowTapToContinue;

		[SerializeField]
		private GameObject[] _canObjects;

		private ScreenState _currentState;

		private float _stateTime;

		private float _speed;

		private bool _hasTouch;

		private bool _speedUp;

		private RewardItemData _receivedReward;

		private Achievement _achievement;

		public override void PrepareShow()
		{
		}

		public override void PrepareHide()
		{
		}

		protected override void SetData(RewardSliceStateInfo stateInfo)
		{
		}

		public void OnTapPointerDown()
		{
		}

		public void OnTapPointerUp()
		{
		}

		private void HandleBoxOpened()
		{
		}

		public override void UpdateSlice()
		{
		}

		private void SpeedUp()
		{
		}

		private IEnumerator TriggerNextState()
		{
			return null;
		}

		public void OpenAnimationEnded()
		{
		}

		private void ExitView()
		{
		}

		private string GetStringNameFromTier(int tier)
		{
			return null;
		}
	}
}
