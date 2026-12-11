using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	public class RequirementIsAppInstalled : AbstractRequirementInstance
	{
		private string _rawValue;

		public RequirementIsAppInstalled(string rawValue)
		{
		}

		public override bool Validate()
		{
			return false;
		}
	}
}
