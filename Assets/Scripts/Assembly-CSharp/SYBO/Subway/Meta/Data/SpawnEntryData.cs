using System.Collections.Generic;
using SYBO.Components.Json;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	public class SpawnEntryData : IWeightedElement
	{
		[Required]
		public string SpawnID;

		public int Weight;

		public int MinDistanceToPrevious;

		[EnumAsString]
		public List<SpawnLocationGroup> Groups;

		int IWeightedElement.Weight => 0;
	}
}
