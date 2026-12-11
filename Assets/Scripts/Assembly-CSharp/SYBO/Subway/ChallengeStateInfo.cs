using SYBO.Subway.Meta.Data.Challenge;
using SYBO.Subway.Meta.Models.Challenge;

namespace SYBO.Subway
{
	public class ChallengeStateInfo : StateInfoWithCallbacks
	{
		public string ChallengeID;

		public ChallengeKind RelatedChallengeKind;

		public string TargetCity;

		public ParticipationCost ParticipationData;

		public ChallengeKind ChallengeKind;

		public bool accessEnabled;

		public static ChallengeStateInfo From(ChallengeInstanceData challenge, ChallengeInstanceData relatedChallenge, bool accessEnabled)
		{
			return null;
		}
	}
}
