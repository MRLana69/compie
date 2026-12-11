using System;
using System.Collections.Generic;
using SYBO.Components.Json;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class GlobalFallbackEntry
	{
		[Required]
		public GlobalFallbackReward Default;

		[EnumAsString]
		public Dictionary<string, GlobalFallbackReward> CustomIds;
	}
}
