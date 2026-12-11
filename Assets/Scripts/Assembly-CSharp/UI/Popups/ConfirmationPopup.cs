using System.Collections.Generic;
using JetBrains.Annotations;
using Kiloo.Common.LocalizationManager;
using UnityEngine;

namespace UI.Popups
{
	public class ConfirmationPopup : UIPopup
	{
		private const string LEGACY_PRIVACY_POLICY_POPUP_NAME = "PrivacyPolicyPopup";

		public static ConfirmationPopupVariant variant;

		public static Locale requestedLocale;

		[SerializeField]
		private UILabel _title;

		[SerializeField]
		private UILabel _description;

		[SerializeField]
		private UILabel _greenButtonText;

		[SerializeField]
		private UILabel _redButtonText;

		private Dictionary<ConfirmationPopupVariant, ConfirmationPopupVariantObject> _confirmationPopupVariants;

		private static ConfirmationPopup _instance;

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

		[UsedImplicitly]
		public void GreenClicked()
		{
		}

		[UsedImplicitly]
		public void RedClicked()
		{
		}

		private void QuitApplication()
		{
		}

		private void CancelRun()
		{
		}

		private void ChangeLanguage()
		{
		}

		private void ContactSupport()
		{
		}

		private void OpenPrivacyPolicy()
		{
		}

		private string GetLanguageDescriptionText()
		{
			return null;
		}

		private void SetVariants()
		{
		}

		private bool IsVariantValid(ConfirmationPopupVariant confirmationPopupVariant)
		{
			return false;
		}

		private static void CreateInstance(ConfirmationPopup confirmationPopup)
		{
		}
	}
}
