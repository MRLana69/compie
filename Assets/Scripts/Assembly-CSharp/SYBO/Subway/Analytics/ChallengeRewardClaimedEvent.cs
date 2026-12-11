using System.Collections.Generic;

namespace SYBO.Subway.Analytics
{
	public class ChallengeRewardClaimedEvent : AnalyticsDataEvent
	{
		private const string ChallengeTypeIdKey = "challenge_type_id";

		private const string ChallengeSubTypeIdKey = "challenge_subtype_id";

		private const string RequirementTypeKey = "requirement_type";

		private const string RequirementValueKey = "requirement_value";

		private const string RewardNumberKey = "reward_no";

		private const string ClaimTypeKey = "Claim_type";

		private static readonly Dictionary<ChallengeEventAdState, ClaimType> StateToClaim;

		public ChallengeRewardClaimedEvent()
			: base(null)
		{
		}

		public AnalyticsDataEvent Configure(int currentGameNumber, int runNumber, int rewardNumber, long requirementForTier, string requirementType, string challengeId, string subtypeId, ChallengeEventAdState adState)
		{
			return null;
		}
	}
}
