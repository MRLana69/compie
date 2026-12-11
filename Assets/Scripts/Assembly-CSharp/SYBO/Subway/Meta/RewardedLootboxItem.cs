using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	public class RewardedLootboxItem
	{
		[DataMember]
		public string LootboxID;

		[DataMember]
		public int Priority;

		[DataMember]
		public RewardOrigin Origin;
	}
}
