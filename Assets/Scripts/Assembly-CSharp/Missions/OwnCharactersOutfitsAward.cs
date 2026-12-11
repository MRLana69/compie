using System;
using SYBO.Subway.Info;

namespace Missions
{
	public class OwnCharactersOutfitsAward : Award
	{
		public OwnCharactersOutfitsAward(AwardStaticData awardData, PersistentAwardProgress savedProgress, Action<Award> handler)
			: base(null, null, null)
		{
		}

		private int GetNumberOfOwnedCharacterOutfits()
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

		private void OnOutfitUnlocked(Characters.CharacterId id, int outfitIndex)
		{
		}

		protected override void RecordNewOffsets()
		{
		}
	}
}
