using SYBO.Subway.ColorReceivers;
using SYBO.Subway.Meta.Data.Challenge;
using SYBO.Subway.Meta.Models.Challenge;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class ChallengeObjectiveBanner : MonoBehaviour
	{
		[SerializeField]
		private TextMeshProUGUI _tipText;

		[SerializeField]
		private CanvasGroup _canvasGroup;

		[SerializeField]
		private CanvasGroup _textCanvasGroup;

		[SerializeField]
		private ImageLoader _iconLoader;

		[SerializeField]
		private MilestoneColorReceiver _colorReceiver;

		[SerializeField]
		private string _scoreKey;

		[SerializeField]
		private string _scoreKeySingleRun;

		[SerializeField]
		private float _fadeInDuration;

		[SerializeField]
		private float _fadeOutDuration;

		[SerializeField]
		private float _fromScale;

		[SerializeField]
		private float _waitSeconds;

		[SerializeField]
		private AnimationCurve _iconScaleCurve;

		[SerializeField]
		private float _waitToShowTickerSeconds;

		[SerializeField]
		private float _iconScaleDuration;

		private ChallengeInstanceData _challengeInstance;

		private ChallengeUIData _uiData;

		private bool _loaded;

		private MilestoneWidgetController _challengeMilestoneWidget;

		public void Initialize(ChallengeInstanceData challengeInstance)
		{
		}

		public void AssignMilestoneWidget(MilestoneWidgetController widgetController)
		{
		}

		public void UpdateVisuals(bool showElements)
		{
		}

		private void HideIconSequence()
		{
		}

		private string GetLabelText(ChallengeInstanceData currentChallenge, int score)
		{
			return null;
		}

		private int GetTargetScore(ChallengeInstanceData currentChallenge, int score)
		{
			return 0;
		}

		private void LoadSchema(string schemaId)
		{
		}
	}
}
