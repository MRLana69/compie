using SYBO.Components.Localization.UIIntegration;
using SYBO.Components.UI;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class SettingsSlice : Slice
	{
		private const string EnabledKey = "ui.common.enabled";

		private const string DisabledKey = "ui.common.disabled";

		private const string OnKey = "ui.common.on";

		private const string OffKey = "ui.common.off";

		private const string TryAgainKey = "tryAgain";

		private const string ConnectionProblemKey = "connectionProblem";

		private const string WithdrawConsentTitleKey = "ui.myData.withdrawConsentTitle";

		private const string WithdrawConsentTextKey = "ui.myData.withdrawConsentText";

		private const string DataErrorKey = "ui.myData.dataError";

		private const string DataConnectionErrorKey = "ui.myData.connectionError";

		private const string DataRequestPendingTextKey = "ui.myData.requestCopyConfirmation";

		[SerializeField]
		private TextMeshProLocalized _selectedMusic;

		[SerializeField]
		private ToggleButton _musicButton;

		[SerializeField]
		private TextMeshProLocalized _musicStatusText;

		[SerializeField]
		private ToggleButton _soundEffectsButton;

		[SerializeField]
		private TextMeshProLocalized _soundEffectsStatusText;

		[SerializeField]
		private ToggleButton _topRunFriendsButton;

		[SerializeField]
		private TextMeshProLocalized _topRunFriendsStatusText;

		[SerializeField]
		private ToggleButton _remindersButton;

		[SerializeField]
		private TextMeshProLocalized _remindersStatusText;

		[SerializeField]
		private GameObject _remindersDivider;

		[SerializeField]
		private GameObject _remindersScrollViewItem;

		[SerializeField]
		private TextMeshProLocalized _currentLanguageText;

		[SerializeField]
		private TextMeshProLocalized _currentCountryText;

		[SerializeField]
		private CloudSaveFlow _onlineSave;

		[SerializeField]
		private TextMeshProUGUI _gamedataInfoText;

		[SerializeField]
		private RectTransform _settingsTransform;

		[SerializeField]
		private float _inRunHeight;

		[SerializeField]
		private TextMeshProUGUI _spaceLabel;

		public override void PrepareShow()
		{
		}

		private void RefreshSelectedMusic()
		{
		}

		private void RefreshCloudSaveState()
		{
		}

		public void ToggleMusic()
		{
		}

		private void SetMusicStatusText()
		{
		}

		private string OnUpdateMusicText()
		{
			return null;
		}

		public void ToggleSoundEffects()
		{
		}

		private void SetSoundEffectsStatusText()
		{
		}

		private string OnUpdateSoundText()
		{
			return null;
		}

		public void ToggleTopRunFriends()
		{
		}

		private void SetTopRunFriendsStatusText()
		{
		}

		private string OnUpdateTopRunText()
		{
			return null;
		}

		public void ToggleReminders()
		{
		}

		private void SetRemindersStatusText()
		{
		}

		private string OnUpdateRemindersText()
		{
			return null;
		}

		public void OpenMyDataPopup()
		{
		}

		public void VisitSupportWebpage()
		{
		}

		public void VisitPrivacyWebpage()
		{
		}

		public void VisitTermsOfServiceWebpage()
		{
		}

		private void ShowLeaveAppDialogWindow(string leaveContent, string targetURL)
		{
		}

		public void HandleOnChangeLanguage()
		{
		}

		public void HandleWithdrawConsentButton()
		{
		}

		public void HandleImproveAdExperienceButton()
		{
		}

		public void SetGamedataInfo()
		{
		}

		private void ShowErrorDialog(string headerText, string contentText)
		{
		}

		private void OnDestroy()
		{
		}

		public void CollectAndCopyUserData()
		{
		}
	}
}
