namespace SYBO.Subway.Meta
{
	public class SeasonHuntProgressSnapshot : ISeasonHuntProgress, IRewardProgress
	{
		public bool HasUnclaimedReward { get; set; }

		public bool IsComplete { get; set; }

		public bool IsExpired { get; set; }

		public bool ReachedTimeGate { get; set; }

		public int CurrentTokens { get; set; }

		public int PreviousRewardTarget { get; set; }

		public int NextRewardTarget { get; set; }

		public int CurrentTierIndex { get; set; }

		public bool CurrentTierRepeating { get; set; }

		public long AbsoluteProgress => 0L;
	}
}
