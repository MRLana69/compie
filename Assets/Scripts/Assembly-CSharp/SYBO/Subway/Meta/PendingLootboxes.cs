using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class PendingLootboxes
	{
		[DataMember]
		public List<PendingLootboxItem> UnopenedLootBoxes;

		public void AddPendingLootBox(string id, RewardOrigin origin, int priority = 0, bool addToFrontOfQueue = false)
		{
		}

		public void AddPendingLootBox(PendingLootboxItem pendingLootbox, bool addToFrontOfQueue = false)
		{
		}

		public PendingLootboxItem PeekNextPendingLootBox()
		{
			return null;
		}

		public PendingLootboxItem DequeueLootBox()
		{
			return null;
		}

		public void ClearQueue()
		{
		}

		public void ClearAll()
		{
		}

		public void Merge(PendingLootboxes otherLootboxQueue)
		{
		}
	}
}
