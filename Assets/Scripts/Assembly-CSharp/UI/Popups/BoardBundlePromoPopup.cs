using JetBrains.Annotations;
using SYBO.Subway.Promotion;
using UI.Generic;
using UI.Generic.Layout;
using UnityEngine;

namespace UI.Popups
{
	public class BoardBundlePromoPopup : UIPopup
	{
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
		private UILabel _labelGotoShop;

		[SerializeField]
		private UISprite _backgroundSprite;

		[SerializeField]
		private UISprite _flashSprite;

		private BoardBundlePromotion _bundlePromotion;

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

		private void HideHoverboard()
		{
		}

		private void ShowHoverboard()
		{
		}

		private void InitBoardAnchor()
		{
		}

		private void InitializeTimer()
		{
		}

		[UsedImplicitly]
		public void OnCloseClicked()
		{
		}

		[UsedImplicitly]
		public void OnGoToShop()
		{
		}

		private void SetupTop()
		{
		}

		private void SetupBottom()
		{
		}

		private void OnDestroy()
		{
		}
	}
}
