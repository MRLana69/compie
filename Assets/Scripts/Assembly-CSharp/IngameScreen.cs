using System.Collections;
using JetBrains.Annotations;
using UI.Helpers;
using UI.Screens;
using UnityEngine;
using WeeklyHunt;

public class IngameScreen : UIScreen
{
	private enum PowerUpType
	{
		_notset = 0,
		headstart = 1,
		scorebooster = 2
	}

	private enum SpeedometerState
	{
		inactive = 0,
		active = 1,
		hidden = 2
	}

	private const string ONLINESETTINGS_ALLOW_POWERUPS_ON_REVIVE_KEY = "consumables_allow_on_revive";

	private const bool ONLINESETTINGS_ALLOW_POWERUPS_ON_REVIVE_DEFAULT = true;

	[SerializeField]
	private UILabel scoreLabel;

	private Vector3 _originalScoreLabelPosition;

	public UILabel multiplierLabel;

	public UIAnchor multiplierLabelAnchor;

	public UILabel coinLabel;

	public UISprite scoreBG;

	private int _originalWidthForScoreBG;

	[SerializeField]
	private Transform _multiplier;

	private Vector3 _originalMultiplierPosition;

	public UISprite multiplierBG;

	public UISprite coinBG;

	public SlideinPowerupHelper slideinPowerupHelper;

	private bool _isMultiplierLabelUpdated;

	public Color SCOREBOOSTER_ACTIVE_COLOR;

	private Color SCOREBOOSTER_ELECTRICBLUE;

	private Color SCOREBOOSTER_WHITE;

	public Color MULTIPLIER_LABEL_ORIGINAL_COLOR;

	[SerializeField]
	private UIWidget[] _widgetFrames;

	[SerializeField]
	private GameObject _weeklyHuntCounter;

	[SerializeField]
	private GameObject pauseButton;

	[SerializeField]
	private GameObject debugPauseButton;

	[SerializeField]
	private UILabel _huntAmountLabel;

	[SerializeField]
	private UISprite _huntLabelBg;

	[SerializeField]
	private Transform _huntIcon;

	[SerializeField]
	private WeeklyHuntIconPositioning _huntBgPositioning;

	[SerializeField]
	private GameObject _turboHeadstartUI;

	[SerializeField]
	private Transform _turboHeadstartIndicator;

	[SerializeField]
	private UISprite[] _turboHeadstartGearBackgrounds;

	[SerializeField]
	private UILabel[] _turboHeadstartGearLabels;

	[SerializeField]
	private UISprite[] _turboHeadstartGearsGlow;

	[SerializeField]
	private UITexture _turboHeadstartBase;

	[SerializeField]
	private UIPanel _turboHeadstartPanel;

	private int _currentHeadstartGear;

	private float _currentHeadstartIndicatorZRotation;

	private readonly int[] _turboHeadstartGearZRotations;

	[SerializeField]
	private GameObject _scoreBoosterUI;

	[SerializeField]
	private Transform _scoreBoosterIndicator;

	[SerializeField]
	private UISprite[] _scoreBoosterGearBackgrounds;

	[SerializeField]
	private UILabel[] _scoreBoosterGearLabels;

	[SerializeField]
	private UISprite[] _scoreBoosterGearsGlow;

	[SerializeField]
	private UITexture _scoreBoosterBase;

	[SerializeField]
	private UIPanel _scoreBoosterPanel;

	[SerializeField]
	private HoverboardClickingAnimationHelper _hoverboardClickingAnimationHelperPrefab;

	[SerializeField]
	private Transform _hoverboardClickAnimationAnchor;

	private int _currentScoreBoosterGear;

	private float _currentScoreBoosterIndicatorZRotation;

	private readonly int[] _scoreBoosterGearZRotations;

	private bool _scoreboosterTimePeriodIsActive;

	private bool _jetpackIsActive;

	private const float ANIMATE_TO_NEXT_GEAR_SPEED_FACTOR = 1.2f;

	private const float ANIMATE_SPEEDOMETER_PANEL_ALPHA_SPEED_FACTOR = 3f;

	private const float ANIMATE_IN_SPEEDOMETER_GLOW_SPEED_FACTOR = 100f;

	private const float ANIMATE_OUT_SPEEDOMETER_GLOW_SPEED_FACTOR = 1.5f;

	private const float INACTIVE_SPEEDOMETER_ALPHA = 0.35f;

	private const float ACTIVE_SPEEDOMETER_ALPHA = 1f;

	private const float HIDDEN_SPEEDOMETER_ALPHA = 0f;

	private const int GEAR_GLOW_INITIAL_WIDTH = 40;

	private const int GEAR_GLOW_FINAL_WIDTH = 61;

	private const int GEAR_GLOW_INITIAL_HEIGHT = 46;

	private const int GEAR_GLOW_FINAL_HEIGHT = 70;

	private const int SCORE_ADJUST_GEAR_1_AMOUNT = 1000;

	private const int SCORE_ADJUST_GEAR_2_AMOUNT = 400;

	private const int SCORE_ADJUST_GEAR_3_AMOUNT = 250;

	private const float SCOREBOOSTER_TIMEPERIOD_THIRD_TIER = 3f;

	private SpeedometerState _currentScoreboosterState;

	private SpeedometerState _currentHeadstartState;

	private WeeklyHuntData.WeeklyHuntPeriodData _currentWeekHuntPrize;

	private int _huntCollectedItems;

	private int _huntMaxItems;

	private bool _hasCalculatedHuntLabelOffsets;

	private float _huntLabelFrontOffset;

	private float _huntLabelBackOffset;

	private int score;

	private float lerpFactor;

	private float lerpFactorCoins;

	private bool doLastIteration;

	private int lastKnowDigits;

	private int digits;

	private const int DIGITS_THAT_FIT_WITHOUT_CHANGEING_THE_BOX_SIZE = 6;

	private const int DIST_PR_DIGIT = 11;

	private int _lastKnownMultiDigits;

	private int _multiDigits;

	public static bool allowPowerupsOnRevive => false;

	public int reviveCount { get; private set; }

	public static IngameScreen instance { get; private set; }

	private int extraNumberOfChars => 0;

	private void Awake()
	{
	}

	protected override void Init()
	{
	}

	public void OnDestroy()
	{
	}

	private void OnPauseChange(bool pause)
	{
	}

	protected override void Show()
	{
	}

	protected override void Hide()
	{
	}

	public override bool ShouldShowTopBar()
	{
		return false;
	}

	public override void BackButtonPressed()
	{
	}

	public void SetPauseButtonVisibility(bool isActive)
	{
	}

	public void ToggleDebugPauseTimescale()
	{
	}

	[UsedImplicitly]
	public void PauseClicked()
	{
	}

	private void SetMultiplierLabel()
	{
	}

	private void FadeFromWhiteToDarkBlue()
	{
	}

	public void ResetMultiplierLabelColour()
	{
	}

	private void OnHeadstartActivated(int headstartTier)
	{
	}

	private void OnHeadstartDeactivated()
	{
	}

	private void SetScoreboosterTimePeriodIsActive()
	{
	}

	private void OnScoreboosterActivated(int scoreboosterTier)
	{
	}

	private void DeactivateScoreboosterSpeedometer()
	{
	}

	private void ChangeSpeedometerState(SpeedometerState currentState, SpeedometerState nextState, PowerUpType powerUpType, UIPanel speedometerPanel)
	{
	}

	private float GetCorrespondingAlphaValue(SpeedometerState state)
	{
		return 0f;
	}

	private IEnumerator AnimateSpeedoMeterPanel(PowerUpType type, SpeedometerState nextState, float startValue, float endValue, UIPanel uiSpeedoMeterPanel)
	{
		return null;
	}

	private void ToggleSpeedoMeterActive(SpeedometerState state, PowerUpType type)
	{
	}

	private void OnGameReviveOffer()
	{
	}

	private void SpeedometerPauseHandle(UIPanel uiPanel, PowerUpType powerUpType)
	{
	}

	private IEnumerator AnimatePanelAlpha(float startValue, float endValue, UIPanel uiSpeedoMeterPanel)
	{
		return null;
	}

	private IEnumerator AnimateSpriteColor(UISprite spriteToAnimate, Color32 startValue, Color32 endValue, float speedFactor)
	{
		return null;
	}

	private IEnumerator AnimateSpriteSize(UISprite spriteToAnimate, int startHeightValue, int endHeightValue, int startWidthValue, int endWidthValue, float speedFactor)
	{
		return null;
	}

	private void AnimateGearAndGlow(PowerUpType type, int currentGear, UISprite[] gearGlows, UISprite[] gearBackgrounds, UILabel[] gearLabels)
	{
	}

	private void SetActiveGears(PowerUpType type, int currentGear, UISprite[] gearGlows, UISprite[] gearBackgrounds, UILabel[] gearLabels)
	{
	}

	private void HideTurboHeadstartSpeedoMeter()
	{
	}

	private void HideScoreboosterSpeedoMeter()
	{
	}

	private void ResetGlow(UISprite[] gearGlows)
	{
	}

	private void ActivateGear(PowerUpType type, UISprite background, UILabel count)
	{
	}

	private void ActivateGearNoAnimation(PowerUpType type, UISprite background, UILabel count)
	{
	}

	private void DeactivateGears(UISprite[] gearBackgrounds, UILabel[] gearLabels)
	{
	}

	private void AnimateHeadstartIndicator()
	{
	}

	private IEnumerator AnimateHeadstartIndicatorGear()
	{
		return null;
	}

	private void SetScoreboosterIndicator(int gear)
	{
	}

	private void AnimateScoreboosterIndicator()
	{
	}

	private IEnumerator AnimateScoreboosterIndicatorGear()
	{
		return null;
	}

	private void Update()
	{
	}

	private void AnimateCoinsLabelIfDoubleCoins()
	{
	}

	private void UpdateMultiplierLabel()
	{
	}

	private void OnCoinsChanged()
	{
	}

	private void OnGameStarted()
	{
	}

	private void SetScoreLabel()
	{
	}

	private void ResizeScoreBox()
	{
	}

	private void ResizeCoinBox()
	{
	}

	private void ResizeMultiplierBox()
	{
	}

	private void SynchronizeHuntData()
	{
	}

	private void OnApplicationPause(bool pause)
	{
	}

	public void UpdateHuntLabel()
	{
	}

	private void OnEnable()
	{
	}

	private void OnMenuScreenShown()
	{
	}

	private void ResetScoreboosterGear()
	{
	}

	private void OnGameRevived()
	{
	}

	private void ReenableActiveScoreboosters()
	{
	}

	public void RestartHidingScoreboosterSpeedometer(float hideTime)
	{
	}

	private void StartHidingScoreboosterSpeedometer(float time)
	{
	}
}
