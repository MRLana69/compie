using SYBO.Components.Localization.UIIntegration;
using SYBO.Subway.Meta.Data.Challenge;
using UnityEngine;

namespace SYBO.Subway
{
	public class ChallengeSuccessBanner : MonoBehaviour
	{
		[SerializeField]
		private TextMeshProLocalized _tipText;

		private ChallengeUIData _challengeUIData;

		public virtual void SetData(ChallengeUIData challengeUIData)
		{
		}

		private string GetLocalizedTip()
		{
			return null;
		}
	}
}
