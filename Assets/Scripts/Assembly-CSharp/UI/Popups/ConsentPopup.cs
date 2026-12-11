using JetBrains.Annotations;
using UI.Generic;
using UI.Screens;
using UnityEngine;

namespace UI.Popups
{
	public class ConsentPopup : UIScreen
	{
		[SerializeField]
		private UILabel _consentLongDetails;

		[SerializeField]
		private UILabel _consentAffirmation;

		[SerializeField]
		private UILabel _okLabel;

		[SerializeField]
		private UILabel _acceptLabel;

		[SerializeField]
		private UIButtonOverlayOff _okButton;

		[SerializeField]
		private UISprite _acceptButtonFill;

		[SerializeField]
		private UISprite _acceptButtonOverlay;

		private ButtonText _okButtonText;

		[SerializeField]
		private UISprite _checkMarkSprite;

		private bool _isAcceptChecked;

		private TweenAlpha _checkMarkTweenCoroutine;

		protected override void Init()
		{
		}

		protected override void Show()
		{
		}

		public override bool ShouldShowTopBar()
		{
			return false;
		}

		public override void BackButtonPressed()
		{
		}

		private void RefreshLabels()
		{
		}

		[UsedImplicitly]
		public void CheckboxClicked()
		{
		}

		[UsedImplicitly]
		public void AllowClicked()
		{
		}

		[UsedImplicitly]
		public void PrivacyPolicyClicked(UILabel label)
		{
		}

		[UsedImplicitly]
		public void English()
		{
		}

		[UsedImplicitly]
		public void French()
		{
		}

		[UsedImplicitly]
		public void Italian()
		{
		}

		[UsedImplicitly]
		public void German()
		{
		}

		[UsedImplicitly]
		public void Spanish()
		{
		}

		[UsedImplicitly]
		public void Portuguese()
		{
		}

		private void SetLanguage(string locale)
		{
		}
	}
}
