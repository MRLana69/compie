using System;
using System.Collections.Generic;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class LootTableMultiplierOverrideData
	{
		[Required]
		public int RequiredMultiplier;

		[Required]
		public int AppliedMultiplier;

		[Required]
		public List<MultiplierOverrideEntry> OverrideEntries;

		public bool GetOverrideForIndex(int index, out MultiplierOverrideEntry resultEntry)
		{
			resultEntry = null;
			return false;
		}
	}
}
