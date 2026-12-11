using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class CharacterHuntModel : ModelBase
	{
		public const string FilePath = "character_hunt.json";

		[DataMember]
		public DateTime CurrentEventStart;

		[DataMember]
		public int CurrentWordIndex;

		[DataMember]
		public int CurrentLetterIndex;

		[DataMember]
		public bool HasCompletedPreviousCharacter;

		[DataMember]
		public List<int> PendingCharacterRewards;

		public override string Identifier => null;

		public override string FileName => null;

		public void IncrementLetterIndex()
		{
		}

		public void AddPendingCharacterRewards(int value)
		{
		}

		public void ClearPendingcharacterRewards()
		{
		}

		public void IncrementWordIndex(int cap = int.MaxValue)
		{
		}

		public int DequeueNextPendingCharacterReward()
		{
			return 0;
		}

		public int PeekNextPendingCharacterReward()
		{
			return 0;
		}

		public static implicit operator WordHuntModel(CharacterHuntModel state)
		{
			return null;
		}

		private void OverrideWith(CharacterHuntModel model)
		{
		}
	}
}
