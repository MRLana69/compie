using SYBO.Subway.Meta.Models.Challenge;

namespace SYBO.Subway.Analytics
{
	public class ChallengesSharedEvent : SharedFeatureBaseEvent
	{
		public static SharedFeatureBaseEvent AsClaim(ChallengeInstanceData challenge, RewardTierData tier, int tierIndex, int runNumber)
		{
			return null;
		}

		public static SharedFeatureBaseEvent AsUnlock(ChallengeInstanceData challenge, RewardTierData tier, int tierIndex, int runNumber)
		{
			return null;
		}

		public static SharedFeatureBaseEvent AsOptin(ChallengeInstanceData challenge)
		{
			return null;
		}

		protected ChallengesSharedEvent(string name)
			: base(null)
		{
		}

		protected static SharedFeatureClaimType GetClaimType(RewardTierData tier)
		{
			return SharedFeatureClaimType.Default;
		}

		protected static SharedFeatureRequirementType GetRequirementType(ChallengeInstanceData challenge)
		{
			return SharedFeatureRequirementType.Coins;
		}
	}
}
