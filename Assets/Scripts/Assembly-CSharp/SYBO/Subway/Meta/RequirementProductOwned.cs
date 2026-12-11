using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	public class RequirementProductOwned : AbstractRequirementInstance
	{
		private string _value;

		private RequirementOperation _operation;

		public RequirementProductOwned(string rawValue, RequirementOperation operation)
		{
		}

		public override bool Validate()
		{
			return false;
		}
	}
}
