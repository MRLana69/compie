namespace SYBO.Subway.Meta
{
	public interface IChallengeProgress : IRewardProgress
	{
		bool IsComplete { get; }
	}
}
