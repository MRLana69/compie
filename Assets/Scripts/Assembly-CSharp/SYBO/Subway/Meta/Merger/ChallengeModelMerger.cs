using SYBO.Subway.Meta.Models.Challenge;

namespace SYBO.Subway.Meta.Merger
{
	public class ChallengeModelMerger : ModelMerger<ChallengeModel>
	{
		public override void MergeInner(ChallengeModel source, ChallengeModel other, MergeGameSnapshot gameSnapshot)
		{
		}

		private void MergeChallengeStates(ChallengeInstanceData source, ChallengeInstanceData other)
		{
		}
	}
}
