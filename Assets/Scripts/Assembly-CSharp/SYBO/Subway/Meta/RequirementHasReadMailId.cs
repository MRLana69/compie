using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	public class RequirementHasReadMailId : AbstractRequirementInstance
	{
		private string _rawValue;

		public RequirementHasReadMailId(string rawValue)
		{
		}

		public override bool Validate()
		{
			return false;
		}
	}
}
