using System.Collections.Generic;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[ValidatableData]
	public class LootTableDataCollection
	{
		[Required]
		public Dictionary<string, float> TokenWeights;

		[Required]
		public LootTableData[] LootTables;

		private List<WeightedToken> _weightedTokens;

		public void RegisterReferences()
		{
		}

		private IReadOnlyCollection<LootTableData> GetItems()
		{
			return null;
		}

		public List<WeightedToken> GetWeightedTokens()
		{
			return null;
		}

		public LootTableData GetLootTableData(string lootTableId)
		{
			return null;
		}
	}
}
