namespace SYBO.Subway
{
	public interface IRewardProgress
	{
		long AbsoluteProgress { get; }

		int PreviousRewardTarget { get; }

		int NextRewardTarget { get; }

		bool HasUnclaimedReward { get; }
	}
}
