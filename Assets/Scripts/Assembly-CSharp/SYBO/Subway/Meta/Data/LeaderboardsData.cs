using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[ValidatableData]
	public class LeaderboardsData
	{
		[Required]
		public int UpdateFrequency;

		[Required]
		public int FriendRunsNeeded;

		[Required]
		public LeaderboardEntryData[] DefaultLeaderboards;
	}
}
