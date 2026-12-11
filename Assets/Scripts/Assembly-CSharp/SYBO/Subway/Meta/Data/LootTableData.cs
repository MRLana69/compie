using System;
using SYBO.Components.Json;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class LootTableData : IJsonKey
	{
		[JsonKey]
		public string ID;

		[Required]
		public LootTableEntryData[] Entries;

		public LootTableRewardOverrideData[] RewardOverrides;

		public LootTableMultiplierOverrideData MultiplierOverride;

		public RollFallbackData[] FallbackBehaviours;

		public string JsonKey => null;

		public LootTableRewardOverrideData GetRewardOverrideAt(int index)
		{
			return null;
		}

		public LootTableEntryData GetEntryAt(int index)
		{
			return null;
		}
	}
}
