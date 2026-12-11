using System;
using SYBO.Subway.Info;

namespace Missions
{
	public class OwnCharactersAward : Award
	{
		public OwnCharactersAward(AwardStaticData awardData, PersistentAwardProgress savedProgress, Action<Award> handler)
			: base(null, null, null)
		{
		}

		private int GetNumberOfOwnedCharacters()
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

		private void OnCharacterUnlocked(Characters.CharacterId id, bool unlockedByRestore)
		{
		}
	}
}
