using System;
using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using SYBO.Subway.Info;
using UI.Generic;
using UI.Screens.CharacterScreenInternal;
using UnityEngine;

namespace UI.Screens
{
	public class CharacterScreen : UIScreen
	{
		[SerializeField]
		private UIGrid _characterGrid;

		[SerializeField]
		private UIPanel _scrollPanel;

		[SerializeField]
		private GameObject _scrollPlaceholderPrefab;

		[SerializeField]
		private UILabel _nameTitle;

		[SerializeField]
		private UILabel _nameSubtitle;

		[SerializeField]
		private UIWidget _ribbonsContainer;

		[SerializeField]
		private RibbonHelper _comebackRibbon;

		[SerializeField]
		private RibbonHelper _multiplierRibbon;

		[SerializeField]
		private AudioClip _selectSound;

		[SerializeField]
		private UICharacterThemeShifter _characterThemeShifter;

		[SerializeField]
		private GameObject _characterDayParticleSystem;

		[SerializeField]
		private UISprite _characterDayMultiplierSprite;

		[SerializeField]
		private GameObject _characterSelectButtonPrefab;

		[SerializeField]
		private GameObject _centerAnchor;

		[SerializeField]
		private TimerHelper _timerPrefab;

		[SerializeField]
		private UIWidget _timerContainer;

		[SerializeField]
		private GameObject _scrollListParent;

		public static bool forceRefreshOnCharacterScreen;

		public static bool forceCenterOnEventCharacter;

		public static bool forceCenterOnCurrentlySelectedCharacter;

		public static bool externalForceCenterOnCharacter;

		public static Characters.CharacterId externalSelectedCharacter;

		public readonly Vector3 scrollCharacterPosition;

		public readonly Vector3 scrollCharacterRotation;

		private Characters.CharacterId _initiallyCenteredCharacterId;

		public const float DEFAULT_SCALE_FACTOR = 7f;

		public const float FOCUSED_SCALE_FACTOR = 10f;

		private const int SCROLL_CHARACTER_VISIBILITY_COUNT = 4;

		private const int SCROLL_CHARACTER_UI_VISIBILITY_COUNT = 7;

		private const int SCALE_MODEL_COUNT = 4;

		private const int SYNCHRONOUSLY_LOADED_MODELS = 5;

		private const float SCALE_MODEL_MAX_DISTANCE_FACTOR = 1.5f;

		private static readonly Vector3 SELECT_BUTTON_POSITION;

		private const string CHARACTER_SCREEN_DEBUG_LOG_TAG = "Character Screen: ";

		private const Characters.CharacterId DEFAULT_CHARACTER_TO_CENTER = Characters.CharacterId.slick;

		private List<KeyValuePair<Characters.CharacterId, Characters.Model>> _characterList;

		private CharacterListManager _characterListManager;

		private CharacterSelectButton _characterSelectButton;

		private CharacterScreenManager _screenManagerInstance;

		private float _cellWidth;

		private bool _hasShownModel;

		private SSEventType _cachedActiveEventType;

		private long _cachedActiveEventID;

		private bool _inappOverlayActive;

		private bool _popupActive;

		private bool _charactersEnabled;

		private bool _firstShow;

		private bool _hasInited;

		private TimerHelper _timer;

		private CenterOnChild _centerer;

		private bool _scrollListInitialized;

		private bool _initialCenteredCharacterSelected;

		private int _cachedCenteredIndex;

		public Characters.CharacterId initiallyCenteredCharacter
		{
			get
			{
				return Characters.CharacterId.slick;
			}
			private set
			{
			}
		}

		public int cachedCenteredIndex => 0;

		protected override void Init()
		{
		}

		private void HandleSafeArea()
		{
		}

		public override void GainFocus()
		{
		}

		public override void LoseFocus()
		{
		}

		private void SelectInitialCenteredCharacter()
		{
		}

		private void InitializeCentererIfNeeded()
		{
		}

		private void InitializeSelectButton()
		{
		}

		private void InitializeTimer()
		{
		}

		protected override void Show()
		{
		}

		private IEnumerator EnableCamerasDelayed()
		{
			return null;
		}

		protected override void Hide()
		{
		}

		private void InitializeScrollList()
		{
		}

		private void ClearScrollList()
		{
		}

		private IEnumerator DelayedInitCenterChar()
		{
			return null;
		}

		private void RefreshCharacterListIfNeeded()
		{
		}

		public void OnInitialModelLoadingComplete()
		{
		}

		public void OnSingleModelLoaded(Characters.CharacterId characterId)
		{
		}

		private bool CacheActiveEventType()
		{
			return false;
		}

		private bool DetectChangeInCharacterList()
		{
			return false;
		}

		private void Update()
		{
		}

		private int GetCenterIndex()
		{
			return 0;
		}

		private void RefreshScrollListUiOverlay(int centerIndex)
		{
		}

		private bool IsWithinRange(int center, int position, int threshold)
		{
			return false;
		}

		private void UpdateCharacterModelsState()
		{
		}

		private void ChangeCurrentlyShownCharacter(Characters.CharacterId charId, int index)
		{
		}

		public void UpdateThemeShifter(Characters.CharacterId charId, int index)
		{
		}

		public void UpdateUIElements()
		{
		}

		private void ShowTimer(bool showTimer, TimeSpan timeLeft)
		{
		}

		private void UpdateSelectedCharacter()
		{
		}

		private void RefreshCharacterModelInScrollList(Characters.CharacterId charId, int themeIndex)
		{
		}

		private void CharacterEventStarted()
		{
		}

		private void CharacterEventFinished()
		{
		}

		private void RefreshCharacterScreen()
		{
		}

		private void CenterScrollOnCharacterType(Characters.CharacterId charId)
		{
		}

		private void OnCharacterUnlocked(Characters.CharacterId charId, int version)
		{
		}

		[UsedImplicitly]
		public void ScrollClicked(Vector2 pos)
		{
		}

		private void OnThemeButtonClicked(int index)
		{
		}

		private void UpdateCharacterSticker(Characters.CharacterId charId, int index)
		{
		}

		private void SetEventRibbonActive(bool characterMatchesEvent)
		{
		}

		private void OnPopupShown(string popupName)
		{
		}

		private void OnLastPopupClosed()
		{
		}

		private bool ShouldEnableCharacterDayParticleSystem()
		{
			return false;
		}

		public void ScaleScrollModels(bool forceScaleSingleCharacter = false, int scrollIndex = 0)
		{
		}

		private int GetCenteredSlotIndex()
		{
			return 0;
		}

		public int GetCharacterVisibilityCount()
		{
			return 0;
		}

		public int GetCharacterUIVisibilityCount()
		{
			return 0;
		}

		public bool AreCharactersEnabled()
		{
			return false;
		}

		public int GetAmountOfSyncModelsLoaded()
		{
			return 0;
		}

		private void VerifyCharacterAmount()
		{
		}

		private static void Log(string msg, UnityEngine.Object context = null)
		{
		}

		private static void LogWarning(string msg, UnityEngine.Object context = null)
		{
		}

		private static void LogError(string msg, UnityEngine.Object context = null)
		{
		}
	}
}
