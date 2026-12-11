using UI.Generic.Layout;
using UnityEngine;
using WordHunt;

namespace UI.Pages.DailyChallengePageInternal
{
	public class RegularDayHelper : DayHelper
	{
		[SerializeField]
		private UILabel _dayLabel;

		[SerializeField]
		private UILabel _rewardLabel;

		[SerializeField]
		private UISprite _checkMark;

		[SerializeField]
		private UISprite _divider;

		[SerializeField]
		private UISprite _backgroundActive;

		[SerializeField]
		private UISprite _rewardCoinIcon;

		[SerializeField]
		private Layout _rewardLayout;

		[SerializeField]
		private GameObject[] _rewards;

		private int _dayIndex;

		public void SetIndex(int index)
		{
		}

		public override void Init()
		{
		}

		public override void RefreshDay()
		{
		}

		private void CompleteToday()
		{
		}

		private void ActivateToday()
		{
		}

		private void DeactivateToday()
		{
		}

		private bool ShouldActivateDivider(int dayIndex, int activeDayIndex)
		{
			return false;
		}

		private void SetupDay(WordHuntManager.WordHuntPayload huntPayload)
		{
		}
	}
}
