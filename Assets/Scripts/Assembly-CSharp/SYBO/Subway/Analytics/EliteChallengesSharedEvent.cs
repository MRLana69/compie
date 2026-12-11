using SYBO.Subway.Meta.Models.Challenge;

namespace SYBO.Subway.Analytics
{
	public class EliteChallengesSharedEvent : ChallengesSharedEvent
	{
		public new static SharedFeatureBaseEvent AsClaim(ChallengeInstanceData challenge, RewardTierData tier, int tierIndex, int runNumber)
		{
			return null;
		}

		public static SharedFeatureBaseEvent AsUnlock(ChallengeInstanceData challenge, RewardTierData tier, int runNumber)
		{
			return null;
		}

		private EliteChallengesSharedEvent(string name)
			: base(null)
		{
		}
	}
}
