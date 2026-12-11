using System;
using Info;

namespace Missions
{
	public class OwnBoardsAward : Award
	{
		public OwnBoardsAward(AwardStaticData awardData, PersistentAwardProgress savedProgress, Action<Award> handler)
			: base(null, null, null)
		{
		}

		private int GetNumberOfOwnedBoards()
		{
			return 0;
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

		private void BoardUnlocked(Boards.BoardId boardId)
		{
		}
	}
}
