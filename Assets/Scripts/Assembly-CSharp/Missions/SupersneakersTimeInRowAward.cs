using System;

namespace Missions
{
	public class SupersneakersTimeInRowAward : Award
	{
		public SupersneakersTimeInRowAward(AwardStaticData awardData, PersistentAwardProgress savedProgress, Action<Award> handler)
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

		private void OnTimeChanged()
		{
		}
	}
}
