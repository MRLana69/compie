using System.Collections.Generic;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway
{
	public static class LootTableVisualizationHelper
	{
		private const string MysteryBoxIdLootableID = "mysteryBox_loottable";

		private const string SuperMysteryBoxLootableID = "super_mysteryBox_loottable";

		public static List<LootTableVisualEntry> GetLootTableVisualization(LootTableData lootTableData)
		{
			return null;
		}

		public static List<LootTableEntryData> ValidEntriesForPlayer(LootTableData lootTableData)
		{
			return null;
		}

		private static LootTableEntryData GetGivableEntryData(LootTableEntryData entry, LootTableData lootTableData, int fallbackIndex = 0)
		{
			return null;
		}

		private static float TotalWeight(LootTableData lootTableData)
		{
			return 0f;
		}

		private static List<LootTableVisualEntry> ConvertToVisualEntries(List<LootTableEntryData> lootTableEntries, float totalWeight)
		{
			return null;
		}
	}
}
