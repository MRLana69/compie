using SYBO.Subway.Meta.Models.Challenge;

namespace SYBO.Subway.Meta
{
	public class ChallengeAccess
	{
		public bool DoesPlayerQualify(ChallengeInstanceData challengeInstance)
		{
			return false;
		}

		public AccessState GetAccessState(ChallengeInstanceData challengeInstance)
		{
			return AccessState.None;
		}
	}
}
