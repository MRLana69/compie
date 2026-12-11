using UnityEngine;

namespace SYBO.Subway
{
	public class MissionSlice : TabbedSlice
	{
		[SerializeField]
		private MissionStatusOverview _missionStatusOverview;

		[SerializeField]
		private AchievementsStatusOverview _achievementStatusOverview;

		public override void PrepareShow()
		{
		}

		private void HandleFeedbackStarted()
		{
		}

		private void HandleFeedbackDone()
		{
		}

		private void HandleBackButton()
		{
		}

		protected override void HandleTabSelected(int index)
		{
		}

		public override void PrepareHide()
		{
		}

		public override void UpdateContext()
		{
		}
	}
}
