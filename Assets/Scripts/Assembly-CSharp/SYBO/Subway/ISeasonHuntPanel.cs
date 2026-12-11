namespace SYBO.Subway
{
	public interface ISeasonHuntPanel
	{
		SeasonHuntTierVisualState GetTierVisualState(int tierIndex);

		bool IsTierDisplayedAsCurrent(int tierIndex);

		void HandleTryClaimReward(SeasonHuntTierWidget tierWidget);

		void HandleTrySkipTier();
	}
}
