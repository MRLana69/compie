namespace SYBO.Subway.Analytics
{
	public class ChallengeRewardUnlockedEvent : AnalyticsDataEvent
	{
		private const string RequirementTypeKey = "requirement_type";

		private const string ChallengeTypeIdKey = "challenge_type_id";

		private const string ChallengeSubTypeId = "challenge_subtype_id";

		private const string StartScoreMultiplier = "start_score_multiplier";

		private const string RequirementValue = "requirement_value";

		private const string ReachedValue = "reached_value";

		private const string RewardNumberKey = "reward_no";

		public ChallengeRewardUnlockedEvent()
			: base(null)
		{
		}

		public AnalyticsDataEvent Configure(int currentGameNumber, int runNumber, int rewardNumber, long requirementForTier, string requirementType, string challengeId, string subtypeId, long score, int multiplierOnStart)
		{
			return null;
		}
	}
}
