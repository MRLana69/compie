using SYBO.Subway.Meta.Models.Challenge;

namespace SYBO.Subway
{
	public class CustomPopupRequirementChallenges : ICustomPopupRequirement
	{
		public bool Validate(PopupPlacement popupPlacement)
		{
			return false;
		}

		private bool ShouldSkipPopupForChallenge(ChallengeInstanceData challengeInstanceData)
		{
			return false;
		}
	}
}
