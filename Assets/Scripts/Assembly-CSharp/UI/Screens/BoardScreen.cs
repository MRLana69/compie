using System;
using System.Collections;
using System.Collections.Generic;
using Info;
using UI.Generic;
using UI.Screens.BoardScreenInternal;
using UnityEngine;

namespace UI.Screens
{
	public class BoardScreen : UIScreen
	{
		private class BoardState
		{
			public Quaternion defaultRotation;

			public GameObject boardRoot;

			public Transform boardTransform;
		}

		[SerializeField]
		private GameObject _scrollAnchor;

		[SerializeField]
		private UIGrid _scrollGrid;

		[SerializeField]
		private GameObject _overlayParent;

		[SerializeField]
		private UIPanel _scrollPanel;

		[SerializeField]
		private GameObject _scroll2DElements;

		[SerializeField]
		private GameObject _centerAnchor;

		[SerializeField]
		private GameObject _dummyObject;

		[SerializeField]
		private UILabel _nameLabel;

		[SerializeField]
		private UILabel _staticPowerupLabel;

		[SerializeField]
		private UILabel _descriptionLabel;

		[SerializeField]
		private UISprite _powerIcon;

		[SerializeField]
		private UILabel _themeLimitedLabel;

		[SerializeField]
		private UIWidget _ribbonsContainer;

		[SerializeField]
		private RibbonHelper _eventRibbon;

		[SerializeField]
		private GameObject _scrollHorizontalParent;

		[SerializeField]
		private UIHoverboardThemeShifter _hoverboardThemeShifter;

		[SerializeField]
		private GameObject _hoverboardSelectButtonPrefab;

		[SerializeField]
		private AudioClip _selectSound;

		[SerializeField]
		private GameObject _themePower;

		[SerializeField]
		private UILabel _themePowerStaticLabel;

		[SerializeField]
		private UILabel _themePowerLabel;

		[SerializeField]
		private TimerHelper _timerPrefab;

		[SerializeField]
		private UIWidget _timerContainer;

		private TimerHelper _timer;

		private bool _hasInited;

		private CenterOnChild _centerer;

		private BoardSelectButton _boardSelectButton;

		private bool _refreshingThemeInScrollList;

		private SSEventType _cachedActiveEventType;

		private bool _hasSetupScroll;

		private float _cellWidth;

		private const float DEFAULT_SCALE_FACTOR = 7f;

		private const float FOCUSED_SCALE_FACTOR = 10f;

		private const int SCROLL_BOARD_VISIBILITY_COUNT = 4;

		private const int SCALE_MODEL_COUNT = 4;

		private const float SCALE_SCROLL_TOLERANCE = 1f;

		private List<KeyValuePair<Boards.BoardId, Boards.Board>> _boardList;

		private Quaternion[] _previousBoardQuaternions;

		private bool _hasEnabledScrollElements;

		private float _cachedScaleScrollPosition;

		private float _cachedScrollPosition;

		private bool _refreshOnLastPopupClosed;

		private List<BoardState> scrollBoards;

		private List<HoverboardOverlayHelper> boardHelpers;

		private List<OverlayIndex> boardIndices;

		private bool _oldHoverboardOwned;

		private bool _inappOverlayActive;

		private bool _popupActive;

		private bool _modelsEnabled;

		protected override void Init()
		{
		}

		private void HandleSafeArea()
		{
		}

		protected override void Show()
		{
		}

		protected override void Hide()
		{
		}

		public override void GainFocus()
		{
		}

		public override void LoseFocus()
		{
		}

		private void OnLastPopupClosed()
		{
		}

		private void RefreshIfPopupNotActive()
		{
		}

		private void InitializeSelectButton()
		{
		}

		private void InitializeTimer()
		{
		}

		private IEnumerator DelayedRefreshEventBoardAndUI()
		{
			return null;
		}

		private void RefreshEventBoardAndUI()
		{
		}

		private void OnThemeActiveStateChanged(Hoverboard.BoardAbility boardAbility)
		{
		}

		public void ShowHoverboardInMenu(bool willUpdateAnimation, bool willAllowSignatureAnimation, Hoverboard.BoardAbility ability = Hoverboard.BoardAbility.None)
		{
		}

		public void ShowHoverboardInScrollList()
		{
		}

		private void UpdateUIElements()
		{
		}

		private void ActivateEventRibbon(bool boardMatchesEvent)
		{
		}

		private void InitBoards()
		{
		}

		private IEnumerator DelayedInitCenterBoard()
		{
			return null;
		}

		private void ToggleScrollElements(bool enable)
		{
		}

		private void ClickedHoverboardTheme(int index)
		{
		}

		private void UpdateDisplayedModelWithTheme(Boards.BoardId boardId, int themeIndex)
		{
		}

		private void RefreshBoards()
		{
		}

		private void ShowTimer(bool showTimer, TimeSpan timeLeft)
		{
		}

		private void SetupThemes()
		{
		}

		public void ScrollClicked(Vector2 pos)
		{
		}

		private Boards.BoardId BoardTypeToCenterOn()
		{
			return Boards.BoardId.normal;
		}

		private T ElementToCenterOn<T>(List<T> elements, Boards.BoardId board)
		{
			return default;
		}

		private void ScaleScrollModels(bool forceUpdate = false)
		{
		}

		private void Update()
		{
		}

		private void UpdateBoardEnabledState()
		{
		}

		private void VerifyBoardAmount()
		{
		}

		private static void LogError(string msg, UnityEngine.Object context = null)
		{
		}

		private static void LogWarning(string msg, UnityEngine.Object context = null)
		{
		}
	}
}
