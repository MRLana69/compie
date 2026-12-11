using UnityEngine;

namespace UI.Popups.WelcomeBackRewardPopupInternal
{
	public class WelcomeBackBox : WelcomeBackRewardPopupBox
	{
		private WelcomeBackRewardItemButton _spawnedWelcomeBackButton;

		private WelcomeBackRewardPopup _welcomeBackRewardPopup;

		[SerializeField]
		private UILabel _welcomeBackTitleLabel;

		[SerializeField]
		private Transform _buttonParent;

		[SerializeField]
		private GameObject _welcomeBackBoxGo;

		private void Awake()
		{
		}

		private void InitButton()
		{
		}

		public void Show()
		{
		}

		public void Hide()
		{
		}

		private void UpdateLabels()
		{
		}

		public string GetWelcomeBackItemDescription()
		{
			return null;
		}
	}
}
