using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	public class ProfileLegacyCharacterHunt
	{
		[DataMember]
		public int CurrentOccurrence;

		[DataMember]
		public int CurrentWordIndex;

		[DataMember]
		public int CurrentLetterIndex;

		[DataMember]
		public bool HasCompletedPreviousCharacter;

		[DataMember]
		public List<int> PendingCharacterRewards;
	}
}
