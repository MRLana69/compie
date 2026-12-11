using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class WalletModelV2 : ModelBase
	{
		public const string FilePath = "wallet.json";

		[DataMember]
		public Dictionary<CurrencyType, ExpirableValue<int>> Currencies;

		[DataMember]
		public PendingLootboxesV1 LootboxQueue;

		[DataMember]
		public Dictionary<CurrencyType, bool> CurrencyAllowedInRun;

		[DataMember]
		public Dictionary<string, int> LootBoxesOpened;

		[DataMember]
		public List<string> OwnedOnlyBuyOnceProducts;

		public override string Identifier => null;

		public override string FileName => null;
	}
}
