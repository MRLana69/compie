using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	public class ProfileLegacyPendingLootboxes
	{
		[DataMember]
		public Dictionary<RewardOrigin, List<PendingLootboxItem>> UnopenedLootBoxes;

		public List<PendingLootboxItem> UnopenedToList()
		{
			return null;
		}
	}
}
