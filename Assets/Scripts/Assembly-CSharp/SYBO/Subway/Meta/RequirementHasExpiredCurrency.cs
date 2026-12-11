using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	public class RequirementHasExpiredCurrency : AbstractRequirementInstance
	{
		private string _rawValue;

		public RequirementHasExpiredCurrency(string rawValue)
		{
		}

		public override bool Validate()
		{
			return false;
		}
	}
}
