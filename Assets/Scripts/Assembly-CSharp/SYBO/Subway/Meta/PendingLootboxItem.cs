using System;
using System.Runtime.Serialization;
using SYBO.Components.Json;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class PendingLootboxItem
	{
		[DataMember]
		public string LootboxID;

		[DataMember]
		public int Priority;

		[EnumAsString]
		[DataMember]
		public RewardOrigin Origin;

		[DataMember]
		[EnumAsString]
		public RewardOrigin AnalyticsOrigin;
	}
}
