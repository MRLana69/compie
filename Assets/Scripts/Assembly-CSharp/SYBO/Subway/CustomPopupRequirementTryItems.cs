using SYBO.Subway.Meta.Data;

namespace SYBO.Subway
{
	public class CustomPopupRequirementTryItems : CustomPopupRequirementRewardedpopup<TryItemPopupData>
	{
		protected override TryItemPopupData GetPopup()
		{
			return null;
		}

		protected override bool OnValidate(TryItemPopupData tryItemData)
		{
			return false;
		}
	}
}
