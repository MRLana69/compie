using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	public class RequirementNumSessions : RequirementIntArrayInstance
	{
		private string _rawValue;

		public RequirementNumSessions(string rawValue, RequirementOperation operation)
			: base(null, RequirementOperation.Equal)
		{
		}

		public override bool Validate()
		{
			return false;
		}
	}
}
