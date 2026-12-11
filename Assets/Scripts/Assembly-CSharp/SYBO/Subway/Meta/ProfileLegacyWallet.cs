using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class ProfileLegacyWallet
	{
		[DataMember]
		public Dictionary<CurrencyType, int> CurrencyInventory;

		[DataMember]
		public ProfileLegacyPendingLootboxes LootboxQueue;
	}
}
