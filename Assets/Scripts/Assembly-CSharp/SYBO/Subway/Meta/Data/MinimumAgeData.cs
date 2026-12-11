using System;
using System.Collections.Generic;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class MinimumAgeData
	{
		[Required]
		public int DefaultAge;

		public Dictionary<string, int> CustomAgeEntries;

		public int GetAge(string ageEntryKey)
		{
			return 0;
		}
	}
}
