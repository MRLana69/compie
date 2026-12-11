using System;
using SYBO.Components.Json;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class LootBoxData : IJsonKey
	{
		[JsonKey]
		public string ID;

		[Required]
		public string Name;

		[Required]
		public string VisualId;

		[Required]
		public string LootTableId;

		public string JsonKey => null;

		public LootTableData LootTable => null;
	}
}
