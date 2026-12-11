using Info;
using JetBrains.Annotations;
using SYBO.Subway.Info;
using UI.Generic.Layout;
using UI.Screens;
using UnityEngine;

namespace UI
{
	public class CharacterSelectButton : MonoBehaviour
	{
		private enum ButtonStates
		{
			Buy = 0,
			Select = 1,
			BuyWithInapp = 2,
			Facebook = 3,
			Collect = 4,
			TokenLocked = 5,
			View = 6
		}

		public enum ButtonContext
		{
			CharacterScreen = 0,
			CharacterNameEventPopup = 1,
			LimitedCharacterPopup = 2,
			CharacterPromotion = 3
		}

		public enum StickerType
		{
			None = 0,
			Event = 1,
			Limited = 2,
			Gift = 3
		}

		private UIButtonOverlayOff _uiButtonOverlayOff;

		[SerializeField]
		private GameObject _buyContent;

		[SerializeField]
		private UILabel _priceLabel;

		[SerializeField]
		private UISprite _keySprite;

		[SerializeField]
		private UISprite _coinSprite;

		[SerializeField]
		private Layout _buyLayout;

		[SerializeField]
		private GameObject _selectContent;

		[SerializeField]
		private UILabel _labelSelected;

		[Space]
		[SerializeField]
		private GameObject _lockedThemeContent;

		[SerializeField]
		private Layout _themeTopLayout;

		[SerializeField]
		private Layout _themeBottomLayout;

		[SerializeField]
		private UISprite _notAvailableThemeCoin;

		[SerializeField]
		private UISprite _notAvailableThemeKey;

		[SerializeField]
		private UILabel _notAvailableThemeAmount;

		[SerializeField]
		private UILabel _notAvailableThemeFeedback;

		[SerializeField]
		[Space]
		private GameObject _lockedTokenContent;

		[SerializeField]
		private UILabel _progressLabel;

		[SerializeField]
		private UISprite _tokenSprite;

		[Space]
		[SerializeField]
		private GameObject _blockedTokenThemeContent;

		[SerializeField]
		private UILabel _unlockFirst;

		[SerializeField]
		private GameObject _buyWithInappContent;

		[SerializeField]
		private UILabel _labelBuyWithInapp;

		[SerializeField]
		private GameObject _facebookContent;

		[SerializeField]
		private GameObject _facebookOfflineContent;

		[SerializeField]
		private UILabel _facebookOfflineLabel;

		[SerializeField]
		private Layout _facebookOfflineLayout;

		[SerializeField]
		private GameObject _facebookLoadingContent;

		[SerializeField]
		private UILabel _facebookLoadingLabel;

		[SerializeField]
		private Layout _facebookLoadingLayout;

		[SerializeField]
		private GameObject _stickerContent;

		[SerializeField]
		private UISprite _backgroundSticker;

		[SerializeField]
		private UISprite _eventIcon;

		[SerializeField]
		private UISprite _giftIcon;

		[SerializeField]
		private UISprite _clockIcon;

		[SerializeField]
		private GameObject _collectContent;

		[SerializeField]
		private UILabel _labelCollect;

		[SerializeField]
		private GameObject _smallFirstPurchaseBonusBannerGo;

		[SerializeField]
		private GameObject _viewContent;

		[SerializeField]
		private Layout _viewLayout;

		[SerializeField]
		private UILabel _labelView;

		private Characters.CharacterId _currentlyShownModelId;

		private Characters.Model _modelData;

		private int _currentlyShownThemeIndex;

		private Outfit _modelOutfit;

		private PurchaseData.UnlockType _unlockType;

		private bool _isCharacterOwned;

		private bool _isThemeOwned;

		private int _unlockPrice;

		private const string TEXT_PROGRESS = "{0} / {1}";

		private bool _hasInited;

		private bool _buyCharacterWithIapEventIsRunning;

		private ButtonStates _activeState;

		private ButtonContext _buttonContext;

		private CharacterScreenManager _managerInstance;

		private void SetButtonState(ButtonStates state)
		{
		}

		public void InitButton(ButtonContext newContext)
		{
		}

		public void SetSticker(StickerType type)
		{
		}

		public bool CurrentlyShownCharacterMatchesEventItem()
		{
			return false;
		}

		public void ReloadButton(bool overrideCharacter = false, Characters.CharacterId newCharacter = Characters.CharacterId.slick)
		{
		}

		private void UpdateUIForFacebookState()
		{
		}

		private void SetToFacebookLoadingState()
		{
		}

		private void SetToFacebookOfflineState()
		{
		}

		private void UpdateUIForBuyWithInappState()
		{
		}

		private void UpdateUIForSelectState()
		{
		}

		private void UpdateUIForCollectState()
		{
		}

		private void UpdateUIForBuyState()
		{
		}

		private void UpdateUIForViewState()
		{
		}

		private void SetUIToSelectGreenState()
		{
		}

		private void SetUIToSelectedBlueState()
		{
		}

		private void SetUIToNotTappable()
		{
		}

		private void ShowLockedTokenForCharacterContent()
		{
		}

		private void ShowLockedTokenForOutfitContent()
		{
		}

		[UsedImplicitly]
		public void OnClick()
		{
		}

		private void PurchaseCharacter(bool withInAppPurchase)
		{
		}
	}
}
