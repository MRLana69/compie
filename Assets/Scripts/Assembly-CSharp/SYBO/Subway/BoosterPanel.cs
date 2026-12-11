using DG.Tweening;
using SYBO.Common;
using SYBO.RunnerCore.Powers;
using SYBO.Subway.Meta;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class BoosterPanel : MonoBehaviour
	{
		private const float EarlyRunDistance = 5f;

		[SerializeField]
		private ActivePowerups _activePowerups;

		[SerializeField]
		private BoolVariable _runPaused;

		[SerializeField]
		private BoolVariable _isAlive;

		[SerializeField]
		private BoolVariable _countdownActive;

		[SerializeField]
		private GameObject _headstartsCountText;

		[SerializeField]
		private GameObject _headstartsGetText;

		[SerializeField]
		private Image _headstartGlow;

		[SerializeField]
		private Animator _headstartButtonAnimator;

		[SerializeField]
		private Speedometer _headstartSpeedometer;

		[SerializeField]
		private GameObject _scoreBoostersCountText;

		[SerializeField]
		private GameObject _scoreBoostersGetText;

		[SerializeField]
		private Image _scoreBoosterGlow;

		[SerializeField]
		private Animator _scoreBoosterAnimator;

		[SerializeField]
		private Speedometer _scoreBoosterSpeedometer;

		[SerializeField]
		private float _glowAlphaTarget;

		[SerializeField]
		private float _initialDelay;

		[SerializeField]
		private float _glowTime;

		[SerializeField]
		private float _buttonInterval;

		[SerializeField]
		private float _loopDelay;

		private bool _showingHeadstart;

		private bool _showingScoreBooster;

		private Sequence _headstartGlowSequence;

		private Sequence _scoreBoosterGlowSequence;

		private RunSessionData _runSessionData;

		private BoosterSystem _boosterSystem;

		private TutorialSystem _tutorialSystem;

		private PowerSystem _powerSystem;

		private bool CanUseBooster => false;

		private bool WithinHeadstartTimer => false;

		private bool WithinBoosterTimer => false;

		private WalletModel PlayerWallet => null;

		private int Headstarts => 0;

		private int ScoreBoosters => 0;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		public void Prepare()
		{
		}

		private void HandleOnRunPlayStateEntered()
		{
		}

		private void HandleOnPlayerRevived()
		{
		}

		private void HandleTutorialCompleted()
		{
		}

		private void StartBoosterTimers()
		{
		}

		private void HandlePowerupPickedUp()
		{
		}

		private void RefreshActiveBoosterPanels()
		{
		}

		private Sequence StartButtonGlowDelayed(Image glowSprite, float delay = 0f)
		{
			return null;
		}

		private Sequence AnimateButtonGlow(Image glowSprite)
		{
			return null;
		}

		private void HandleHeadstartTierChanged(int tier)
		{
		}

		private void HandleScoreBoosterTierChanged(int tier)
		{
		}

		private void HandleHeadstartEnded()
		{
		}

		private void UpdateCounters()
		{
		}

		private void Update()
		{
		}

		private void UpdateButtonVisibility()
		{
		}

		private void HideHeadstart()
		{
		}

		private void UpdateSpeedometerVisibility()
		{
		}

		public void HandleOnHeadstartButtonPressed()
		{
		}

		public void HandleOnScoreBoosterButtonPressed()
		{
		}
	}
}
