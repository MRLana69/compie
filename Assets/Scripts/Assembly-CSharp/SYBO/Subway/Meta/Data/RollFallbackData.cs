using System;
using SYBO.Components.Json;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class RollFallbackData
	{
		[EnumAsString]
		[Required]
		public RollFallbackBehaviour Behaviour;

		public LootTableEntryData Reward;
	}
}
