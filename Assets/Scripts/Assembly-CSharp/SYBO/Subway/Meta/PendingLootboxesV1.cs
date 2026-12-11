using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class PendingLootboxesV1
	{
		[DataMember]
		public Dictionary<RewardOrigin, List<PendingLootboxItem>> UnopenedLootBoxes;

		public List<PendingLootboxItem> UnopenedToList()
		{
			return null;
		}
	}
}
