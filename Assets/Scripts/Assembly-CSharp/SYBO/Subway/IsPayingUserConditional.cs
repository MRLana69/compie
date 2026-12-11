using SYBO.Ads.Conditionals;

namespace SYBO.Subway
{
	public class IsPayingUserConditional : ClientCappingConditional
	{
		public override bool IsPlacementCapped()
		{
			return false;
		}
	}
}
