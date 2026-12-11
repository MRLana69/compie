using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	public class RequirementNoPromotionsInGroup : AbstractRequirementInstance
	{
		private string _value;

		public RequirementNoPromotionsInGroup(string rawValue)
		{
		}

		public override bool Validate()
		{
			return false;
		}
	}
}
