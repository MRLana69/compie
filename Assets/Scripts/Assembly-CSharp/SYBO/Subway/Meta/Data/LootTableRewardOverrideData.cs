using System;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class LootTableRewardOverrideData
	{
		[Required]
		public int LootBoxIndex;

		[Required]
		public string LootTableId;

		public LootTableData LootTable => null;
	}
}
