using JetBrains.Annotations;
using UI.Generic.Layout;
using UI.Popups;
using UI.Popups.WelcomeBackRewardPopupInternal;
using UnityEngine;

public class WelcomeBackRewardPopup : UIPopup
{
	public enum PopupState
	{
		Default = 0,
		OnlyWelcomeBackBoxShown = 1,
		OnlyBonusOfferBoxShown = 2
	}

	private const int WELCOME_BACK_BOX_BOTTOM_PADDING = 4;

	private const int BONUS_OFFER_BOX_BOTTOM_PADDING = 2;

	private const int DEFAULT_BOTTOM_PADDING = 2;

	private const float DEFAULT_POPUP_Y_POSITION = -14.8f;

	private const float CENTER_POPUP_Y_POSITION = 0f;

	private const string AD_OPTIONS_FORMAT = "{0};{1}";

	private const string AD_OPTIONS_NOT_AVAILABLE_VALUE = "-1";

	[SerializeField]
	private Transform _content;

	[SerializeField]
	private VerticalLayout _contentLayout;

	[SerializeField]
	private WelcomeBackBox _welcomeBackBox;

	[SerializeField]
	private BonusOfferBox _bonusOfferBox;

	[SerializeField]
	private UIWidget _bottomPadding;

	[SerializeField]
	private UIWidget[] _widgetsToUpdateOnSizeChange;

	private PopupState _currentState;

	protected override void Init()
	{
	}

	private void OnDestroy()
	{
	}

	protected override void Show()
	{
	}

	private void OnBonusOfferGiven()
	{
	}

	private void OnWelcomeBackItemGiven()
	{
	}

	private void OnWelcomeBackButtonClicked(WelcomeBackRewardItemPayload buttonPayload)
	{
	}

	private void OnBonusOfferButtonClicked(WelcomeBackRewardItemPayload buttonPayload)
	{
	}

	private void CheckIfShouldClosePopup()
	{
	}

	private void SwitchToState(PopupState state)
	{
	}

	private void ResetToDefaultPosition()
	{
	}

	private void CenterPopup()
	{
	}

	private void UpdatePopupWidgets()
	{
	}

	[UsedImplicitly]
	public void OnCloseButtonClicked()
	{
	}

	public override void ClosePopup()
	{
	}

	public void LogCurrentStatus(string result)
	{
	}

	private string GetAdOptionsAvailable()
	{
		return null;
	}
}
