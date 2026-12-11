using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	public class RequirementDaysPlayed : RequirementIntArrayInstance
	{
		private string _rawValue;

		public RequirementDaysPlayed(string rawValue, RequirementOperation operation)
			: base(null, RequirementOperation.Equal)
		{
		}

		public override bool Validate()
		{
			return false;
		}
	}
}
