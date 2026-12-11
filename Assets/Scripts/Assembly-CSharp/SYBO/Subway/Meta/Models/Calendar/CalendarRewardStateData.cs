using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta.Models.Calendar
{
	[Serializable]
	public class CalendarRewardStateData
	{
		[DataMember]
		public int Index;

		[DataMember]
		public DateTime ClaimDate;

		[DataMember]
		public CalendarRewardStatus Status;

		[DataMember]
		public List<RewardWithFallback> Rewards;

		[DataMember]
		public bool IsSpecial;

		public bool IsDailyGift(DateTime time)
		{
			return false;
		}
	}
}
