using SYBO.Subway.Meta.Models.Challenge;

namespace SYBO.Subway.Meta
{
	public delegate void ChallengeAnalyticsEvent(ChallengeInstanceData challengeInstance, RewardTierData tier, int tierIndex);
}
