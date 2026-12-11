using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	public class LootRolledModel : ModelBase
	{
		public const string FilePath = "loot_rolled.json";

		[DataMember]
		public List<LootRolledEntry> LootRolledEntries;

		public override string FileName => null;

		public override string Identifier => null;

		public int NumRolled(string lootTableId)
		{
			return 0;
		}

		public void IncrementEntry(string lootTableId)
		{
		}

		public LootRolledEntry GetOrCreateEntry(string id)
		{
			return null;
		}

		private void UpdateEntryIfRequired(LootRolledEntry entry)
		{
		}
	}
}
