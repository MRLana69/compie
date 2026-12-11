using System;
using SYBO.Components.Json;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class LootTableEntryData : IWeightedElement
	{
		[Required]
		[EnumAsString]
		public LootTableEntryType Type;

		public string ID;

		[Required]
		public int Weight;

		[Required]
		public int Min;

		[Required]
		public int Max;

		public int Multiplier;

		[EnumAsString]
		public EntryVisualizationCategory VisualizationCategory;

		int IWeightedElement.Weight => 0;

		public LootTableEntryData(LootTableEntryData other)
		{
		}

		public bool Equals(LootTableEntryData other)
		{
			return false;
		}
	}
}
