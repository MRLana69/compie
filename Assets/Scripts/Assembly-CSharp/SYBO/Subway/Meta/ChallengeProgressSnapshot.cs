namespace SYBO.Subway.Meta
{
	public class ChallengeProgressSnapshot : IChallengeProgress, IRewardProgress
	{
		public bool HasUnclaimedReward { get; set; }

		public bool IsComplete { get; set; }

		public long CurrentScore { get; set; }

		public long AbsoluteProgress => 0L;

		public int PreviousRewardTarget { get; set; }

		public int NextRewardTarget { get; set; }
	}
}
