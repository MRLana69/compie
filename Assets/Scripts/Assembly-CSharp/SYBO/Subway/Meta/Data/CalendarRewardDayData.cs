using System;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class CalendarRewardDayData
	{
		[DataMember]
		public int Day;

		[DataMember]
		public RewardWithFallback[] Rewards;

		[DataMember]
		public bool IsSpecial;
	}
}
