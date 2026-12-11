using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data.Challenge;

namespace SYBO.Subway
{
	public class Milestone
	{
		public MetaPlayer Player;

		public int Priority;

		public long Target;

		public long Base;

		public bool ShowScore;

		public MilestoneDisplayData DisplayData;

		public MilestoneType MilestoneType;

		public string ChallengeID;

		public ChallengeSuccessParameter SuccessParameter;

		public ChallengeSuccessBehaviour SuccessBehaviour;

		public long ConvertedTarget => 0L;

		private float ConvertionRate => 0f;

		public void SetTypeFromParameter()
		{
		}
	}
}
