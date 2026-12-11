using System;
using System.Collections.Generic;
using SYBO.Components.Json;

namespace SYBO.Subway.Migration
{
	[Serializable]
	public class AwardProgress
	{
		[EnumAsString]
		public AwardTierType activeTierType;

		[EnumAsString]
		public AwardTierType progressTierType;

		public string currentActiveAwardState;

		public string currentProgressAwardState;

		public DateTime lastActiveStateChangeDateTime;

		public int offset;

		public Dictionary<Stat, int> statOffset;

		public bool hasMigratedToUseStatOffset;
	}
}
