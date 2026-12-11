using System;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class LootRolledEntry
	{
		[DataMember]
		public string Id;

		[DataMember]
		public DateTime LastUpdateDay;

		[DataMember]
		public int NextRollIndex;
	}
}
