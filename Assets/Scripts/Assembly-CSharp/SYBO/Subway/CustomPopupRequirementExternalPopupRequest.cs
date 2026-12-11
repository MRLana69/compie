namespace SYBO.Subway
{
	public class CustomPopupRequirementExternalPopupRequest : ICustomPopupRequirement
	{
		private string _externalPopupId;

		public CustomPopupRequirementExternalPopupRequest(string externalPopupId)
		{
		}

		public bool Validate(PopupPlacement popupPlacement)
		{
			return false;
		}
	}
}
