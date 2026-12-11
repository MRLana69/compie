using System;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public enum SeasonRewardStatus
	{
		None = 0,
		Unlocked = 1,
		Claimed = 2,
		ClaimedAsFallback = 3
	}
}
