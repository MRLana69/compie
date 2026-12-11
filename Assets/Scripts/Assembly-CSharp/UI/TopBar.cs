using System.Collections.Generic;
using Info;
using JetBrains.Annotations;
using UI.Generic.Layout;
using UnityEngine;

namespace UI
{
	public class TopBar : MonoBehaviour
	{
		private enum AnimationDirection
		{
			None = 0,
			In = 1,
			Out = 2
		}

		public class TopBarPayload
		{
			public int width;

			public int height;
		}

		[SerializeField]
		private UISprite _background;

		[SerializeField]
		private UISprite _settingsIcon;

		[SerializeField]
		private UIWidget _coinboxFunds;

		[SerializeField]
		private UIWidget _coinboxFundsBackground;

		[SerializeField]
		private List<UISprite> _buttonBackgrounds;

		[SerializeField]
		private List<UISprite> _buttonShadows;

		[SerializeField]
		private UILabel _scoreLabel;

		[SerializeField]
		private UILabel _hoverboardsLabel;

		[SerializeField]
		private UILabel _keysLabel;

		[SerializeField]
		private UILabel _coinsLabel;

		[SerializeField]
		private Layout _leftLayout;

		[SerializeField]
		private Layout _centerLayout;

		[SerializeField]
		private Layout _rightLayout;

		[SerializeField]
		private TutorialIconAnimation _hoverboardTutorial;

		[SerializeField]
		private Collider[] _clickAreasLockedDuringTutorial;

		private static int _topBarOffset;

		private AnimationDirection _currentAnimationDirection;

		private TopBarPayload _payload;

		private const float SHOWN_POSITION = 0f;

		private float _hiddenPosition;

		private const int FRAME_DELAYS_BEFORE_ANIMATION = 2;

		private int _currentFrameDelays;

		private float _currentFactor;

		[SerializeField]
		private float _animationDuration;

		private bool _interactionAllowed;

		[Space]
		[SerializeField]
		private UIWidget _currencyBackground;

		[SerializeField]
		private UIWidget _currencyShadow;

		[SerializeField]
		private UIWidget _scoreBackground;

		[SerializeField]
		private UIWidget _scoreShadow;

		[SerializeField]
		private UIWidget _scoreContainer;

		[SerializeField]
		private UIWidget _currencyTextWidget;

		[SerializeField]
		private UIWidget _currencyContainer;

		[SerializeField]
		private float _startDelay;

		[SerializeField]
		private float _fadeDuration;

		[SerializeField]
		private float _extendDuration;

		[SerializeField]
		private int _labelExtention;

		[SerializeField]
		private int _shadowOffset;

		[SerializeField]
		private float _widthThreshold;

		[SerializeField]
		private string[] _screensToDisplayFullStats;

		[SerializeField]
		private string[] _popupsToDisplayFullStats;

		[SerializeField]
		private UILabel _dummyCurrency;

		private bool _isExtended;

		private bool _useTweens;

		private TweenWidth _currencyTween;

		private bool _highScoreLocked;

		private bool _coinsLocked;

		private bool _keysLocked;

		private bool _hoverboardsLocked;

		private static bool showHoverboardTutorial => false;

		private float deltaFactor => 0f;

		public static int GetTopBarOffset()
		{
			return 0;
		}

		public void Init(TopBarPayload payload)
		{
		}

		public void OnDestroy()
		{
		}

		private void HighScoreChanged()
		{
		}

		private void CoinsChanged()
		{
		}

		private void KeysChanged()
		{
		}

		private void PowerupsChanged(UpgradeType powerup, int amount)
		{
		}

		private void HoverboardsChanged()
		{
		}

		public void SetHighScoreLock(bool value)
		{
		}

		public void SetCoinsLock(bool value)
		{
		}

		public void SetKeysLock(bool value)
		{
		}

		public void SetHoverboardLock(bool value)
		{
		}

		public void SetHighScore(int newScore, bool align = true)
		{
		}

		public void SetCoins(int coins, bool align = true)
		{
		}

		public void UpdateCoinBoxLayout()
		{
		}

		public void SetKeys(int keys, bool align = true)
		{
		}

		public void SetHoverboards(int hoverboards, bool align = true)
		{
		}

		public void ShowTopBar(bool show)
		{
		}

		private void Update()
		{
		}

		private void UpdateAnimation()
		{
		}

		[UsedImplicitly]
		public void SettingsClicked()
		{
		}

		[UsedImplicitly]
		public void ScoreClicked()
		{
		}

		[UsedImplicitly]
		public void HoverboardsClicked()
		{
		}

		[UsedImplicitly]
		public void CoinboxClicked()
		{
		}

		private void ShowOrClosePopup(string popupName)
		{
		}

		private void CloseOtherPopups(params string[] excludedPopups)
		{
		}

		private void OnPopupShown(string popup)
		{
		}

		private void ChangedScreen(string screen)
		{
		}

		private void DetermineHoverboardTutorialVisibility()
		{
		}

		private void Align()
		{
		}

		private void SetupBasic()
		{
		}

		private void Editor_ShowBar()
		{
		}

		private void Editor_HideBar()
		{
		}

		private void OnContainerChange()
		{
		}

		private void ShrinkScoreIfNeeded()
		{
		}

		private void OnTweenFinish()
		{
		}

		private void FixWidth()
		{
		}

		private void OnTweenFinishedOut()
		{
		}

		private void OnTweenFinishedIn()
		{
		}

		private void Expand()
		{
		}

		private void Shrink()
		{
		}

		private bool IsDigitsOnly(string str)
		{
			return false;
		}

		public void BeforeCountUp(int newCoinAmount)
		{
		}
	}
}
