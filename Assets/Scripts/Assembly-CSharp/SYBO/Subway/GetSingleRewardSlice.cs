using System.Collections;
using SYBO.Components.UI;
using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class GetSingleRewardSlice : RewardSlice
	{
		private enum RewardState
		{
			Default = 0,
			Showing = 1,
			SpeedUp = 2,
			Shown = 3
		}

		[SerializeField]
		private float _rewardDetailsDisplayTime;

		[SerializeField]
		private float _clickDelay;

		[SerializeField]
		private float _dismissDelay;

		[SerializeField]
		private float _animatorBoostSpeed;

		[SerializeField]
		private SYBOButton _okButton;

		private Animator _currentAnimator;

		private RewardItemData _reward;

		private RewardState _rewardState;

		private Coroutine _activateClickRoutine;

		public override void PrepareShow()
		{
		}

		private IEnumerator WaitForClickActive()
		{
			return null;
		}

		protected override void SetData(RewardSliceStateInfo stateInfo)
		{
		}

		private void SetRewardData(RewardItemData rewardData)
		{
		}

		private IEnumerator WaitAndShowRewards()
		{
			return null;
		}

		public void OnTapToContinue()
		{
		}

		private void DisplayReward()
		{
		}

		private IEnumerator WaitToDismiss()
		{
			return null;
		}

		private void SpeedUp()
		{
		}

		public override void PrepareHide()
		{
		}

		private void ExitView()
		{
		}

		private void HandleCharacterUnlocked(CharacterOutfitIdentifier characterOutfit)
		{
		}
	}
}
