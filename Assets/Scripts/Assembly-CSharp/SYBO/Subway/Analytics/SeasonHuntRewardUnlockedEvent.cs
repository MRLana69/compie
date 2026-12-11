namespace SYBO.Subway.Analytics
{
	public class SeasonHuntRewardUnlockedEvent : AnalyticsDataEvent
	{
		public SeasonHuntRewardUnlockedEvent()
			: base(null)
		{
		}

		public AnalyticsDataEvent Configure(int currentGameNumber, int runNumber, string seasonHuntId, int rewardNumber, int tokensRequired, int totalTokens, bool isNextRewardTimegated, bool isPremiumTrack)
		{
			return null;
		}
	}
}
