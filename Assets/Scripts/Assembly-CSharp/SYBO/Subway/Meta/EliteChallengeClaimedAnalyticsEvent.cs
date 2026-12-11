using SYBO.Subway.Meta.Models.Challenge;

namespace SYBO.Subway.Meta
{
	public delegate void EliteChallengeClaimedAnalyticsEvent(ChallengeInstanceData challengeInstance, EliteRewardTierData tier, int tierIndex);
}
