using System;
using SYBO.Subway.Characters;

namespace Missions
{
	public class ScorePointsSingleLane : Award
	{
		private Character _character;

		private int _offset;

		public ScorePointsSingleLane(AwardStaticData awardData, PersistentAwardProgress savedProgress, Action<Award> handler)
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

		private void OnScoreChanged()
		{
		}

		private void OnLaneChanged(Character.OnChangeTrackDirection direction)
		{
		}
	}
}
