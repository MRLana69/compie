namespace SYBO.Subway.Meta
{
	public interface ISeasonHuntProgress : IRewardProgress
	{
		bool IsComplete { get; }

		bool IsExpired { get; }

		bool ReachedTimeGate { get; }

		int CurrentTokens { get; }

		int CurrentTierIndex { get; }

		bool CurrentTierRepeating { get; }
	}
}
