using UnityEngine;

namespace UI.Pages.DailyChallengePageInternal
{
	public class FinalDayHelper : DayHelper
	{
		private class DailyWordPayload
		{
			public bool mostRecentlyCompletedIsToday;

			public int activeDayIndex;
		}

		[SerializeField]
		private UILabel _dayLabel;

		[SerializeField]
		private UILabel _rewardLabel;

		[SerializeField]
		private UISprite _checkMark;

		[SerializeField]
		private UISprite _background;

		[SerializeField]
		private Color _activeLabelColor;

		[SerializeField]
		private Color _activeLabelShadowColor;

		[SerializeField]
		private Color _inactiveLabelColor;

		[SerializeField]
		private Color _inactiveLabelShadowColor;

		[SerializeField]
		private UISprite[] _beams;

		[SerializeField]
		private UISprite _glow;

		private const int DEFAULT_CHECKMARK_SIZE = 40;

		private const int MAX_CHECKMARK_SIZE = 100;

		private const int MIN_CHECKMARK_SIZE = 34;

		private const float DEFAULT_ASPECT = 1.5f;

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

		private DailyWordPayload GetData()
		{
			return null;
		}

		private void SetupDay(DailyWordPayload payload)
		{
		}

		public void Hide2DOverlaySprites()
		{
		}
	}
}
