using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	public class RequirementPreviousGameVersion : RequirementWithOperatorIntInstance
	{
		public RequirementPreviousGameVersion(string rawValue, RequirementOperation operation)
			: base(null, RequirementOperation.Equal)
		{
		}

		public override bool Validate()
		{
			return false;
		}

		private int VersionToInt(string patchString)
		{
			return 0;
		}

		protected override int Convert(string rawValue)
		{
			return 0;
		}
	}
}
