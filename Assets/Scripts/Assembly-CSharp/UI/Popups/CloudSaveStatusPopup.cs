using System.Collections;
using JetBrains.Annotations;
using UnityEngine;

namespace UI.Popups
{
	public class CloudSaveStatusPopup : UIPopup
	{
		private enum Status
		{
			Ok = 0,
			Error = 1,
			Conflict = 2
		}

		private Status _screenStatus;

		[SerializeField]
		private UILabel _headline;

		[SerializeField]
		private UILabel _subline;

		[SerializeField]
		private UILabel _bannerTopLabel;

		[SerializeField]
		private UILabel _bannerBottomLabel;

		[SerializeField]
		private UILabel _disconnectLabel;

		[SerializeField]
		private UILabel _statusLabel;

		[SerializeField]
		private UILabel _buttonLabel;

		[SerializeField]
		private UISprite _banner;

		[SerializeField]
		private UIWidget _skyline;

		[SerializeField]
		private UISprite _statusSprite;

		[SerializeField]
		private UISprite _background;

		[SerializeField]
		private GameObject _rays;

		[SerializeField]
		private GameObject _button;

		[SerializeField]
		private UIButtonOverlayOff _buttonOverlay;

		[SerializeField]
		private UISprite _spinner;

		[SerializeField]
		private GameObject _closeButton;

		private bool _authRoutineRunning;

		protected override float screenOffset => 0f;

		protected override void Init()
		{
		}

		protected override void Show()
		{
		}

		public override void ClosePopup()
		{
		}

		public override void BackButtonPressed()
		{
		}

		public override void GainFocus()
		{
		}

		private IEnumerator DelayedGainFocus()
		{
			return null;
		}

		private void SetupBasic()
		{
		}

		private void ResetPopup()
		{
		}

		private void SetupStatus()
		{
		}

		private void SetupSavedStatus()
		{
		}

		private void SetupErrorStatus()
		{
		}

		private void SetupConflictStatus()
		{
		}

		[UsedImplicitly]
		public void ButtonClicked()
		{
		}

		[UsedImplicitly]
		public void DisconnectClicked()
		{
		}

		private IEnumerator AuthRoutine()
		{
			return null;
		}
	}
}
