using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Info;
using JetBrains.Annotations;
using SYBO.Subway.Info;
using UI.Generic.Layout;
using UI.Screens.RewardManagement;
using UnityEngine;

namespace UI.Popups
{
	public class CelebrationPopup : UIPopup
	{
		private const float MOVE_IN_NEXT_CELEBRATION_DURATION = 0.35f;

		private const float REMOVE_CELEBRATION_POPUP_AFTER_OPEN = 0.7f;

		private const float SHOW_PRIZE_BUTTON_POSITION = -46f;

		public GameObject boxParent;

		public GameObject rewardLabelTemplate;

		private Vector3 _outOfScreenPosition;

		[SerializeField]
		private GameObject _prizeButtonNormal;

		[SerializeField]
		private GameObject _prizeButtonSuper;

		[SerializeField]
		private GameObject _prizeButtonMini;

		[SerializeField]
		private GameObject _prizeButtonToken;

		[SerializeField]
		private UILabel _prizeButtonNormalLabel;

		[SerializeField]
		private UILabel _prizeButtonSuperLabel;

		[SerializeField]
		private UILabel _prizeButtonMiniLabel;

		[SerializeField]
		private UILabel _prizeButtonTokenLabel;

		[SerializeField]
		private Layout _prizeButtonNormalLayout;

		[SerializeField]
		private Layout _prizeButtonSuperLayout;

		[SerializeField]
		private Layout _prizeButtonMiniLayout;

		[SerializeField]
		private Layout _prizeButtonTokenLayout;

		[SerializeField]
		private Collider openButtonCollider;

		[SerializeField]
		private Collider skipButtonCollider;

		[SerializeField]
		private Collider continueButtonCollider;

		[SerializeField]
		private GameObject tapToStartLabelPrefab;

		private GameObject _coinbox;

		private UILabel _coinboxLabel;

		public UILabel newTrophyLabel;

		private static readonly Vector3 FIRST_SLOT_POSITION;

		private static readonly Vector3 OTHER_SLOT_OFFSET;

		private static readonly Vector3 SUPERBOX_EFFECT_POSITION;

		private GameObject[] _slots;

		[SerializeField]
		private GameObject achievementBagPrefab;

		[SerializeField]
		private GameObject mysteryEggPrefab;

		[SerializeField]
		private GameObject mysteryBoxPrefab;

		[SerializeField]
		private GameObject superMysteryBoxPrefab;

		[SerializeField]
		private GameObject miniMysteryBoxPrefab;

		[SerializeField]
		private GameObject hiddenPrizePrefab_blue;

		[SerializeField]
		private GameObject hiddenPrizePrefab_green;

		[SerializeField]
		private GameObject hiddenPrizePrefab_red;

		[SerializeField]
		private GameObject tokenMysteryBoxPrefab;

		[SerializeField]
		private GameObject superMysteryBoxEffectPrefab;

		[SerializeField]
		private GameObject roundGlowEffectPrefab;

		public GameObject testRewardPrefab;

		public GameObject rewardCoins;

		public GameObject rewardCoinsJackpot;

		[SerializeField]
		private GameObject rewardTokenTricky;

		[SerializeField]
		private GameObject rewardTokenSlick;

		[SerializeField]
		private GameObject rewardTokenFresh;

		[SerializeField]
		private GameObject rewardTokenSpike;

		[SerializeField]
		private GameObject rewardTokenYutani;

		[SerializeField]
		private GameObject trophyDiamond;

		[SerializeField]
		private GameObject trophyGoldBar;

		[SerializeField]
		private GameObject trophyChainClock;

		[SerializeField]
		private GameObject trophyChainDollar;

		[SerializeField]
		private GameObject trophyGoldSkull;

		[SerializeField]
		private GameObject trophyHeadphones;

		[SerializeField]
		private GameObject trophyLPBlack;

		[SerializeField]
		private GameObject trophyTapeBlack;

		[SerializeField]
		private GameObject rewardPowerupHoverboard;

		[SerializeField]
		private GameObject rewardPowerupHeadstart500;

		[SerializeField]
		private GameObject rewardPowerupHeadstart2000;

		[SerializeField]
		private GameObject rewardPowerupScoreBooster;

		[SerializeField]
		private GameObject rewardSpecialBoard;

		[SerializeField]
		private GameObject rewardWelcomePackBoard;

		[SerializeField]
		private GameObject rewardKey;

		[SerializeField]
		private GameObject rewardBronzeCan;

		[SerializeField]
		private GameObject rewardSilverCan;

		[SerializeField]
		private GameObject rewardGoldCan;

		[SerializeField]
		private GameObject rewardDiamondCan;

		[SerializeField]
		private GameObject[] rewardsTopRun;

		[SerializeField]
		private GameObject _weeklyHuntTopTitle;

		[SerializeField]
		private UILabel _weeklyHuntTopTitleLabel;

		[SerializeField]
		private Layout _weeklyHuntTopLayout;

		[SerializeField]
		private GameObject fleshEffectPrefab;

		[SerializeField]
		private GameObject preOpenLabel;

		[SerializeField]
		private UILabel _bonusTextLabel;

		[SerializeField]
		private GameObject _tokenCounter;

		[SerializeField]
		private UILabel _tokenCounterLabel;

		[SerializeField]
		private UISprite _tokenCounterSprite;

		private GameObject _flashEffectGO;

		private UISprite _flashEffectSprite;

		private UILabel _tapToStartLabel;

		public AudioStateLoop audioStateLoop;

		private int _currentReward;

		private GameObject[] _celebrationRewardContainer;

		private bool _anotherReward;

		private Vector3 _boxScale;

		private Vector3 _boxRotation;

		private Vector3 _boxScaleAward;

		private Vector3 _boxRotationAward;

		private Vector3 _boxPositionAward;

		private Vector3 _boxScaleTopRun;

		private Vector3 _miniboxScale;

		private Vector3 _boxRotationTopRun;

		private Vector3 _boxPositionTopRun;

		private Vector3 _rewardStartRotation;

		private Vector3 _rewardStartScale;

		private Vector3 _rewardStartScaleCans;

		private Vector3 _rewardStartRotationJackpot;

		private Vector3 _rewardStartRotationCans;

		private Vector3 _rewardStartRotationTopRunRank;

		private Vector3 _rewardStartRotationTopRunMedal;

		private Vector3 _rewardStartPositionCans;

		private Vector3 _rewardStartScaleJackpot;

		private Vector3 _rewardEndScaleCoin;

		private Vector3 _rewardEndScaleCoinSafeAreaSpecific;

		private Vector3 _rewardEndScaleCoinJackpot;

		private Vector3 _rewardEndPositionJackpot;

		private Vector3 _rewardEndScale;

		private Vector3 _rewardEndScaleToken;

		private Vector3 _rewardEndScaleCan;

		private Vector3 _rewardEndScaleTopRunRank;

		private Vector3 _rewardEndPositionCan;

		private Vector3 _rewardEndPositionTopRunRank;

		private Vector3 _rewardEndPositionTopRunMedal;

		private GameObject _rewardMain;

		private UILabel _labelSingle;

		private UILabel _labelDouble1;

		private Vector3 _labelPosition;

		private Vector3 _labelPositionCelebration;

		private Vector3 _labelPositionBoardBundleCelebration;

		private Vector3 _continueLabelPosition;

		private readonly Vector3 _coinBoxPosition;

		private bool _maySetTimeScale;

		public GameObject GlowEffect;

		private Color32 EFFECT_INITIAL_COLOR;

		private float TAP_TO_START_ALPHA;

		private const float BOX_IDLE_ANIM_SPEED = 2f;

		private const float BOX_IDLE_ANIM_AMOUNT = 10f;

		private const float BOX_IDLE_ANIM_END_SPEED = 20f;

		private bool _stopIdleAnim;

		private int _numberOfRewards;

		private CoinBoxSizer _coinboxSizer;

		private CelebrationReward[] _rewardsToUnlock;

		private bool _celebrationHasStarted;

		private bool _isFingerPressed;

		private SuperMysteryBoxEffect _superMysteryBoxEffect;

		private SuperMysteryBoxEffect _roundGlowEffect;

		private float _timeScaleBeforeCelebrationPopup;

		[SerializeField]
		private Texture2D awardsBackground;

		[SerializeField]
		private Texture2D normalBackground;

		[SerializeField]
		private Texture2D _weeklyHuntBackground;

		[SerializeField]
		private Texture2D _weeklyHuntStripe;

		[SerializeField]
		private GameObject stripePanel;

		[SerializeField]
		private Texture2D characterEventBackgroundTexture;

		[SerializeField]
		private UITexture backgroundTexture;

		private UITexture[] _stripeTextures;

		private IEnumerator _stripeCoroutine;

		private bool _stripeCoroutineRunning;

		private GameObject _tapToStartGo;

		private bool _isRewardingJackpot;

		[SerializeField]
		private BragCelebrationHandler _bragCelebrationHandlerPrefab;

		private BragCelebrationHandler _currentBragCelebrationHandler;

		[SerializeField]
		private MysteryBoxMultiplyButton _mysteryBoxMultiplyButton;

		[SerializeField]
		private Vector3 _scaleTargetFactor;

		[SerializeField]
		private UITweener.Method _scaleUpMethod;

		[SerializeField]
		private UITweener.Method _scaleDownMethod;

		[SerializeField]
		private float _scaleUpDuration;

		[SerializeField]
		private float _scaleDownDurationFactor;

		[SerializeField]
		private AudioClip _multiplyRewardClip;

		private Dictionary<CelebrationRewardType, Action> _multiplyRewardCallbacks;

		private UIPanel _rootPanel;

		private float _animationLerpFactor;

		private bool _isWaitingForInput;

		private bool _skipWaitBackButtonPressed;

		private const float MULTIPLY_REWARD_DELAY = 0.5f;

		private const float MULTIPLY_SFX_VOLUME = 0.7f;

		private CelebrationReward _rewardToMultiply;

		private CelebrationPopupLabelTemplate _rewardTemplate;

		[CompilerGenerated]
		private static Action<CelebrationReward> m_OnRewardMultiplied;

		public static event Action<CelebrationReward> OnRewardMultiplied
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

		protected override void Init()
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

		private void SetupCelebrationScreen()
		{
		}

		private void FillOutAllTheSlotsWithRewardContainers()
		{
		}

		private void UpdateGui(CelebrationReward reward)
		{
		}

		private void SetPreOpenedCelebrationLabelTemplate(CelebrationReward reward)
		{
		}

		private void ToggleSuperMysteryBoxEffect(CelebrationRewardOrigin origin)
		{
		}

		private bool IsTwoStepsCelebration(int rewardIndex)
		{
			return false;
		}

		private void StartIdleAnimCoroutine(Transform rewardTrans, CelebrationReward reward)
		{
		}

		private IEnumerator BoxIdleAnimCoroutine(Transform rewardTrans, CelebrationReward reward)
		{
			return null;
		}

		private IEnumerator StartIdleAnimationFor(Transform rewardTrans, Vector3 baseLocalPos)
		{
			return null;
		}

		private void PlayTopRunAnimation(bool didHighFive)
		{
		}

		public void OnTopRunAnimationFinished()
		{
		}

		private IEnumerator AnimateScreenFlash(UISprite effectSprite)
		{
			return null;
		}

		public void FingerPressed()
		{
		}

		private void StartOneStepUnlock()
		{
		}

		public void FingerReleased()
		{
		}

		private IEnumerator _ShowReward(int currentRewardIndex)
		{
			return null;
		}

		private void PayoutReward(CelebrationReward reward, bool allowRemove, bool isMultipliedReward)
		{
		}

		private string GetCelebrationRewardSource(CelebrationReward reward)
		{
			return null;
		}

		private void _FinishOpening()
		{
		}

		private IEnumerator MoveNextBoxToFront()
		{
			return null;
		}

		private IEnumerator RotateGameObject(Transform trans, float duration, Vector3 angleToRotate)
		{
			return null;
		}

		private IEnumerator CountUpCoins(int coinboxAmount, int toAmount, CelebrationPopupLabelTemplate rewardTemplate, bool isMegaJackpot = false, int fromAmount = 0, float countTimeMultiplier = 1f, bool multiplied = false)
		{
			return null;
		}

		private float CalcCoinCountTime(int toAmount, int fromAmount, float countTimeMultiplier)
		{
			return 0f;
		}

		private IEnumerator AnimateAlpha(UILabel label, float duration, float toAlpha)
		{
			return null;
		}

		private IEnumerator AnimateAlpha(CelebrationPopupLabelTemplate template, float duration, float toAlpha)
		{
			return null;
		}

		private IEnumerator AnimateColor(UIWidget widget, float duration, Color toColor)
		{
			return null;
		}

		private IEnumerator AnimateColor(Material material, float duration, Color toColor)
		{
			return null;
		}

		private IEnumerator AnimateEffectColor(UISprite spriteToAnimate, Color color1, Color color2, float speedFactor = 1f, bool instant = false)
		{
			return null;
		}

		private IEnumerator MoveGameObject(Transform trans, float duration, Vector3 toPos)
		{
			return null;
		}

		private IEnumerator ScaleGameObject(Transform trans, float duration, Vector3 toScale)
		{
			return null;
		}

		private GameObject ChooseRewardPrefab(CelebrationReward reward)
		{
			return null;
		}

		private IEnumerator AnimateStripes()
		{
			return null;
		}

		private void ResetBackgroundToNormal()
		{
		}

		private void HidePrizeButtons()
		{
		}

		private void TogglePrizeButtons(CelebrationRewardOrigin origin)
		{
		}

		private void ShowPrizeList(MysteryBox.Type type)
		{
		}

		private bool IsWaitingForUserInput()
		{
			return false;
		}

		[UsedImplicitly]
		public void StopWaitingForInput()
		{
		}

		[UsedImplicitly]
		public void SkipNow()
		{
		}

		private void OnPopClosed(string popupName)
		{
		}

		public void ClosePrizeList()
		{
		}

		[UsedImplicitly]
		public void PrizeListNormalClicked()
		{
		}

		[UsedImplicitly]
		public void PrizeListSuperClicked()
		{
		}

		[UsedImplicitly]
		public void PrizeListMiniClicked()
		{
		}

		[UsedImplicitly]
		public void PrizeListTokenClicked()
		{
		}

		private GameObject ShowModel(Characters.CharacterId charId, int themeIndex, UIModelController.ModelScreen modelScreen, bool cache)
		{
			return null;
		}

		private void HideModel()
		{
		}

		private void ShowBackgroundWithStripes(Boards.BoardId boardId, UIModelController.ModelScreen modelScreen)
		{
		}

		private void HideSpecialBoard()
		{
		}

		private void HideCelebrationTunnel()
		{
		}

		private bool IsJackpot(CelebrationReward reward)
		{
			return false;
		}

		private IEnumerator Initial_Generic_Multiply_Routine(CelebrationReward reward, CelebrationPopupLabelTemplate template)
		{
			return null;
		}

		private void MultiplyCoins()
		{
		}

		private IEnumerator MultiplyCoins_Routine(CelebrationReward reward, CelebrationPopupLabelTemplate template)
		{
			return null;
		}

		private void MultiplyKeys()
		{
		}

		private IEnumerator MultiplyKeys_Routine(CelebrationReward reward, CelebrationPopupLabelTemplate template)
		{
			return null;
		}

		private void MultiplyTokens()
		{
		}

		private IEnumerator MultiplyTokens_Routine(CelebrationReward reward, CelebrationPopupLabelTemplate template)
		{
			return null;
		}

		private void MultiplyPowerups()
		{
		}

		private IEnumerator MultiplyPowerups_Routine(CelebrationReward reward, CelebrationPopupLabelTemplate template)
		{
			return null;
		}

		private IEnumerator TweenScaleUpDown(GameObject go)
		{
			return null;
		}

		private IEnumerator PlaySoundDelayed(AudioClip clip, float delay = 0f, float volume = 1f)
		{
			return null;
		}
	}
}
