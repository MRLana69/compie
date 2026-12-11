using System;
using JetBrains.Annotations;
using Kiloo.Common.Backend.PurchaseValidation;
using SYBO.Subway.Promotion;
using UI.Generic;
using UI.Generic.Layout;
using UnityEngine;

namespace UI.Popups
{
	public class DuoBundlePopup : UIPopup
	{
		[Serializable]
		private class TexturePositioningData
		{
			public Vector3 position;

			public Vector3 rotation;

			public Vector3 scale;
		}

		[SerializeField]
		private UILabel _popupTitle;

		[SerializeField]
		private UILabel _popupSubTitle;

		[SerializeField]
		private TimerHelper _timerPrefab;

		[SerializeField]
		private Transform _timerContainer;

		[SerializeField]
		private Layout _timerLayout;

		[SerializeField]
		private UITexture _popupStickerTexture;

		[SerializeField]
		private TexturePositioningData _character1PositionData;

		[SerializeField]
		private TexturePositioningData _character2PositionData;

		[SerializeField]
		private TexturePositioningData _board1PositionData;

		[SerializeField]
		private TexturePositioningData _board2PositionData;

		[SerializeField]
		private UILabel _board1Label;

		[SerializeField]
		private UILabel _character1Label;

		[SerializeField]
		private Color _fontColorRegular;

		[SerializeField]
		private Color _fontColorPurchased;

		[SerializeField]
		private Color _bundle1BgColorHigh;

		[SerializeField]
		private Color _bundle1BgColorLow;

		[SerializeField]
		private Color _bundle2BgColorHigh;

		[SerializeField]
		private Color _bundle2BgColorLow;

		[SerializeField]
		private Color _bundlePurchasedBgColorHigh;

		[SerializeField]
		private Color _bundlePurchasedBgColorLow;

		[SerializeField]
		private UISprite _bgCharacter1;

		[SerializeField]
		private UISprite _bgBoard1;

		[SerializeField]
		private UISprite _board1CheckMark;

		[SerializeField]
		private UISprite _character1CheckMark;

		[SerializeField]
		private UITexture _character1Texture;

		[SerializeField]
		private UITexture _character2Texture;

		[SerializeField]
		private UITexture _board1Texture;

		[SerializeField]
		private UITexture _board2Texture;

		[SerializeField]
		private UILabel _labelBanner;

		[SerializeField]
		private UILabel _buttonText;

		private DuoPromotion _duoPromotion;

		private TimerHelper _timer;

		private bool _subscribed;

		private string CURRENT_PROMOTION;

		private bool _isCharacter1Owned;

		private bool _isCharacter2Owned;

		private bool _isBoard1Owned;

		private bool _isBoard2Owned;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		protected override void Init()
		{
		}

		private void InitializeTimer()
		{
		}

		private void SetupBoardsAndCharacters()
		{
		}

		private void SetupLabelsAndBackgrounds()
		{
		}

		protected override void Show()
		{
		}

		private void SetupTop()
		{
		}

		private void SetupCharacter(DuoPromotionEntry entry, UITexture characterTexture, TexturePositioningData characterPositioningData)
		{
		}

		private void SetupBoard(DuoPromotionEntry entry, UITexture boardTexture, TexturePositioningData boardPositioningData)
		{
		}

		private void SetupButton()
		{
		}

		[UsedImplicitly]
		public void OnCloseClicked()
		{
		}

		[UsedImplicitly]
		public void PurchaseBundle()
		{
		}

		private void OnPurchaseSuccess(string productId, bool wasRestored, IPurchaseValidationResult validationResult)
		{
		}

		private void OnItemRestored(string result)
		{
		}
	}
}
