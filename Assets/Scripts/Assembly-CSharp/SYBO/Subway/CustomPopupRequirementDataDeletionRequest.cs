namespace SYBO.Subway
{
	public class CustomPopupRequirementDataDeletionRequest : ICustomPopupRequirement
	{
		public bool Validate(PopupPlacement popupPlacement)
		{
			return false;
		}
	}
}
