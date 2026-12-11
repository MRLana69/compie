using System;
using System.Collections.Generic;
using SYBO.Components.Json;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	public class SpawnSetData : IComparable<SpawnSetData>
	{
		[Required]
		public string ID;

		public int Priority;

		public bool AllowsOtherSpawnSets;

		[EnumAsString]
		public ActivationMode ActivationMode;

		public float ActivationChance;

		public int MinDistanceToPrevious;

		public List<SpawnEntryData> SpawnEntries;

		public int CompareTo(SpawnSetData other)
		{
			return 0;
		}

		public static SpawnSetData FromJsonDict(JsonDict spawnSetDict)
		{
			return null;
		}
	}
}
