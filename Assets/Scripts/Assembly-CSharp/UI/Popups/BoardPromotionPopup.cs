using Info;
using JetBrains.Annotations;
using SYBO.Subway.Promotion;
using UI.Generic;
using UI.Generic.Layout;
using UnityEngine;

namespace UI.Popups
{
	public class BoardPromotionPopup : UIPopup
	{
		private readonly Vector3 MODEL_POSITION;

		private const int SCREEN_REFERENCE_HEIGHT = 480;

		[SerializeField]
		private GameObject _topAnchor;

		[SerializeField]
		private UILabel _popupBoardTitle;

		[SerializeField]
		private UILabel _popupBoardSubTitle;

		[SerializeField]
		private UITexture _popupStickerTexture;

		[SerializeField]
		private TimerHelper _timerPrefab;

		[SerializeField]
		private Transform _timerContainer;

		[SerializeField]
		private Layout _timerLayout;

		private TimerHelper _timer;

		[SerializeField]
		private Transform _boardAnchor;

		[SerializeField]
		private BoardSelectButton _boardSelectButtonPrefab;

		[SerializeField]
		private Transform _boardSelectButtonParent;

		private BoardSelectButton _boardSelectButton;

		private BoardPromotion _boardPromotion;

		private const int BOARD_SELECT_BUTTON_WIDTH = 135;

		private const int BOARD_SELECT_BUTTON_HEIGHT = 50;

		[SerializeField]
		private UISprite _backgroundSprite;

		[SerializeField]
		private UISprite _flashSprite;

		protected override float screenOffset => 0f;

		protected override void Init()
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

		private void InitBoardAnchor()
		{
		}

		private void InitializeSelectButton()
		{
		}

		private void InitializeTimer()
		{
		}

		[UsedImplicitly]
		public void OnCloseClicked()
		{
		}

		private void SetupTop(Boards.BoardId boardId)
		{
		}

		private void OnDestroy()
		{
		}
	}
}
