using System;
using System.Collections;
using System.Runtime.CompilerServices;
using SYBO.Common;
using SYBO.RunnerCore.Character;
using SYBO.RunnerCore.Entities;
using SYBO.Subway.Meta;
using UnityEngine;

namespace SYBO.Subway
{
	public class CharacterGraphicsController : BaseCharacterDisplay, ICharacterAnimationEventListener
	{
		[SerializeField]
		private CharacterGraphics _modelGraphics;

		[SerializeField]
		private MainCharacterSystem _mainCharacterSystem;

		[SerializeField]
		private CharacterMotorEvents _events;

		[SerializeField]
		private CharacterMotor _motor;

		[SerializeField]
		private CharacterStumble _stumble;

		[SerializeField]
		private ActivePowerups _activePowerups;

		[SerializeField]
		private EventChannel _reviveEventChannel;

		[SerializeField]
		private EventChannel _headstartIncreasedEventChannel;

		[SerializeField]
		private BoolVariable _isInPlayState;

		[SerializeField]
		private CharacterAnimationConfig _animationConfig;

		[SerializeField]
		private CharacterPropsController _propsController;

		[SerializeField]
		private CharacterEffectsController _effectsController;

		[SerializeField]
		private EntityTypeReference _entityTypes;

		[SerializeField]
		private Transform _eyeFocusPoint;

		[SerializeField]
		private float _grindEffectSpeedThreshold;

		[SerializeField]
		private float _movingTrainHitCameraDistance;

		[SerializeField]
		private float _movingTrainHitMoveTime;

		[SerializeField]
		private EventChannel _scoreBoosterEvent;

		[SerializeField]
		private EventChannel _scoreBoosterMaxedEvent;

		[SerializeField]
		private CharacterAnimationEventType _rollFinishedAnimationEvent;

		private ICharacterOutfitConfig _currentOutfitConfig;

		private Animator _animator;

		private Animator _animatorWhenDisabled;

		private RuntimeAnimatorController _defaultAnimatorController;

		private ConstrainedAnimationSelector[] _animationSelectors;

		private SmoothLayerWeightSetter _layerWeightSetter;

		private Coroutine _delayedGuardCatch;

		private Coroutine _notifyLoadedRoutine;

		private Hoverboard _mainHoverboard;

		private Hoverboard _randomHoverboard;

		private bool _restartDefaultHoverboard;

		[CompilerGenerated]
		private Action<bool> m_OnLoadingDone;

		public bool IsRolling { get; private set; }

		public bool MagnetActive { get; private set; }

		public bool SuperSneakersActive { get; private set; }

		public bool PogostickActive { get; private set; }

		public bool JetpackActive { get; private set; }

		public bool HoverboardActive { get; private set; }

		public Hoverboard CurrentHoverboard { get; private set; }

		public CharacterGraphics ModelGraphics => null;

		public CharacterEffectsController EffectsController => null;

		public CharacterPropsController PropsController => null;

		public bool StopLaneChangingAnimation { get; set; }

		public event Action<bool> OnLoadingDone
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		private void Awake()
		{
		}

		public void ReloadCharacter()
		{
		}

		private void HandleSelectedCharacterChanged(CharacterOutfitIdentifier characterOutfitIdentifier)
		{
		}

		protected override void OnAssetsLoaded(OutfitBaseConfig[] outfits)
		{
		}

		private IEnumerator WaitAndNotifyLoaded()
		{
			return null;
		}

		protected override void OnAssetsFailed()
		{
		}

		public void AssignCharacterOutfit(ICharacterOutfitConfig outfit)
		{
		}

		public void SetTheme(ThemeConfig themeConfig)
		{
		}

		public void PrepareForRun(Hoverboard selectedHoverboard)
		{
		}

		private void PrepareAnimator()
		{
		}

		public void ReparentGraphics()
		{
		}

		public void CleanupCharacterGraphics()
		{
		}

		public void DisableGraphics()
		{
		}

		public void EnableGraphics()
		{
		}

		public void OnReset()
		{
		}

		private void ResetAnimator()
		{
		}

		public void OnEventTriggered(CharacterAnimationEventType eventType)
		{
		}

		public float OnStartRunTransition()
		{
			return 0f;
		}

		private void OnLaneChanged(int laneDirection)
		{
		}

		private void OnJump(CharacterMotorEvents.JumpEventData jumpEventData)
		{
		}

		private void OnDoubleJump()
		{
		}

		private void OnFallStarted()
		{
		}

		private void OnLand()
		{
		}

		private void OnDive()
		{
		}

		private void OnRoll()
		{
		}

		public void HandleRollingEnded()
		{
		}

		private void OnStumble(DeathCause cause)
		{
		}

		private void ShowStumbleEffect(StumbleData stumbleData)
		{
		}

		private void SetStumbleParameters(StumbleData stumbleData)
		{
		}

		private void OnStumbleRecovered()
		{
		}

		private void OnRevive()
		{
		}

		private void OnHeadstartIncreased()
		{
		}

		private void OnDeath(DeathCause cause)
		{
		}

		private void OnDieByStumble()
		{
		}

		private void OnHitByMovingTrain()
		{
		}

		private void SetGrind(bool showGrind)
		{
		}

		private void PlayGuardCatch(DeathAnimationSet animationSet)
		{
		}

		private IEnumerator GuardCatchRoutine(float delay)
		{
			return null;
		}

		private void InterruptGuardCatchAnimation()
		{
		}

		public bool LandedOnTrain()
		{
			return false;
		}

		public bool LandedOnGround()
		{
			return false;
		}

		public void ShowFakeTutorialDeath(DeathCause cause, float fakeReviveDelay)
		{
		}

		private IEnumerator SetForceRunDelayed(float delay)
		{
			return null;
		}

		private void SetMagnetState(bool hasMagnet)
		{
		}

		private void SetSuperSneakersState(bool hasSneakers)
		{
		}

		private void ShowSuperSneakersAnimation()
		{
		}

		private void HideSuperSneakersAnimation()
		{
		}

		private void SetPogostickState(bool hasPogostick)
		{
		}

		private void SetJetpackState(bool hasJetpack)
		{
		}

		private void HandleSelectedBoardChanged(AvailableBoard hoverboard)
		{
		}

		private void HandleBoardUpgradeStateChanged(AvailableBoard hoverboard)
		{
		}

		private void HandleBoardSpawned()
		{
		}

		public void ShowRandomHoverboard(Hoverboard hoverboard, HoverboardLoader loader)
		{
		}

		private void SetHoverboardState(bool newState, Hoverboard hoverboard, bool randomBoard = false)
		{
		}

		private bool IsRandomBoardActive()
		{
			return false;
		}

		private bool IsDefaultBoardActive()
		{
			return false;
		}

		private void ActivateHoverboard(Hoverboard board, bool randomBoard)
		{
		}

		private void DeactivateHoverboard()
		{
		}

		private void ShowHoverboard(Hoverboard hoverboard, bool randomBoard = false)
		{
		}

		private void HideHoverboard()
		{
		}

		private void HideLandEffects()
		{
		}

		private void SetRunSpeed(float speed)
		{
		}

		private void HandleMagnetEnabled()
		{
		}

		private void HandleMagnetDisabled()
		{
		}

		private void HandlePogostickEnabled()
		{
		}

		private void HandlePogostickDisabled()
		{
		}

		private void HandleOnFlightStarted()
		{
		}

		private void HandleOnFlightFinished()
		{
		}

		private void HandleSneakersEnabled()
		{
		}

		private void HandleSneakersDisabled()
		{
		}

		private void HandleHoverboardEnabled()
		{
		}

		private void HandleHoverboardDisabled()
		{
		}

		private void HandleScoreBoosterActivated()
		{
		}

		private void HandleOnWorldReset(float amount)
		{
		}

		private void HandleThemeLoadSuccess(ThemeConfig theme)
		{
		}

		private void OnDestroy()
		{
		}
	}
}
