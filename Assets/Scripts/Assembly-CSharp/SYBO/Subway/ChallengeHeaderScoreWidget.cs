using SYBO.Components.Localization.UIIntegration;
using SYBO.Components.UI;
using SYBO.Subway.Meta.Models.Challenge;
using SYBO.Subway.UI.Schemas;
using UnityEngine;

namespace SYBO.Subway
{
	public class ChallengeHeaderScoreWidget : MonoBehaviour
	{
		private const string ChallengeHowToPlay = "ui.event_info_popup.how_to_play";

		[SerializeField]
		private TextMeshProLocalized _scoreTypeText;

		[SerializeField]
		private NumberLocalized _playerScore;

		[SerializeField]
		private SYBOButton _infoButton;

		[SerializeField]
		private ChallengeHeaderScoreWidgetColorSchemaReceiver _colorSchema;

		private ChallengeInstanceData _challengeInstance;

		private void Awake()
		{
		}

		public void Initialize(ChallengeInstanceData challengeInstance)
		{
		}

		private void HandleShowOnboardingPopup()
		{
		}

		public void ShowPlayerScore(bool showElements)
		{
		}

		private string GetLocalizedScoreTypeText()
		{
			return null;
		}

		private void OnDestroy()
		{
		}
	}
}
