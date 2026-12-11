namespace SYBO.Subway.Analytics
{
	public class SeasonHuntRewardClaimedEvent : AnalyticsDataEvent
	{
		public SeasonHuntRewardClaimedEvent()
			: base(null)
		{
		}

		public AnalyticsDataEvent Configure(int currentGameNumber, string seasonHuntId, int rewardNumber, int tokensRequired, int totalTokens, bool isNextRewardTimegated, bool isPremiumTrack)
		{
			return null;
		}
	}
}
