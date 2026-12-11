using JetBrains.Annotations;
using UnityEngine;
using WeeklyHunt;

namespace UI.Popups
{
	public class WeeklyHuntTesterPopup : UIPopup
	{
		private enum PeriodTiming
		{
			None = 0,
			Beginning = 1,
			FiveMinsToExpiry = 2,
			ThirtySecsToExpiry = 3
		}

		private enum ProgressStates
		{
			None = 0,
			Zero = 1,
			AlmostComplete = 2,
			Complete = 3
		}

		[SerializeField]
		private SelectPopupButton _weekSelectPopupButton;

		[SerializeField]
		private SelectPopupButton _timingSelectPopupButton;

		[SerializeField]
		private SelectPopupButton _progressStatesPopupButton;

		private WeeklyHuntData.PrizePeriodId _selectedPeriod;

		private PeriodTiming _periodTiming;

		private ProgressStates _progressState;

		private void Start()
		{
		}

		public void OnWeekSelected()
		{
		}

		public void OnTimeSelected()
		{
		}

		public void OnProgressSelected()
		{
		}

		[UsedImplicitly]
		public void SaveAndClose()
		{
		}

		[UsedImplicitly]
		public void ResetWeeklyHunt()
		{
		}
	}
}
