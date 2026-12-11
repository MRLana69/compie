using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Info;
using JetBrains.Annotations;
using SYBO.Subway.Info;
using UI.ModelCamera;
using UnityEngine;

public class UIModelController : MonoBehaviour
{
	public enum ModelScreen
	{
		Character = 0,
		GameOver = 1,
		TutorialPopup = 2,
		Popup = 3,
		Boards = 4,
		CelebrationCharacterUnlock = 5,
		CelebrationBoardUnlock = 6,
		CelebrationHighScore = 7,
		DuelResultPopup = 8,
		CelebrationTopRun = 9,
		LimitedCharacterPopup = 10,
		LimitedBoardPopup = 11,
		BoardPromotionPopup = 12,
		FirstPurchaseBonusBigCharacter = 13,
		CloudSaveReminderPopup = 14,
		CharacterPromotionPopup = 15,
		ShopScreenPromotion = 16,
		BirthdayBoardPopup = 17
	}

	public GameObject CharacterAnchor;

	public GameObject GameOverAnchor;

	public GameObject CelebrationPopupAnchor;

	public GameObject TutorialPopupAnchor;

	public GameObject HuntPrizeAnchor;

	public GameObject PauseScreenAnchor;

	public GameObject WeeklyHuntRewardAnchor;

	public GameObject DailyChallengeRewardAnchor;

	public GameObject FirstPurchaseBonusAnchor;

	public GameObject CharacterPromotionAnchor;

	[SerializeField]
	private GameObject _maskedCharacterAnchor;

	public GameObject ModelPrefab;

	public CelebrationBackgroundHelper celebrationBackgroundHelper;

	[SerializeField]
	private AnimationClip _firstPurchaseBonusIdleAnimation;

	[SerializeField]
	private AnimationClip _firstPurchaseBonusBreakDanceAnimation;

	[SerializeField]
	private AnimationClip _firstPurchaseBonusBreakDanceAnimation2;

	private Dictionary<ModelScreen, ModelScreenData> _cachedModelScreenDataEntries;

	private const string CELEBRATION_STRIPE_COROUTINE_NAME = "AnimateUnlockBackground";

	private const string BRAG_CELEBRATION_ANIMATION_COROUTINE = "AnimateRunningCharacterForBragCelebration";

	private bool celebrationShouldAnimateStripes;

	private bool _isCelebrationCharacterScreen;

	private bool _isCelebrationBackgroundRotating;

	private Vector3 _discoBgRotation;

	private Vector3 _tunnerBgRotationNormal;

	private ModelScreen _currentActivatedScreenModel;

	private Boards.BoardId _currentMysteryBoxBoardId;

	private int _currentlyShownThemeIndex;

	private Characters.CharacterId _currentlyShownModel;

	private Vector3 CHAR_TO_POS;

	private Vector3 CHAR_FROM_POS;

	private const float RUNNING_SPEED_HIGH = 3f;

	private const float RUNNING_SPEED_LOW = 1f;

	private const float DURATION = 3.5f;

	private const float PARTICLE_ANIMATION_SPEED_FACTOR_LOW = 0.5f;

	private const float PARTICLE_ANIMATION_SPEED_FACTOR_HIGH = 3.5f;

	private static UIModelController _instance;

	[CompilerGenerated]
	private static Action m_OnChangedCurrentlyShownCharacter;

	[CompilerGenerated]
	private static Action m_OnChangedCurrentlyShownHoverboard;

	public GameObject limitedCharacterPopupAnchor { get; set; }

	public GameObject limitedBoardPopupAnchor { get; set; }

	public GameObject BoardPromotionPopupAnchor { get; set; }

	public GameObject birthdayBoardPopupAnchor { get; set; }

	public int currentlyShownThemeIndex => 0;

	public Characters.CharacterId currentlyShownModel => Characters.CharacterId.slick;

	public static UIModelController Instance => null;

	public static event Action OnChangedCurrentlyShownCharacter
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

	public static event Action OnChangedCurrentlyShownHoverboard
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

	public void ActivateGameOverModel()
	{
	}

	public GameObject ShowCharacterInCelebration(Characters.CharacterId charId, int themeIndex, ModelScreen screen, bool cache)
	{
		return null;
	}

	public void DeactivateCelebrationPopupModels()
	{
	}

	public void ActivateCelebrationBoardWithStripes(Boards.BoardId boardId, ModelScreen screen)
	{
	}

	public void SetDiscoLightBackground()
	{
	}

	public void ActivateCelebrationTunnel()
	{
	}

	public void DeactivateCelebrationTunnel()
	{
	}

	public void SelectThemeForCurrentModel(int themeVersion)
	{
	}

	public void SelectCurrentModelForPlay()
	{
	}

	public void SelectCharacterForPlay(Characters.CharacterId characterId, int themeIndex)
	{
	}

	public bool ExistsTransformModelInModelScreen(ModelScreen screen, Transform transformModel)
	{
		return false;
	}

	public void ActivateHoverboardModel(ModelScreen screen = ModelScreen.Boards)
	{
	}

	public void ShowHoverboardMenuModel(Boards.BoardId currentlyShownBoard, ModelScreen screen, bool willUpdateAnimation, bool willAllowSignatureAnimation, Hoverboard.BoardAbility boardAbility)
	{
	}

	public void SelectCurrentlyShownBoard(Boards.BoardId boardId)
	{
	}

	public CharacterModel GetActiveCharacterModel(ModelScreen screen)
	{
		return null;
	}

	public Characters.CharacterId GetActiveCharacterId(ModelScreen screen)
	{
		return Characters.CharacterId.slick;
	}

	public void ShowMenuModel(Characters.CharacterId charId, int themeVersion, ModelScreen screen = ModelScreen.Character)
	{
	}

	private bool IsModelCurrentlyShown(Characters.CharacterId charId, int themeVersion, ModelScreen screen)
	{
		return false;
	}

	private GameObject _SetupModelAndActivateIt(Characters.CharacterId charId, int themeVersion, ModelScreen screen, bool cache = true)
	{
		return null;
	}

	private void SetupModelScreen(ModelScreen screen, ModelScreenSetup screenSetup, ModelScreenData modelScreenData)
	{
	}

	private GameObject _ActivateModel(ModelScreenData modelScreenData, Characters.CharacterId characterId, int modelVersion, ModelScreen screen, bool cache, Characters.CharacterId? friendsCharacterName = null, int friendsModelVersion = -1)
	{
		return null;
	}

	[UsedImplicitly]
	private IEnumerator AnimateRunningCharacterForBragCelebration(GameObject model)
	{
		return null;
	}

	[UsedImplicitly]
	private IEnumerator AnimateUnlockBackground(GameObject go)
	{
		return null;
	}

	private void UpdateCelebrationRotation(GameObject go, Vector3 charRotation, Vector3 charPosition, Vector3 charPositionOffset, Vector3 backgroundRotationOffset, bool shouldAnimateStripes, bool rotateBackground)
	{
	}

	private bool ShouldCreateABrandNewModel()
	{
		return false;
	}

	public void ActivateModelScreen(ModelScreen screen)
	{
	}

	public void DeactivateModelScreen(ModelScreen screen)
	{
	}

	public void ClearScreenAnchor(ModelScreen screen)
	{
	}

	private GameObject GetScreenAnchor(ModelScreen screen)
	{
		return null;
	}

	private void Init()
	{
	}
}
