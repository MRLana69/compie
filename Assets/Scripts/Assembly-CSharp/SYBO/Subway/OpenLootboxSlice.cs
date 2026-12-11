using System.Collections;
using System.Collections.Generic;
using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace SYBO.Subway
{
	public class OpenLootboxSlice : RewardSlice
	{
		private enum ScreenState
		{
			ClosedBox = 0,
			SqueezingBox = 1,
			OpeningBox = 2,
			OpenBox = 3,
			Done = 4,
			Exiting = 5,
			ShowingAdditionalReward = 6
		}

		private const string TapToContinueKey = "ui.openLootbox.tapToContinue";

		private const string TapToOpenKey = "ui.openLootbox.tapToOpen";

		[SerializeField]
		[Space]
		private Transform _lootboxRoot;

		[SerializeField]
		private TextMeshProUGUI _tapToContinueText;

		[SerializeField]
		private CharacterEventRewardInfoWidget _characterEventWidget;

		[SerializeField]
		private GameObject _lootBoxStars;

		[SerializeField]
		private GameObject _multipliedRewardStars;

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
		private UnityEvent _onShowNextLootbox;

		private MenuLootboxController _lootboxInstance;

		private ScreenState _currentState;

		private LootBoxData _lootBoxData;

		private RewardOrigin _lootBoxDataOrigin;

		private bool _goThroughQueue;

		private Animator _currentAnimator;

		private float _stateTime;

		private float _speed;

		private bool _hasTouch;

		private RewardItemData _lootboxReward;

		private CurrencyType _rewardCurrencyType;

		private RewardsManager RewardsController => null;

		public override void PrepareShow()
		{
		}

		private void ProcessPossibleCharacterHuntData()
		{
		}

		public override void PrepareHide()
		{
		}

		public override void UpdateContext()
		{
		}

		protected override void SetData(RewardSliceStateInfo stateInfo)
		{
		}

		private void SetLootBoxData(PendingLootboxItem lootBox)
		{
		}

		private void ProcessLootBox()
		{
		}

		public void OnTapPointerDown()
		{
		}

		public void OnTapPointerUp()
		{
		}

		public void OnPrizesButtonClicked()
		{
		}

		private void SqueezeBox()
		{
		}

		private void OpenBox()
		{
		}

		private void ShowNextLootboxOrExit()
		{
		}

		private void HandleBoxOpened(PendingLootboxItem openedLootbox, List<RewardItemData> rewards)
		{
		}

		private void HandleCharacterUnlocked(CharacterOutfitIdentifier characterOutfit)
		{
		}

		private void HandleRewardMultiplied()
		{
		}

		public override void UpdateSlice()
		{
		}

		private void SpeedUp()
		{
		}

		private IEnumerator WaitForNavigationAndEndFlow()
		{
			return null;
		}

		private void EndFlow()
		{
		}

		private void ExitView()
		{
		}
	}
}
