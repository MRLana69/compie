using System.Collections.Generic;
using UI.Generic.Layout;
using UI.Popups.SettingsPopupInternal;
using UnityEngine;

namespace UI.Popups
{
	public class SettingsPopup : UIPopup
	{
		[SerializeField]
		private UISprite _fill;

		[SerializeField]
		private UISprite _outline;

		[SerializeField]
		private VerticalLayout _layout;

		[SerializeField]
		private UILabel _titleLabel;

		[SerializeField]
		private UILabel _version;

		[SerializeField]
		private UILabel _contactInfo;

		[SerializeField]
		private UIScrollView _scrollView;

		[SerializeField]
		private GameObject _debugButton;

		[SerializeField]
		private SettingsButton _settingsButtonPrefab;

		[SerializeField]
		private SettingsLogInFacebookButton _facebookLoginButtonPrefab;

		[SerializeField]
		private UISprite _settingsDividerPrefab;

		[SerializeField]
		private UIPanel _panel;

		private SettingsButton _topRunChallengersButton;

		private SettingsButton _facebookLogoutButton;

		private SettingsLogInFacebookButton _facebookLoginButton;

		private SettingsButton _reminderButton;

		private SettingsButton _supportButton;

		private SettingsButton _languageSelectionButton;

		private SettingsButton _withdrawConsentButton;

		private SettingsButton _onlineSaveButton;

		private SettingsButton _promoCodeButton;

		private List<UISprite> _extraDividers;

		private const int BACKGROUND_FILL_HEIGHT_NORMAL = 432;

		private const int BACKGROUND_FILL_HEIGHT_TUTORIAL = 310;

		private const int BACKGROUND_FILL_HEIGHT_TUTORIAL_OFFSET = 60;

		private float _lastScrollPositionY;

		private float _instantiatedPanelYPosition;

		private int _previousButtonAmount;

		protected override float screenOffset => 0f;

		protected override void Init()
		{
		}

		public override void GainFocus()
		{
		}

		private void SetupBasic()
		{
		}

		private UISprite AddDivider()
		{
			return null;
		}

		private void LoadAllButtons()
		{
		}

		protected override void Show()
		{
		}

		private void AddHooks()
		{
		}

		private void UpdatePopupDimension(bool tutorialCompleted)
		{
		}

		protected override void Hide()
		{
		}

		private void RemoveHooks()
		{
		}

		private void OnApplicationResumed()
		{
		}

		public void LoggedOutOfFacebook()
		{
		}

		public void ConnectedToFacebook()
		{
		}

		private void SaveCurrentScrollPosition()
		{
		}

		private void ScrollToPreviousPositionIfNeeded()
		{
		}

		private int GetAmountOfButtons()
		{
			return 0;
		}
	}
}
