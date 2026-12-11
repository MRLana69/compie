using SYBO.Ads.Authorization;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	public class RequirementATTPermission : AbstractRequirementInstance
	{
		private RequirementOperation _operation;

		private ATTrackingManagerAuthorizationStatus _target;

		public RequirementATTPermission(string rawValue, RequirementOperation operation)
		{
		}

		public override bool Validate()
		{
			return false;
		}
	}
}
