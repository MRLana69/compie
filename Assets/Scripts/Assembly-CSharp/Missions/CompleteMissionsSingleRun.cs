using System;

namespace Missions
{
	public class CompleteMissionsSingleRun : Award
	{
		private int _progress;

		private int _offset;

		public CompleteMissionsSingleRun(AwardStaticData awardData, PersistentAwardProgress savedProgress, Action<Award> handler)
			: base(null, null, null)
		{
		}

		protected override int GetProgressForGoal(AwardGoal goal)
		{
			return 0;
		}

		public override bool IsGoalAccomplished(AwardGoal goal)
		{
			return false;
		}

		protected override void ActivateCurrentAwardTier()
		{
		}

		protected override void DeactivateCurrentAwardTier()
		{
		}

		protected override void RecordNewOffsets()
		{
		}

		private void OnRunStarted()
		{
		}

		private void OnRunEnded()
		{
		}

		private void OnMissionCompleted(string description, int missionIndex)
		{
		}
	}
}
