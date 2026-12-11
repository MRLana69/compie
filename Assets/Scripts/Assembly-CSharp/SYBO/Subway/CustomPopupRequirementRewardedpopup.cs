using SYBO.Subway.Meta.Data;

namespace SYBO.Subway
{
	public abstract class CustomPopupRequirementRewardedpopup<TPopup> : ICustomPopupRequirement where TPopup : RewardedPopupData
	{
		protected abstract TPopup GetPopup();

		public bool Validate(PopupPlacement popupPlacement)
		{
			return false;
		}

		protected virtual bool OnValidate(TPopup popupData)
		{
			return false;
		}
	}
}
