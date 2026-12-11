using UI.Generic;
using UI.Generic.Layout;
using UnityEngine;

namespace UI.Popups
{
	public class BirthdayBoardPopup : UIPopup
	{
		[SerializeField]
		private GameObject _boardAnchor;

		[SerializeField]
		private UILabel _popupTitle;

		[SerializeField]
		private UILabel _popupSubTitle;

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
		private UILabel _labelGotoShop;

		[SerializeField]
		private UISprite _backgroundSprite;

		[SerializeField]
		private UISprite _flashSprite;

		[SerializeField]
		private HorizontalLayout _horizontalLayout;

		[SerializeField]
		private UIButtonOverlayOff _buttonOverlay;

		[SerializeField]
		private GameObject _tvIcon;

		[SerializeField]
		private UILabel _buttonLabel;

		[SerializeField]
		private GameObject _noConnectionIcon;

		private bool _buttonActive;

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

		private void SetupColors()
		{
		}

		private void SetupText()
		{
		}

		private void InitializeTimer()
		{
		}

		private void UpdateButton()
		{
		}

		public void OnClick()
		{
		}
	}
}
