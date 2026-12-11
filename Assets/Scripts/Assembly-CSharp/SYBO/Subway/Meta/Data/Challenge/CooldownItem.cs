using System;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta.Data.Challenge
{
	[Serializable]
	public class CooldownItem
	{
		[DataMember]
		public DateTime LastUsedDateTime;

		[DataMember]
		public int CooldownTime;

		[DataMember]
		public int CurrentSkipCooldownCostIndex;

		[DataMember]
		public int NextSkipCooldownCost;

		public bool IsActive(DateTime clientTime)
		{
			return false;
		}
	}
}
