using System.Collections.Generic;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[ValidatableData]
	public class LootBoxDataCollection
	{
		public Dictionary<string, LootBoxData> LootBoxes;

		public void RegisterReferences()
		{
		}

		private Dictionary<string, LootBoxData> GetLootBoxes()
		{
			return null;
		}

		public LootBoxData GetLootBoxData(string id)
		{
			return null;
		}
	}
}
