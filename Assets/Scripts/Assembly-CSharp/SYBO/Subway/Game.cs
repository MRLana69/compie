using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SYBO.Common.Utilities;
using SYBO.Subway.Cameras;
using SYBO.Subway.Characters;
using SYBO.Subway.Inputs;
using SYBO.Subway.Pickups;
using UnityEngine;

namespace SYBO.Subway
{
	public class Game : MonoBehaviour
	{
		public enum SpeedBoostType
		{
			Normal = 0,
			High = 1
		}

		[Serializable]
		public class SwipeInfo
		{
			public float distanceMin;

			public float doubleTapDuration;
		}

		[Serializable]
		public class SpeedInfo
		{
			public float min;

			public float max;

			public float rampUpDuration;
		}

		public const float Z_OFFSET_BACKGROUND_TO_CHARACTER_CAMERA = 900f;

		private static CharacterController _characterController;

		public const float DISTANCE_PER_METER = 8f;

		public static float GAME_DEFAULT_GAME_SPEED;

		public static bool HasLoaded;

		[SerializeField]
		private float highSpeedFOVIncrease;

		[SerializeField]
		private SpeedInfo hotrodSpeedInfo;

		[SerializeField]
		private GameObject characterModelPreviewFactoryPrefab;

		[SerializeField]
		private GameObject hoverboardFactoryPrefab;

		[SerializeField]
		private SpeedInfo highSpeedInfo;

		[SerializeField]
		private float _speedChangeTransitionTime;

		[SerializeField]
		private float speedFOVIncrease;

		[HideInInspector]
		public bool isDead;

		public bool ingameTouchDetection;

		public bool canRevive;

		private float __currentSpeed;

		private float __currentLevelSpeed;

		private bool _isLockedGameSpeed;

		public float SpeedAtLastObstacleHit;

		public SwipeInfo swipe;

		public SpeedInfo speed;

		private float _elapsedGameDuration;

		public Variable<bool> IsInGame;

		public Variable<bool> IsInTopMenu;

		public AudioClipInfo DieSound;

		public bool awakeDone;

		public DateTime gameStartTime;

		[HideInInspector]
		public string startCharacterName;

		[HideInInspector]
		public int startCharacterTheme;

		public int pogoLevel;

		public int pogoJumpsLeft;

		[OptionalField]
		private Character _character;

		[HideInInspector]
		private CharacterModifierCollection _modifiers;

		private SpeedInfo _selectedBoardSpeedInfo;

		private SpeedInfo _currentSpeedInfo;

		private SpeedInfo _originalSpeed;

		private IEnumerator _stumbleDeathSequenceRoutine;

		private Swipe _currentSwipe;

		private CharacterRendering _characterRendering;

		private CharacterCamera _characterCamera;

		private FollowingGuard _followingGuard;

		private GameObject[] _menuFactories;

		private GameStats _gameStats;

		private Camera _mainCamera;

		private bool _hasStartedFirstRun;

		private float _elapsedRunDuration;

		private float _offsetGameStartTime;

		private List<Action<float>> _speedChangeHandlers;

		private bool _isPaused;

		private PickupManagerController _pickupManagerController;

		private SyboRandom _randomGenerator;

		private static Game instance;

		private bool _isPausedPowerups;

		private IEnumerator _debugRepeatedlySwipeLeftRightCoroutine;

		private bool _isInStumbleDeathSequence;

		[CompilerGenerated]
		private static Action m_OnGameAwake;

		[CompilerGenerated]
		private static Action m_OnGameStarted;

		[CompilerGenerated]
		private static Action<bool, bool, bool, bool> m_OnRunStarted;

		[CompilerGenerated]
		private static Action m_OnGameRevived;

		[CompilerGenerated]
		private static Action<bool> m_OnPlayerDied;

		[CompilerGenerated]
		private static Action<bool> m_OnRunEnded;

		[CompilerGenerated]
		private static Action m_OnGameReviveOffer;

		[CompilerGenerated]
		private static Action m_OnGameEnded;

		[CompilerGenerated]
		private static Action m_OnMenuScreenShown;

		[CompilerGenerated]
		private static Action m_OnGameDestroyed;

		[CompilerGenerated]
		private static EventHandler<CharacterModifierCollectionChangedEventArgs> m_OnCharacterModifierCollectionChanged;

		[CompilerGenerated]
		private Action<int> m_OnTurboHeadstartInput;

		[CompilerGenerated]
		private Action m_OnEndStumbleDeathSequence;

		[CompilerGenerated]
		private Action<bool> m_OnPauseChange;

		[CompilerGenerated]
		private Action m_OnStageMenuSequence;

		[CompilerGenerated]
		private Action m_OnIntroRun;

		[CompilerGenerated]
		private Action m_OnCharacterModelRecreated;

		public static CharacterController Charactercontroller => null;

		public float HighSpeedFOVIncrease => 0f;

		public float SpeedFOVIncrease => 0f;

		public bool IsRunningOnTutorialTrack { get; set; }

		public bool IsFirstRun { get; set; }

		public float CurrentSpeed => 0f;

		public float CurrentLevelSpeed => 0f;

		public bool IsLockedGameSpeed
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public float ElapsedGameDuration => 0f;

		public bool isReadyForSlideinPowerups { get; set; }

		public Character Character => null;

		public CharacterModifierCollection Modifiers => null;

		public bool IsInJetpackMode => false;

		public bool IsInPogostickMode => false;

		public bool HasSuperSneakers => false;

		public float CurrentSpeedNormalized => 0f;

		public float ElapsedRunDuration => 0f;

		public SyboRandom RandomGenerator => null;

		public float OffsetGameStartTime => 0f;

		public bool IsPaused => false;

		public static Game Instance => null;

		public static bool IsInstantiated => false;

		public bool IsPausedPowerups
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool isInStumbleDeathSequence => false;

		public static event Action OnGameAwake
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

		public static event Action OnGameStarted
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

		public static event Action<bool, bool, bool, bool> OnRunStarted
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

		public static event Action OnGameRevived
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

		public static event Action<bool> OnPlayerDied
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

		public static event Action<bool> OnRunEnded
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

		public static event Action OnGameReviveOffer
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

		public static event Action OnGameEnded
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

		public static event Action OnMenuScreenShown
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

		public static event Action OnGameDestroyed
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

		public static event EventHandler<CharacterModifierCollectionChangedEventArgs> OnCharacterModifierCollectionChanged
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

		public event Action<int> OnTurboHeadstartInput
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

		public event Action OnEndStumbleDeathSequence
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

		public event Action<bool> OnPauseChange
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

		public event Action OnStageMenuSequence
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

		public event Action OnIntroRun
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

		public event Action OnCharacterModelRecreated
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

		public static float ConvertUnityUnitsToGameMeters(float unityUnits)
		{
			return 0f;
		}

		public static float ConvertGameMetersToUnityUnits(float meters)
		{
			return 0f;
		}

		public void SetCurrentSpeed(float speed)
		{
		}

		public void SetInitialSpeed()
		{
		}

		public void SetCurrentLevelSpeed(float levelSpeed)
		{
		}

		protected void Awake()
		{
		}

		protected void Start()
		{
		}

		protected void OnDestroy()
		{
		}

		public static void InvokeReviveOffer()
		{
		}

		public static void InvokeOnGameEnded()
		{
		}

		public static void InvokeOnMenuScreenShown()
		{
		}

		public void InvokeOnStageMenuSequence()
		{
		}

		public float EvaluatePlayerDistanceTravelTime(float distanceFromCharacter)
		{
			return 0f;
		}

		public void RecreateCharacterModel()
		{
		}

		public void ChangeCurrentSpeed(float timeOffset)
		{
		}

		public void StartNewGame()
		{
		}

		private void UpdateFirstNonTutorialRunSession()
		{
		}

		public void Update()
		{
		}

		public void UpdateMeters()
		{
		}

		public void ActivateHighSpeed(SpeedBoostType speedBoostType)
		{
		}

		public void DeactivateHighSpeed()
		{
		}

		public void RegisterSpeedChangeHandler(Action<float> handler)
		{
		}

		private void RegisterSpeedChange(float newSpeed)
		{
		}

		public void PickupJetpack()
		{
		}

		public void StartJetpack()
		{
		}

		public void PickupPogostick()
		{
		}

		public void StartPogostick()
		{
		}

		public void StartTopMenu()
		{
		}

		public void Megaheadstart()
		{
		}

		public void Die()
		{
		}

		public void Revive(bool revivedWithAds = false, bool adsWasAvailable = true, bool adsFailed = false)
		{
		}

		public void ResetEnemy()
		{
		}

		public void ResetEnemyForEnterPlay()
		{
		}

		public void DisableEnemy()
		{
		}

		public void EnableEnemy()
		{
		}

		public void LockGameSpeedTo(float gameSpeed = -1f)
		{
		}

		public void UnlockGameSpeed()
		{
		}

		public void SetGameSpeed(float gameSpeed)
		{
		}

		public void ResetGameSpeed()
		{
		}

		public IEnumerator SkipRevive()
		{
			return null;
		}

		private void LoadFactories()
		{
		}

		public void TriggerPause(bool pauseGame)
		{
		}

		public void RewardCoin()
		{
		}

		private IEnumerator EnableCharacterDayEventAnimation()
		{
			return null;
		}

		private IEnumerator DebugRepeatedlySwipeLeftRightCoroutine()
		{
			return null;
		}

		private float Speed(float time, SpeedInfo speedInfo)
		{
			return 0f;
		}

		public float GetSpeedAtTime(float t)
		{
			return 0f;
		}

		private IEnumerator StumbleDeathSequence()
		{
			return null;
		}

		private void HandleProductionInput(InputType inputType)
		{
		}

		private void ToggleSwipeLeftRight()
		{
		}

		private void SimulateOnApplicationPause()
		{
		}

		private void SimulateOnApplicationFocus()
		{
		}

		public void ShowNextSceneViewCameraTargetType()
		{
		}

		public void ShowNextSceneViewZoomType()
		{
		}

		private void HandleDebugInput(KeyCode keyCode)
		{
		}

		private void AddModifierSafe(CharacterModifier characterModifier)
		{
		}

		private void InputManager_OnInputEvent(object sender, InputEventArgs inputEventArgs)
		{
		}

		private void CoinManager_OnCoinCollected(object sender, EventArgs args)
		{
		}

		private void CharacterModifierCollectionChanged(object sender, CharacterModifierCollectionChangedEventArgs e)
		{
		}

		public void OnStumble(Character.StumbleType stumbleType, Character.StumbleHorizontalHit horizontalHit, Character.StumbleVerticalHit verticalHit, string colliderName, bool safeStumble)
		{
		}

		public void OnCriticalHit(Character.CriticalHitType type)
		{
		}
	}
}
