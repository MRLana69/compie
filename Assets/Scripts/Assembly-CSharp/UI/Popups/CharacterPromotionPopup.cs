using JetBrains.Annotations;
using SYBO.Subway.Info;
using SYBO.Subway.Promotion;
using UI.Generic;
using UI.Generic.Layout;
using UnityEngine;

namespace UI.Popups
{
	public class CharacterPromotionPopup : UIPopup
	{
		[SerializeField]
		private GameObject _topAnchor;

		[SerializeField]
		private UILabel _popupCharacterTitle;

		[SerializeField]
		private UILabel _popupCharacterSubTitle;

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
		private UISprite backgroundSprite;

		[SerializeField]
		private UISprite flashSprite;

		private CharacterPromotion characterPromotion;

		private const int CharacterSelectButtonWidth = 135;

		private const int CharacterSelectButtonHeight = 50;

		protected override float screenOffset => 0f;

		protected override void Init()
		{
		}

		private void OnCharacterPurchaseSuccess(Characters.CharacterId characterId, int themeId)
		{
		}

		protected override void Show()
		{
		}

		public override void GainFocus()
		{
		}

		public override void LoseFocus()
		{
		}

		protected override void Hide()
		{
		}

		private void InitializeTimer()
		{
		}

		private void SetupTop()
		{
		}

		private void SetupBottom()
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
	}
}
