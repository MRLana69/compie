using System;
using System.Collections;
using System.Collections.Generic;
using SYBO.Common;
using SYBO.Subway.Cameras;
using SYBO.Subway.Routes;
using UnityEngine;

namespace SYBO.Subway.Characters
{
	public class CharacterRendering : MonoBehaviour
	{
		public class Animations
		{
			public List<string> TOP_MENU;

			public List<string> INTRO_RUN;

			public List<string> RUN;

			public List<string> LAND;

			public List<string> BIG_LAND;

			public List<string> SMALL_LAND;

			public List<string> JUMP;

			public List<string> SMALL_JUMP;

			public List<string> TUCK;

			public List<string> HANGTIME;

			public List<string> DOUBLEJUMP;

			public List<string> DOUBLEHANGTIME;

			public List<string> ROLL;

			public List<string> DODGE_LEFT;

			public List<string> DODGE_RIGHT;

			public List<string> TURBO_HEADSTART1;

			public List<string> TURBO_HEADSTART2;

			public List<string> STARTGRIND;

			public List<string> GRIND;

			public List<string> GET_ON_BOARD;

			public List<string> HIT_MID;

			public List<string> HIT_UPPER;

			public List<string> HIT_LOWER;

			public List<string> HIT_MOVING;

			public List<string> STUMBLE;

			public List<string> STUMBLEDEATH;

			public List<string> STUMBLE_MIX;

			public List<string> STUMBLE_LEFT_SIDE;

			public List<string> STUMBLE_RIGHT_SIDE;

			public List<string> STUMBLE_LEFT_CORNER;

			public List<string> STUMBLE_RIGHT_CORNER;

			public List<string> HOLDMAGNET;

			public List<string> WALLRIDELEFT;

			public List<string> WALLRIDELEFTEXIT;

			public List<string> WALLRIDERIGHT;

			public List<string> WALLRIDERIGHTEXIT;

			public List<string> WALLGRINDLEFT;

			public List<string> WALLGRINDLEFTEXIT;

			public List<string> WALLGRINDRIGHT;

			public List<string> WALLGRINDRIGHTEXIT;

			public List<string> ROUTE_CELEBRATE;

			public List<string> BIG_AIR_TRICK;

			public List<string> ROUTE_ENTER;

			public List<string> ROUTE_EXIT;

			public string DEFAULT_HOVERBOARD_ANIMATION;

			private List<string> _animationNamesFiltered;

			private List<string> _animationNamesExcluded;

			public string TopMenu => null;

			public string IntroRun => null;

			public string Run => null;

			public string Land => null;

			public string BigLand => null;

			public string SmallLand => null;

			public string Jump => null;

			public string SmallJump => null;

			public string Tuck => null;

			public string Hangtime => null;

			public string DoubleJump => null;

			public string DoubleHangtime => null;

			public string TurboHeadstart1 => null;

			public string TurboHeadstart2 => null;

			public List<string> HoverboardJump => null;

			public string Roll => null;

			public string DodgeLeft => null;

			public string DodgeRight => null;

			public string StartGrind => null;

			public string GetOnBoard => null;

			public string HitMid => null;

			public string HitUpper => null;

			public string HitLower => null;

			public string HitMoving => null;

			public string Stumble => null;

			public string StumbleDeath => null;

			public string StumbleMix => null;

			public string StumbleLeftSide => null;

			public string StumbleRightSide => null;

			public string StumbleLeftCorner => null;

			public string StumbleRightCorner => null;

			public string WallRideLeft => null;

			public string WallRideLeftExit => null;

			public string WallRideRight => null;

			public string WallRideRightExit => null;

			public string WallGrindLeft => null;

			public string WallGrindLeftExit => null;

			public string WallGrindRight => null;

			public string WallGrindRightExit => null;

			public string RouteCelebrate => null;

			public string BigAirTrick => null;

			public string RouteEnter => null;

			public string RouteExit => null;

			public string Grind(string lastAnimationName)
			{
				return null;
			}

			private string GetRandomAnimationName(List<string> animationsNames)
			{
				return null;
			}

			private string GetRandomAnimationNameExcluding(List<string> animationNames, string excludeAnimationName)
			{
				return null;
			}

			private string GetRandomAnimationNameExcluding(List<string> animationNames, IEnumerable<string> excludeAnimationNames)
			{
				return null;
			}

			private List<string> GetRandomHoverJumps(List<string> hoverboardJump, List<string> hoverboardHangtime)
			{
				return null;
			}
		}

		public interface ICustomAnimationClipList
		{
			void Initialize(Animations animations, CharacterRendering characterRendering);
		}

		[Serializable]
		public class AnimationClipLists
		{
			public AnimationClip[] topMenu;

			public AnimationClip[] introRun;

			public AnimationClip[] run;

			public AnimationClip[] jump;

			public AnimationClip[] hangtime;

			public AnimationClip[] doubleJump;

			public AnimationClip[] doubleHangtime;

			public AnimationClip[] landing;

			public AnimationClip[] dodgeLeft;

			public AnimationClip[] dodgeRight;

			public AnimationClip[] roll;

			public AnimationClip[] hitMid;

			public AnimationClip[] hitUpper;

			public AnimationClip[] hitLower;

			public AnimationClip[] hitMoving;

			public AnimationClip[] stumble;

			public AnimationClip[] stumbleMix;

			public AnimationClip[] stumbleDeath;

			public AnimationClip[] stumbleLeftSide;

			public AnimationClip[] stumbleRightSide;

			public AnimationClip[] stumbleLeftCorner;

			public AnimationClip[] stumbleRightCorner;

			public AnimationClip[] holdMagnet;
		}

		[Serializable]
		public class JetpackClips
		{
			public AnimationClip[] run;

			public AnimationClip[] dodgeLeft;

			public AnimationClip[] dodgeRight;

			public AnimationClip[] turboHeadstart1;

			public AnimationClip[] turboHeadstart2;
		}

		[Serializable]
		public class PogostickClips
		{
			public AnimationClip[] run;

			public AnimationClip[] hangtime;

			public AnimationClip[] dodgeLeft;

			public AnimationClip[] dodgeRight;
		}

		[Serializable]
		public class SuperSneaksClips
		{
			public AnimationClip[] run;
		}

		private const int GrindIndexCornerGrindLeft = 0;

		private const int GrindIndexOnRail = 1;

		private const int GrindIndexCornerGrindRight = 2;

		private const float FaceLengthJumpAnimation = 0.15f;

		private const float FadeLengthJumpAnimationAfterTuck = 1f;

		private const float CameraShakeAmountForTurboHeadstart = 20f;

		[SerializeField]
		private AnimationClipLists defaultAnimations;

		[SerializeField]
		private JetpackClips jetpackAnimations;

		[SerializeField]
		private SuperSneaksClips SuperSneaksAnimations;

		[SerializeField]
		private PogostickClips pogostickClips;

		[SerializeField]
		private GameObject teleboardWarpPrefab;

		[SerializeField]
		private Material teleboardFXMaterial;

		[SerializeField]
		private AnimationCurve jetpackParticleOffsetCurve;

		[SerializeField]
		private GameObject characterModelPrefab;

		[SerializeField]
		private GameObject characterRenderingEffectsPrefab;

		public Animations animations;

		private CharacterModel _characterModel;

		private static CharacterRendering _instance;

		private Game _game;

		private Character _character;

		private Hoverboard _hoverboard;

		private SuperSneakers _superSneakers;

		private FollowingGuard _followingGuard;

		private CharacterController _characterController;

		private MeshRenderer _shadowMeshRenderer;

		private CharacterRenderingEffects _characterRenderingEffects;

		private Revive _revive;

		private SafeAnimation _characterSafeAnimation;

		private SafeAnimation _hoverboardSafeAnimation;

		private bool _initialized;

		private HoverboardRendering _defaultHoverboardRendering;

		private HoverboardRendering.AbilityAnimationList _defaultHoverboardAnimationList;

		private GameObject _teleboardWarpGameObject;

		private Renderer _telewarpRenderer;

		private AnimationState _teleboardAnimation;

		private Vector3 _teleboardWarpPosition;

		private CharacterCamera _characterCamera;

		private HoverboardRendering _hoverboardRendering;

		private List<AnimationClip> _addedAnimClipsNames;

		private HoverboardBundle _cachedHoverboardBundle;

		private Hoverboard.BoardAbility[] _currentBoardAbilities;

		private Vector3 _initRot;

		private Vector3 _initScale;

		private ParticleSystem[] _killParticleSystem;

		private AnimationState _caughtAnimationState;

		private Material _cachedModelMaterial;

		private Material[] _cachedHeadMaterials;

		private Material _cachedCustomizationMaterial;

		private Material _cachedHoverboardMaterial;

		private Material _cachedSupersneakersMaterial;

		private Material _cachedDoubleJumperMaterial;

		private Material[] _cachedCustomHoverboardModelMaterials;

		private Transform _extraTeleportFX;

		private bool _isTeleportFxActive;

		private bool _isCachedCustomizationState;

		private bool _isDoublejump;

		private bool _isRolling;

		private bool _isDeath;

		private static float _DEFAULT_SPEED_RUN_ANIMATION;

		private RouteManager _routeManager;

		private string _lastGrindAnimation;

		public Action OnExtraTeleboardEffectEnd;

		public Action OnResetCharacterTeleportFX;

		private string jumpAnimation;

		private string hangtimeAnimation;

		private bool _queuedHangtime;

		public CharacterModel CharacterModel => null;

		public Animation CharacterAnimation => null;

		public static CharacterRendering Instance => null;

		public SafeAnimation CharacterSafeAnimation => null;

		public SafeAnimation HoverboardSafeAnimation => null;

		public void Initialize()
		{
		}

		protected void Awake()
		{
		}

		protected void OnDestroy()
		{
		}

		public CharacterModel RecreateCharacterModel()
		{
			return null;
		}

		private void DebugLog(string message)
		{
		}

		private void InitializeCharacterModel()
		{
		}

		private void InitializeCharacterRenderingEffects()
		{
		}

		private void InitializeAnimations()
		{
		}

		public List<string> InitializeClips(AnimationClip[] clips, IEnumerable<string> excludedAnimationNames = null)
		{
			return null;
		}

		private string GetHoverboardAnimationName(string animationName)
		{
			return null;
		}

		private bool HasHoverboardAnimation(string animationToCheck)
		{
			return false;
		}

		private void OnIntroRun()
		{
		}

		public void OnRun()
		{
		}

		private void OnChangeTrack(Character.OnChangeTrackDirection direction)
		{
		}

		private void OnStumble(Character.StumbleType stumbleType, Character.StumbleHorizontalHit horizontalHit, Character.StumbleVerticalHit verticalHit, string colliderName, bool safeStumble)
		{
		}

		private void Game_OnEndStumbleDeathSequence()
		{
		}

		private void OnChangeIsGrounded(bool isGrounded)
		{
		}

		private void OnRoll()
		{
		}

		private IEnumerator OnRollPlayAnimation()
		{
			return null;
		}

		private void ToggleDust(bool active)
		{
		}

		private void EndRollAnimation()
		{
		}

		private void OverrideRollTransition()
		{
		}

		private void OnHitByTrain()
		{
		}

		private void OnJump()
		{
		}

		private void OnJump(float jumpHeight, bool willPlaySound)
		{
		}

		private void OnJump(int intensity)
		{
		}

		private void OnDoubleJump()
		{
		}

		private void OnRevive()
		{
		}

		public void Character_OnHangtime()
		{
		}

		private void Character_OnHangtime_AfterAlternateRoute()
		{
		}

		private void OnDoubleHangtime()
		{
		}

		private void OnLanding(Character character)
		{
		}

		private void StartGrind(int side)
		{
		}

		public void EndGrind()
		{
		}

		private void OnGrindExit(int side)
		{
		}

		private void StartWallRide(int side)
		{
		}

		private void StopWallRide(int side)
		{
		}

		private void OnTutorialMoveBackToCheckPoint(float duration)
		{
		}

		private void OnTutorialStartFromCheckPoint()
		{
		}

		private void OnCatchPlayer(string currentCharacterCaught, float catchUpTime, float waitTimeBeforeScreen)
		{
		}

		private IEnumerator CatchPlayerAnimStarter(AnimationState caught, float delay)
		{
			return null;
		}

		private void OnStageMenuSequence()
		{
		}

		internal void OnSwitchToRunningAfterAlternateRoute()
		{
		}

		public void OnSwitchToRunning()
		{
		}

		private void OnSwitchToHoverboard(HoverboardBundle hoverBoardBundle, Hoverboard.BoardAbility[] abilities)
		{
		}

		private void ToggleCustomHoverboard(HoverboardBundle newHoverboardBundle, Hoverboard.BoardAbility[] abilities)
		{
		}

		private void OnSwitchToJetpack()
		{
		}

		private void JetpackOnFlyAheadStart()
		{
		}

		private void JetpackOnFlyAheadUpdate(float ratio)
		{
		}

		private void JetpackOnStop()
		{
		}

		private void HandleOnTurboHeadstart(int version)
		{
		}

		private void ResetJetpackTrusters()
		{
		}

		private void HandleOnScorebooster(int tier)
		{
		}

		private void HandleOnExtraTeleboardEffectEnd()
		{
		}

		private void PogostickOnStart()
		{
		}

		private void PogostickOnHangtime()
		{
		}

		private void PogostickOnStop()
		{
		}

		private void IsInGame_OnChange(bool isInGame)
		{
		}

		private void OnSwitchToSuperSneakers()
		{
		}

		private void SuperSneakersOnStop()
		{
		}

		private void SwitchToAlternateRoute(AlternateRoute route)
		{
		}

		private void SwitchFromAlternateRoute(bool isExitingFromAir)
		{
		}

		private IEnumerator RouteCelebrate_Coroutine()
		{
			return null;
		}

		private void SetPieceTransitionTriggerState_OnHangtime()
		{
		}

		private void SetPieceTransitionTriggerState_OnEnd()
		{
		}

		private void HandleOnTeleboardStart(float duration, Vector3 offset, float gameSpeed)
		{
		}

		private IEnumerator TeleboardStartScale(float duration, float gameSpeed)
		{
			return null;
		}

		public void HandleOnTeleboardEnd(float duration, float gameSpeed)
		{
		}

		private IEnumerator TeleboardEndScale(float duration)
		{
			return null;
		}

		private void ResetCharacterTeleportFX()
		{
		}

		private void OnApplicationPause(bool isApplicationPaused)
		{
		}

		public void ResetTeleportFx()
		{
		}

		private void Character_OnEnterRoute()
		{
		}

		private void Character_OnEnterRouteEnd()
		{
		}

		private void Character_OnExitRoute()
		{
		}

		private void RouteManager_OnRouteCreated(object sender, RouteManager.RouteCreatedEventArgs args)
		{
		}

		private void AlternateRoute_OnCharacterEntryStarted(object sender, Route.CharacterEntryStartedEventArgs args)
		{
		}

		private void AlternateRoute_OnCharacterEntrySkipped(object sender, Route.CharacterEntrySkippedEventArgs args)
		{
		}

		private void AlternateRoute_OnCharacterExited(object sender, Route.CharacterExitedEventArgs args)
		{
		}

		private void OnRouteDone(bool isRouteDestructing)
		{
		}

		private void AlternateRoute_OnDestructing(object sender, EventArgs args)
		{
		}
	}
}
