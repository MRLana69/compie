using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	public class RequirementRandomChance : AbstractRequirementInstance
	{
		private float _value;

		private SyboRandom _random;

		public RequirementRandomChance(string rawValue, SyboRandom syboRandom)
		{
		}

		public override bool Validate()
		{
			return false;
		}
	}
}
