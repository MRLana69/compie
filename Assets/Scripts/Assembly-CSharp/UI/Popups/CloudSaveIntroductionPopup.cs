using System.Collections;
using JetBrains.Annotations;
using UnityEngine;

namespace UI.Popups
{
	public class CloudSaveIntroductionPopup : UIPopup
	{
		private enum HideAction
		{
			None = 0,
			Closed = 1,
			Saved = 2,
			Refreshed = 3
		}

		[SerializeField]
		private UILabel _header;

		[SerializeField]
		private UILabel _speechBubbleText;

		[SerializeField]
		private UILabel _bottomText;

		[SerializeField]
		private UIWidget _skyline;

		[SerializeField]
		private UIWidget _skylineFiller;

		[SerializeField]
		private UILabel _buttonText;

		[SerializeField]
		private UIButtonOverlayOff _buttonOverlay;

		[SerializeField]
		private UISprite _spinner;

		private bool _isLoggedInNative;

		private HideAction _hideSourceAction;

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

		private void Localize()
		{
		}

		private void SetupBasic()
		{
		}

		private void LocalizeLoggedIn()
		{
		}

		private void LocalizeLoggedOut()
		{
		}

		[UsedImplicitly]
		public void CloseClicked()
		{
		}

		[UsedImplicitly]
		public void SaveNowClicked()
		{
		}

		private IEnumerator LoginRoutine()
		{
			return null;
		}

		private void LogLastShownTime()
		{
		}

		private void FlurryLogCloudSaveEnabled()
		{
		}

		private void FlurryLogPopupShown(string clickType)
		{
		}
	}
}
