using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	public class RequirementHasCurrency : AbstractRequirementInstance
	{
		private string _currency;

		private int _amount;

		public RequirementHasCurrency(string rawValue)
		{
		}

		public override bool Validate()
		{
			return false;
		}
	}
}
