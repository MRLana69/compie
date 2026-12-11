using System;

namespace Missions
{
	public class StatAward : Award
	{
		private bool _shouldMigrateToUseStatOffset;

		public StatAward(AwardStaticData awardData, PersistentAwardProgress savedProgress, Action<Award> handler)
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

		private int OffsetForStat(Stat stat)
		{
			return 0;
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

		private void OnStatChanged(Stat stat, int newValue)
		{
		}
	}
}
