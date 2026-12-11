using System.Collections.Generic;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[ValidatableData]
	public class SpawnData
	{
		[Required]
		public List<SpawnSetData> SpawnSets;

		[Required]
		public List<SpawnEntryData> PogostickSpawnEntries;
	}
}
