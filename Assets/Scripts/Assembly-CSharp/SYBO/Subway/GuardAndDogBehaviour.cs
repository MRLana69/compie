using System.Collections;
using DG.Tweening;
using SYBO.Common;
using SYBO.RunnerCore.Character;
using SYBO.RunnerCore.Entities;
using UnityEngine;

namespace SYBO.Subway
{
	public class GuardAndDogBehaviour : MonoBehaviour
	{
		[SerializeField]
		private float _minDistance;

		[SerializeField]
		private float _maxDistance;

		[SerializeField]
		private float _catchupTime;

		[SerializeField]
		private float _catchupResetTime;

		[SerializeField]
		private float _laneChangeSmoothTime;

		[SerializeField]
		private float _groundHeightSmoothTime;

		[SerializeField]
		private float _relativeGuardJumpHeight;

		[SerializeField]
		private float _dogTrainFlyDelay;

		[SerializeField]
		private float _guardTrainFlyDelay;

		[SerializeField]
		private float _movingTrainHitCameraDistance;

		[SerializeField]
		private float _trainHitCatchupTime;

		[SerializeField]
		private EntityType _movingTrainType;

		[SerializeField]
		private float _characterFlyFallback;

		[SerializeField]
		private float _guardTutorialFallbackDistance;

		[SerializeField]
		private float _deathRaycastDistance;

		[SerializeField]
		private EventChannel _playGuardProximityAudio;

		[SerializeField]
		private bool _debug;

		[SerializeField]
		private GuardAndDogGraphics _guardAndDogGraphics;

		private SmoothFloat _followX;

		private SmoothFloat _followY;

		private float _guardY;

		private float _jumpVelocity;

		private float _currentDistanceToCharacter;

		private bool _killed;

		private Tween _currentTween;

		private Sequence _sequence;

		private Vector3 _guardOriginalLocalPosition;

		private Vector3 _dogOriginalLocalPosition;

		private Transform _cachedTransform;

		private MainCharacterSystem _mainCharacterSystem;

		private TutorialSystem _tutorialSystem;

		public bool IsGliderAbilityActive { get; set; }

		private CharacterMotor CharacterMotor => null;

		private CharacterStumble CharacterStumble => null;

		private float ReactionDelay => 0f;

		private bool IsInAir => false;

		private void Awake()
		{
		}

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		public void PrepareEnemies(ThemeConfig themeConfig)
		{
		}

		public void ResetWorldPosition()
		{
		}

		public void EnterRunSetup()
		{
		}

		public void ReviveReset()
		{
		}

		private void ResetGuardAndDogPosition(float distance)
		{
		}

		public void UpdateMovement()
		{
		}

		public void WorldReposition(float amount)
		{
		}

		private void HandleOnCharacterLaneChange(int laneDirection)
		{
		}

		private void HandleOnCharacterJump(CharacterMotorEvents.JumpEventData jumpEventData)
		{
		}

		private IEnumerator DoDelayedJump()
		{
			return null;
		}

		private void HandleOnCharacterDiveStarted()
		{
		}

		private IEnumerator DoDelayedDive()
		{
			return null;
		}

		private void HandleOnCharacterLand()
		{
		}

		private void HandleOnCharacterFly()
		{
		}

		private void HandleOnCharacterStumble(DeathCause cause)
		{
		}

		private void HandleOnCharacterStumbleRecovered()
		{
		}

		private void HandleOnCharacterKilled(DeathCause cause)
		{
		}

		private void HandleOnHitByMovingTrain()
		{
		}

		private void HandleOnCharacterKilledInTutorial()
		{
		}

		private void DoCatchup(float catchupTime)
		{
		}

		private void DoCatchupDecayTween()
		{
		}

		private void DoCatchupTween(float wantedDistance, float time, TweenCallback onDoneDelegate = null)
		{
		}

		private void DoFinalCatchupTween(float duration)
		{
		}

		private void FinishCatchupDecay()
		{
		}

		private void KillTweens()
		{
		}

		private void HandleThemeLoadedSuccess(ThemeConfig config)
		{
		}
	}
}
