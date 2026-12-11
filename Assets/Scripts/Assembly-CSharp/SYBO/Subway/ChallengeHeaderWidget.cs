using SYBO.Components.Localization.UIIntegration;
using SYBO.Subway.Meta.Data.Challenge;
using SYBO.Subway.Meta.Models.Challenge;
using SYBO.Subway.UI.Schemas;
using UnityEngine;

namespace SYBO.Subway
{
	public class ChallengeHeaderWidget : MonoBehaviour
	{
		[SerializeField]
		private ImageLoader _iconLoader;

		[SerializeField]
		private GameObject _headlineParent;

		[SerializeField]
		private TextMeshProLocalized _headline;

		[SerializeField]
		private UITimeIndicator _timeIndicator;

		[SerializeField]
		private TextMeshProLocalized _subTitleText;

		[SerializeField]
		private ChallengeHeaderScoreWidget _scoreWidget;

		[SerializeField]
		private ChallengeHeaderWidgetColorSchemaReceiver _colorSchemaReceiver;

		private ChallengeInstanceData _challengeInstance;

		private ChallengeUIData _uiData;

		public virtual void Initialize(ChallengeInstanceData challengeInstance)
		{
		}

		public void UpdateVisuals(bool showElements)
		{
		}

		private void SetSubHeader()
		{
		}

		private void ShowTimer(bool showElements)
		{
		}

		private string GetLocalizedHeadline()
		{
			return null;
		}
	}
}
