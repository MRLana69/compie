namespace SYBO.Subway
{
	public interface ITierVisualOverride
	{
		SeasonHuntTierVisualState GetTierVisualStateOverride(int tierIndex);

		bool IsTierDisplayedAsCurrent(int tierIndex);

		void HandleTierWidgetBuilt(SeasonHuntTierWidget tierWidget);
	}
}
