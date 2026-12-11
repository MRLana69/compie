using System;
using Info;
using JetBrains.Annotations;
using Kiloo.Common.Backend.PurchaseValidation;
using SYBO.Subway.Info;
using UI.Generic;
using UI.Generic.Layout;
using UI.RenderTexture;
using UnityEngine;

namespace UI.Screens.StoreScreenInternal
{
	public class StoreEventContainerSmall : MonoBehaviour
	{
		public enum EventCellButtonAction
		{
			RedirectToScreen = 0,
			OpenPopup = 1,
			Buy = 2
		}

		[SerializeField]
		private bool _wideCell;

		[SerializeField]
		private UISprite _fill;

		[SerializeField]
		private VerticalLayout _rightLayout;

		[SerializeField]
		private UILabel _titleText;

		[SerializeField]
		private UILabel _descriptionText;

		[SerializeField]
		private UITexture _texture;

		[SerializeField]
		private GameObject _themeParent;

		[SerializeField]
		private VerticalLayout _themeLayout;

		[SerializeField]
		private UILabel _boardTheme1Titel;

		[SerializeField]
		private UISprite _boardTheme1Background;

		[SerializeField]
		private UISprite _boardTheme1Icon;

		[SerializeField]
		private GameObject _boardTheme1CheckmarkIcon;

		[SerializeField]
		private FitSpriteToWidget _boardTheme1IconFitter;

		[SerializeField]
		private UILabel _boardTheme2Titel;

		[SerializeField]
		private UISprite _boardTheme2Background;

		[SerializeField]
		private UISprite _boardTheme2Icon;

		[SerializeField]
		private GameObject _boardTheme2CheckmarkIcon;

		[SerializeField]
		private FitSpriteToWidget _boardTheme2IconFitter;

		[SerializeField]
		private RenderTextureObject _starObject;

		[SerializeField]
		private UIButtonOverlayOff _buyButton;

		[SerializeField]
		private Layout _buyButtonLayout;

		[SerializeField]
		private UILabel _buyButtonLabel;

		[SerializeField]
		private UISprite _buyButtonPriceIcon;

		[SerializeField]
		private FitSpriteToWidget _buyButtonPriceIconFitter;

		[SerializeField]
		private UISprite _buyButtonCheckedSprite;

		[SerializeField]
		private UILabel _timerTextLabel;

		[SerializeField]
		private AlignTimer _alignTimer;

		private StoreEventContainerPayload _payload;

		private PurchaseData.UnlockType _priceType;

		private string _purchaseID;

		private string _boardBundle1PurchaseID;

		private string _boardBundle2PurchaseID;

		private bool _subscribed;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		public void Setup(StoreEventContainerPayload payload)
		{
		}

		private string GetPriceTypeIconName(PurchaseData.UnlockType type)
		{
			return null;
		}

		private bool IsHoverboardThemesOwned()
		{
			return false;
		}

		private void UpdateButton()
		{
		}

		private void SetupModel()
		{
		}

		public void SetTimeRemaining(TimeSpan ts)
		{
		}

		private void Update()
		{
		}

		[UsedImplicitly]
		public void OnButtonClicked()
		{
		}

		private void OnPurchaseSuccess(string productId, bool wasRestored, IPurchaseValidationResult validationResult)
		{
		}

		private void OnCharacterUnlocked(Characters.CharacterId characterId, bool b)
		{
		}

		private void OnBoardUnlocked(Boards.BoardId boardIdUnlocked)
		{
		}
	}
}
