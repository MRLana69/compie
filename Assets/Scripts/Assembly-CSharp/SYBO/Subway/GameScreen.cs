using System.Collections.Generic;
using System.Text;
using DG.Tweening;
using SYBO.Build.Environment;
using SYBO.Components.UI;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class GameScreen : Slice
	{
		[SerializeField]
		private BoosterPanel _boosterPanel;

		[SerializeField]
		private TMP_Text _coinsText;

		[SerializeField]
		private GameObject _pauseButton;

		[SerializeField]
		private CanvasGroup _pauseButtonCanvas;

		[SerializeField]
		private float _fadeDuration;

		[SerializeField]
		private float _fadeDelay;

		[SerializeField]
		private TMPAutoSizeHelper _autoSizedScoreText;

		[SerializeField]
		private ScoreMultiplierEffects _scoreMultiplierEffects;

		[SerializeField]
		private List<PowerupIndicator> _powerupIndicators;

		[SerializeField]
		private float _powerupsOffsetX;

		[SerializeField]
		private float _powerupsOffsetY;

		[SerializeField]
		private RectTransform _powerupBasePos;

		[SerializeField]
		private SeasonTokenDisplayWidget _seasonTokenDisplay;

		[SerializeField]
		private ChallengeObjectiveBanner _challengeObjectiveBanner;

		[SerializeField]
		private ChallengeHeaderWidget _challengeHeaderWidget;

		[SerializeField]
		private MilestoneWidgetController _challengeMilestoneWidget;

		[SerializeField]
		private GameObject _debugGroup;

		private InRunStateInfo _stateInfo;

		private RunSessionData _runSessionData;

		private int _lastCoinPickup;

		private int _lastPointsEarned;

		private Vector3 _basePosition;

		private ReviveSystem _reviveSystem;

		private Tween _pauseButtonTween;

		private readonly List<PowerupIndicator> _activeIndicators;

		private readonly StringBuilder _stringBuilder;

		protected override void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		public override void PrepareShow()
		{
		}

		private void UpdatePauseButtonState()
		{
		}

		public override void UpdateContext()
		{
		}

		public override void PrepareHide()
		{
		}

		private void HandleEnvironmentRequest(ClientEnvironment environment)
		{
		}

		private void HandleOnCoinsPickedUp()
		{
		}

		private void HandleOnPointsEarned()
		{
		}

		private void HandleOnCharacterDied()
		{
		}

		private void HandleOnSeasonTokenPickedUp()
		{
		}

		private void HandlePowerupIndicatorShown(PowerupIndicator indicator)
		{
		}

		private void HandlePowerupIndicatorHidden(PowerupIndicator indicator)
		{
		}

		private void SortActivePowerupIndicators()
		{
		}

		public void PauseButtonClicked()
		{
		}
	}
}
