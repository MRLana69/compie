using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	public class RequirementUnclaimedCalendarRewardStreak : RequirementIntArrayInstance
	{
		private string _rawValue;

		public RequirementUnclaimedCalendarRewardStreak(string rawValue, RequirementOperation operation)
			: base(null, RequirementOperation.Equal)
		{
		}

		public override bool Validate()
		{
			return false;
		}
	}
}
