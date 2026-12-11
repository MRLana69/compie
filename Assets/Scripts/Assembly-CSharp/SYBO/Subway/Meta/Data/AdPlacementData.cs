using System;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class AdPlacementData : BaseAdPlacementData
	{
		[DataMember]
		public string RewardLootTableId;

		[DataMember]
		public RewardItemData Reward;

		[DataMember]
		public string RviPlacementId;

		[DataMember]
		public bool RviEnabled;

		[DataMember]
		public RequirementsCollection RviRequirements;

		public LootTableData RewardLootTable => null;
	}
}
