using System;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class ProfileLegacyWordHunt
	{
		[DataMember]
		public int LastCheckedWordIndex;

		[DataMember]
		public int CurrentStreak;

		[DataMember]
		public int CurrentLetterIndex;
	}
}
