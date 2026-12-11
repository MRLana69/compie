using System;

namespace SYBO.Subway.Meta.Models.Calendar
{
	[Serializable]
	public enum CalendarRewardStatus
	{
		Locked = 0,
		Unclaimed = 1,
		Claimed = 10
	}
}
