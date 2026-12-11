using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SYBO.Common;
using SYBO.Subway.Cameras;
using SYBO.Subway.Level;
using SYBO.Subway.Routes;
using UnityEngine;

namespace SYBO.Subway.Characters
{
	public class Character : MonoBehaviour
	{
		public enum StumbleState
		{
			Standard = 0,
			Safe = 1,
			None = 2
		}

		public enum RunPositions
		{
			ground = 0,
			station = 1,
			train = 2,
			movingTrain = 3,
			air = 4
		}

		public enum StumbleHorizontalHit
		{
			Left = 0,
			LeftCorner = 1,
			Center = 2,
			RightCorner = 3,
			Right = 4
		}

		public enum StumbleVerticalHit
		{
			Upper = 0,
			Middle = 1,
			Lower = 2
		}

		public enum StumbleType
		{
			Normal = 0,
			Bush = 1,
			Side = 2
		}

		public delegate void OnStumbleDelegate(StumbleType stumbleType, StumbleHorizontalHit horizontalHit, StumbleVerticalHit verticalHit, string colliderName, bool safeStumble);

		public enum DeathCause
		{
			None = 0,
			RepeatedStumble = 1,
			CriticalHit = 2,
			KillSwitch = 3
		}

		public enum ObstacleType
		{
			None = 0,
			Sides = 1,
			MinorObstacle = 2,
			Train = 3,
			MovingTrain = 4,
			TrainRamp = 5,
			BarrierStandard = 6,
			BarrierJump = 7,
			BarrierJumpHigh = 8,
			BarrierRoll = 9,
			Pillar = 10,
			Gates = 11,
			StationPlatform = 12,
			Blocker = 13,
			Environment = 14
		}

		public enum ObstaclePassType
		{
			None = 0,
			Roll = 1,
			Jump = 2,
			JumpHigh = 3
		}

		public enum CriticalHitType
		{
			Train = 0,
			Barrier = 1,
			MovingTrain = 2,
			None = 3
		}

		public delegate void OnCriticalHitDelegate(CriticalHitType type);

		public delegate void OnReviveDelegate();

		public delegate void OnJumpDelegate(float jumpHeight, bool willPlaySound);

		public delegate void OnDoubleJumpDelegate();

		public delegate void OnJumpIfHitByTrainDelegate();

		public delegate void OnHangtimeDelegate();

		public delegate void OnRollDelegate();

		public delegate void OnRollGuardDelegate();

		public delegate void OnHitByTrainDelegate();

		public enum OnChangeTrackDirection
		{
			Left = 0,
			Right = 1
		}

		public delegate void OnChangeTrackDelegate(OnChangeTrackDirection direction);

		public delegate void OnTutorialMoveBackToCheckPointDelegate(float duration);

		public delegate void OnTutorialStartFromCheckPointDelegate();

		public delegate void OnPassedObstacleDelegate(ObstaclePassType type);

		public delegate void OnJumpOverTrainDelegate();

		public delegate void OnTeleboardStartDelegate(float duration, Vector3 offset, float gameSpeed);

		public delegate void OnGliderEndDelegate();

		public delegate void OnResetTeleportFXDelegate();

		private struct SuperSneakersJump
		{
			public float StartGamePositionZ;

			public float Length;

			public float EndGamePositionZ;

			public float StartGamePositionY;
		}

		private enum ImpactX
		{
			Left = 0,
			Middle = 1,
			Right = 2
		}

		private enum ImpactY
		{
			Upper = 0,
			Middle = 1,
			Lower = 2
		}

		private enum ImpactZ
		{
			Before = 0,
			Middle = 1,
			After = 2
		}

		private static Character _instance;

		private const float _HEIGHT_CONSIDERED_IS_ABOVE_ROUTES_GROUND = 20f;

		public const int InitialTrackIndex = 1;

		[SerializeField]
		private float _glideTime;

		[SerializeField]
		private AnimationCurve _glideVerticalSpeed;

		[HideInInspector]
		public CapsuleCollider CharacterTrigger;

		public CollisionNotifier CharacterTriggerNotifier;

		public CollisionNotifier CoinMagnetCollider;

		public CollisionNotifier CoinMagnetLongCollider;

		public ParticleSystem HoverboardCrashParticleSystem;

		public ParticleSystem MysteryPowerupParticleSystem;

		public ParticleSystem TurboHeadstartParticleSystem;

		public float ColliderTrackWidth;

		[OptionalField]
		public CharacterPickupParticles CharacterPickupParticleSystem;

		[HideInInspector]
		public bool ImmuneToCriticalHit;

		[HideInInspector]
		public float LastGroundedY;

		[HideInInspector]
		public float SubwayMaxY;

		[HideInInspector]
		public bool StopColliding;

		[HideInInspector]
		public float JumpHeight;

		[HideInInspector]
		public float x;

		[SerializeField]
		private ReviveFX _reviveFX;

		private bool _killSwitchEnabled;

		public AnimationCurve superSneakersJumpCurve;

		public float hitPoistionDistance;

		public float superSneakersJumpApexRatio;

		public float gliderGravity;

		public float gravity;

		public float jumpHeightNormal;

		public float jumpHeightSuperSneakers;

		public float verticalFallSpeedLimit;

		public float stumbleCornerTolerance;

		public float stumbleDecayTime;

		public bool inAirJump;

		public Variable<bool> IsGrounded;

		public float verticalSpeed;

		public float SetPieceForgivingJumpTime;

		public float SetPieceForgivingJumpHeight;

		public bool SetPieceForcedForgivingJump;

		public Action OnSetPieceForgivingJump;

		public const float TRACK_SWITCH_SPEED_CONSTANT_DEFAULT = 30f;

		public const float TRACK_SWITCH_SPEED_CONSTANT_TELEBORD = 20f;

		private const float RampingDistance = 50f;

		private bool _isStumbling;

		private bool _isFalling;

		private bool __isJumping;

		private bool _isRolling;

		private bool _isTucked;

		private bool _isInsideSubway;

		[HideInInspector]
		private int __trackIndex;

		private float _offsetFromFloorY;

		private int __trackIndexPrevious;

		private bool _isJumpingHigher;

		private bool _isTeleboard;

		private bool _isDoubleJumping;

		private bool _isGliderboard;

		private bool _isVTol;

		private CharacterController _characterController;

		private CharacterModel _characterModel;

		private CharacterCamera _characterCamera;

		private CharacterRendering _characterRendering;

		private Hoverboard _hoverboard;

		private LongMagnet _longMagnet;

		private SuperSneakers _superSneakers;

		private Transform _characterRoot;

		private VariableBool _squeezeCollider;

		private float _characterAngle;

		private Queue<Collider> GrindedTrains;

		private int GrindedTrainsBufferSize;

		private Vector3 _gamePosition;

		private Vector3 _transformPosition;

		private Vector3 __previousFixedUpdateTransformPosition;

		private Vector3 __previousPreviousFixedUpdateTransformPosition;

		private StumbleState _stumbleState;

		public DeathCause LastDeathCause;

		private ObstacleType _lastObstacleType;

		public Action<bool> OnRouteDone;

		public Action<bool> OnToggleDust;

		public Action OnEnterRoute;

		public Action OnEnterRouteEnd;

		public Action OnExitRoute;

		private bool __isInLipFlight;

		private float _lastGamePositionZ;

		private int _killSwitchUpdates;

		private Sound _currentlyPlayingGrindSound;

		private Vector3 _characterControllerCenter;

		private float _characterControllerHeight;

		private float _characterControllerSkinWidth;

		private Vector3 _characterColliderCenter;

		private float _characterColliderHeight;

		private int _trackMovement;

		private int _trackMovementNext;

		private int _ignoredMovement;

		private float _characterRotation;

		private int _trackIndexTarget;

		private float _trackIndexPosition;

		private bool _willSecondJump;

		private Game _game;

		private FollowingGuard _followingGuard;

		private RouteManager _routeManager;

		private float _originaljumpHeightSuperSneakers;

		private float _glideTimeLeft;

		private bool _vTolEnded;

		private bool _jumpUpperCollision;

		private float _jumpUpperCollisionColliderMinY;

		private bool _jumpUpperCollisionEvaded;

		private bool _movedSinceLastFixedUpdate;

		private Vector3 _posFixedUpdateLast;

		private Vector3 _posFixedUpdatePrevious;

		private HashSet<Collider> subwayColliders;

		private SuperSneakersJump? _superSneakersJump;

		private string _lastHitTag;

		private bool _startedJumpFromGround;

		private float _trainJumpSampleGamePositionZ;

		private float _trainJumpSampleLength;

		private bool _trainJump;

		private float _verticalSpeed_jumpTolerance;

		private Layers _layers;

		private ObstaclePassType _lastObstaclePassType;

		private int _lastObstaclePassTrackIndex;

		private float _lastCheckpointGamePositionZ;

		[CompilerGenerated]
		private OnStumbleDelegate m_OnStumble;

		[CompilerGenerated]
		private OnCriticalHitDelegate m_OnCriticalHit;

		[CompilerGenerated]
		private OnReviveDelegate m_OnRevive;

		[CompilerGenerated]
		private OnJumpDelegate m_OnJump;

		[CompilerGenerated]
		private OnDoubleJumpDelegate m_OnDoubleJump;

		[CompilerGenerated]
		private OnJumpIfHitByTrainDelegate m_OnJumpIfHitByTrain;

		[CompilerGenerated]
		private Action<Character> m_OnLanding;

		[CompilerGenerated]
		private OnHangtimeDelegate m_OnHangtime;

		[CompilerGenerated]
		private OnRollDelegate m_OnRoll;

		[CompilerGenerated]
		private OnRollGuardDelegate m_OnRollGuard;

		[CompilerGenerated]
		private OnHitByTrainDelegate m_OnHitByTrain;

		[CompilerGenerated]
		private OnChangeTrackDelegate m_OnChangeTrack;

		[CompilerGenerated]
		private OnTutorialMoveBackToCheckPointDelegate m_OnTutorialMoveBackToCheckPoint;

		[CompilerGenerated]
		private OnTutorialStartFromCheckPointDelegate m_OnTutorialStartFromCheckPoint;

		[CompilerGenerated]
		private OnPassedObstacleDelegate m_OnPassedObstacle;

		[CompilerGenerated]
		private OnJumpOverTrainDelegate m_OnJumpOverTrain;

		[CompilerGenerated]
		private OnTeleboardStartDelegate m_OnTeleboardStart;

		[CompilerGenerated]
		private OnGliderEndDelegate m_OnVTolEnd;

		[CompilerGenerated]
		private OnResetTeleportFXDelegate m_OnResetTeleportFX;

		public static Character Instance => null;

		public ReviveFX ReviveFX => null;

		public bool KillSwitchEnabled
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool IsStumbling
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool IsChangingTracks => false;

		public int TrackMovement
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public int TrackMovementNext
		{
			set
			{
			}
		}

		public bool IsFalling
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool IsJumping
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool TransitioningFromHeight { get; set; }

		public bool IsRolling => false;

		public bool IsTucked => false;

		public bool IsInsideSubway => false;

		public int TrackIndexCurrent
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public float OffsetFromFloorY
		{
			get
			{
				return 0f;
			}
			private set
			{
			}
		}

		public int TrackIndexPrevious
		{
			get
			{
				return 0;
			}
			private set
			{
			}
		}

		public bool IsAboveGroundOfCharacterRoute => false;

		public bool IsJumpingHigher
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool IsTeleboard
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool IsDoubleJumping
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool IsGliderboard
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool IsVTol
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public CharacterController CharacterController => null;

		public CharacterModel CharacterModel => null;

		public CharacterCamera CharacterCamera => null;

		public CharacterRendering CharacterRendering => null;

		public Hoverboard Hoverboard => null;

		public LongMagnet LongMagnet => null;

		public SuperSneakers SuperSneakers => null;

		public Transform CharacterRoot => null;

		public VariableBool SqueezeCollider => null;

		public float CharacterAngle => 0f;

		public Bounds Bounds => default;

		public StumbleState CurrentStumbleState
		{
			get
			{
				return StumbleState.Standard;
			}
			set
			{
			}
		}

		public RunPositions CurrentRunPosition { get; private set; }

		public Vector3 GamePosition => default;

		public Vector3 TransformPosition => default;

		public Vector3 PreviousFixedUpdateTransformPosition
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public Vector3 PreviousPreviousFixedUpdateTransformPosition
		{
			get
			{
				return default;
			}
			private set
			{
			}
		}

		public ObstacleType LastObstacleType => ObstacleType.None;

		public int IgnoredMovement
		{
			set
			{
			}
		}

		public int TrackIndexTarget
		{
			set
			{
			}
		}

		public float TrackIndexPosition
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float CharacterColliderLeadingZ => 0f;

		public bool IsInLipFlight
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool IsVisibleShadow
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public float LastCheckpointGamePositionZ => 0f;

		public event OnStumbleDelegate OnStumble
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

		public event OnCriticalHitDelegate OnCriticalHit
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

		public event OnReviveDelegate OnRevive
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

		public event OnJumpDelegate OnJump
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

		public event OnDoubleJumpDelegate OnDoubleJump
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

		public event OnJumpIfHitByTrainDelegate OnJumpIfHitByTrain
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

		public event Action<Character> OnLanding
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

		public event OnHangtimeDelegate OnHangtime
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

		public event OnRollDelegate OnRoll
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

		public event OnRollGuardDelegate OnRollGuard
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

		public event OnHitByTrainDelegate OnHitByTrain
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

		public event OnChangeTrackDelegate OnChangeTrack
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

		public event OnTutorialMoveBackToCheckPointDelegate OnTutorialMoveBackToCheckPoint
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

		public event OnTutorialStartFromCheckPointDelegate OnTutorialStartFromCheckPoint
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

		public event OnPassedObstacleDelegate OnPassedObstacle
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

		public event OnJumpOverTrainDelegate OnJumpOverTrain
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

		public event OnTeleboardStartDelegate OnTeleboardStart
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

		public event OnGliderEndDelegate OnVTolEnd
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

		public event OnResetTeleportFXDelegate OnResetTeleportFX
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

		public void Initialize()
		{
		}

		public void RecreateCharacterModel()
		{
		}

		protected void Awake()
		{
		}

		protected void OnDestroy()
		{
		}

		protected void FixedUpdate()
		{
		}

		protected void Update()
		{
		}

		public void SetCharacterModelLocalRotation(Quaternion rotation)
		{
		}

		public Quaternion GetCharacterModelLocalRotation()
		{
			return default;
		}

		public void ResetCharacterModelLocalRotation()
		{
		}

		public void Reset()
		{
		}

		public void InitForRun()
		{
		}

		public void Revive()
		{
		}

		private void SetLastObstacleType(ObstacleType ot)
		{
		}

		private void ClearLastObstacleType()
		{
		}

		public void SetGamePosition(Vector3 gamePosition)
		{
		}

		public void UpdateGroundTag(Character character)
		{
		}

		public void UpdateInAirRunPosition()
		{
		}

		private void LandedOnTrain(Collider trainCollider)
		{
		}

		public bool IsDescending()
		{
			return false;
		}

		public void CreateExplosionAtCharactersFeet()
		{
		}

		public TrackLane GetLaneFromIndex(int laneIndex)
		{
			return TrackLane.None;
		}

		public void ChangeTrackLeft1()
		{
		}

		public void ChangeTrackLeft2()
		{
		}

		public void ChangeTrackRight1()
		{
		}

		public void ChangeTrackRight2()
		{
		}

		public void ChangeTrackCenter()
		{
		}

		public void ChangeTrackBy(int trackDelta)
		{
		}

		private void ChangeTrackTo(int newTrackIndex)
		{
		}

		public void ChangeTrackBy(int trackDelta, float duration)
		{
		}

		public void ForceChangeTrack(int movement, float duration)
		{
		}

		public void SetLastCheckpointGamePositionZ(float gamePositionZ)
		{
		}

		public void ForceLeaveSubway()
		{
		}

		public float GetTrackX()
		{
			return 0f;
		}

		public void JumpAdvanced(float jumpHeight, bool willPlaySound = true, bool willPlayAnimation = true)
		{
		}

		private IEnumerator ToggleDustWithDelay(float delay)
		{
			return null;
		}

		public void Jump()
		{
		}

		public void CheckInAirJump()
		{
		}

		private void Teleboard(Vector3 offset)
		{
		}

		public void Roll()
		{
		}

		public void EnterRoute()
		{
		}

		public void EnterRouteEnd()
		{
		}

		public void ExitRoute()
		{
		}

		public void ApplyGravity()
		{
		}

		public void MoveWithGravity()
		{
		}

		public void MoveForward()
		{
		}

		public void CachePositions()
		{
		}

		public void EndRoll()
		{
		}

		public float CalculateJumpVerticalSpeed(float jumpHeight)
		{
			return 0f;
		}

		public float CalculateJumpVerticalSpeed()
		{
			return 0f;
		}

		public float JumpLength(float speed, float jumpHeight)
		{
			return 0f;
		}

		public void StopStumble()
		{
		}

		private IEnumerator ChangeTrackCoroutine(int move, float duration)
		{
			return null;
		}

		private ObstacleType GetObstacleTypeFromTag(Collider obstacleCollider)
		{
			return ObstacleType.None;
		}

		private ObstaclePassType GetPassTypeFromCollider(Collider obstacleCollider)
		{
			return ObstaclePassType.None;
		}

		private void OnCharacterTriggerExit(Collider collider)
		{
		}

		private void OnCharacterTriggerEnter(Collider collider)
		{
		}

		private bool EnteredColliderFromBelow(Collider collider, bool jumpUpperCollisionRepeated)
		{
			return false;
		}

		private void HitByTrainSequence()
		{
		}

		private ImpactX GetObstacleImpactX(Collider collider)
		{
			return ImpactX.Left;
		}

		private ImpactZ GetObstacleImpactZ(Collider collider)
		{
			return ImpactZ.Before;
		}

		private ImpactY GetCharacterImpactY(Collider collider)
		{
			return ImpactY.Upper;
		}

		private void ExecuteKillSwitch()
		{
		}

		private bool AllowDoubleJump()
		{
			return false;
		}

		private bool IsRunningFromTrain()
		{
			return false;
		}

		private bool IsRunningOnGround()
		{
			return false;
		}

		private void ExpandColliders()
		{
		}

		private void StartStumble(bool safeStumble = false)
		{
		}

		private IEnumerator StumbleDecay()
		{
			return null;
		}

		public void RequestStumble(StumbleType stumbleType, StumbleHorizontalHit horizontalHit, StumbleVerticalHit verticalHit, string colliderName)
		{
		}

		public void RequestSafeStumble(StumbleType stumbleType, StumbleHorizontalHit horizontalHit, StumbleVerticalHit verticalHit, string colliderName)
		{
		}

		private void HandleStumble(StumbleType stumbleType, StumbleHorizontalHit horizontalHit, StumbleVerticalHit verticalHit, string colliderName, bool safeStumble = false, bool isCriticalHit = false)
		{
		}

		private IEnumerator LaneSwitchJump(Vector3 gamePositionStart, Vector3 gamePositionEnd, float jumpHeight, float jumpsPerLaneSwitch)
		{
			return null;
		}

		private void NotifyCriticalHit()
		{
		}

		private void NotifyOnStumble(StumbleType stumbleType, StumbleHorizontalHit horizontalHit, StumbleVerticalHit verticalHit, string colliderName, bool safeStumble)
		{
		}

		private void NotifyOnCriticalHit(CriticalHitType type)
		{
		}

		private void NotifyOnJump(float jumpHeight, bool willPlaySound)
		{
		}

		private void NotifyOnDoubleJump()
		{
		}

		private void NotifyOnJumpIfHitByTrain()
		{
		}

		public void NotifyOnLanding()
		{
		}

		private void NotifyOnHangtime()
		{
		}

		private void NotifyOnRoll()
		{
		}

		private void NotifyOnHitByTrain()
		{
		}

		private void NotifyOnChangeTrack(OnChangeTrackDirection direction)
		{
		}

		public void NotifyOnTutorialMoveBackToCheckPoint(float duration)
		{
		}

		public void NotifyOnTutorialStartFromCheckPoint()
		{
		}

		private void NotifyOnJumpOverTrain()
		{
		}

		public void ToggleDust(bool active)
		{
		}

		private void RaiseOnToggleDust(bool active)
		{
		}

		public void RaiseOnEnterRoute()
		{
		}

		public void RaiseOnEnterRouteEnd()
		{
		}

		private void RaiseExitRoute()
		{
		}

		private void IsGrounded_OnChange(bool value)
		{
		}

		private void RouteManager_OnRouteCreated(object sender, RouteManager.RouteCreatedEventArgs args)
		{
		}

		private void SubscribeToAlternateRoute(AlternateRoute alternateRoute)
		{
		}

		private void AlternateRoute_OnCharacterEntryStarted(object sender, EventArgs args)
		{
		}

		private void AlternateRoute_OnDestructing(object sender, EventArgs args)
		{
		}

		private void AlternateRoute_OnCharacterEntered(object sender, EventArgs args)
		{
		}

		private void AlternateRoute_OnCharacterEntrySkipped(object sender, Route.CharacterEntrySkippedEventArgs args)
		{
		}

		private IEnumerator ResetAfterRouteDelayed(bool isRouteDestructing)
		{
			return null;
		}

		public void ResetAfterRoute(bool isRouteDestructing)
		{
		}
	}
}
