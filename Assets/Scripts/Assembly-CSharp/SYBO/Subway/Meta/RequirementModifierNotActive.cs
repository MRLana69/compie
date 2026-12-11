using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	public class RequirementModifierNotActive : AbstractRequirementInstance
	{
		private string _rawValue;

		public RequirementModifierNotActive(string rawValue)
		{
		}

		public override bool Validate()
		{
			return false;
		}
	}
}
