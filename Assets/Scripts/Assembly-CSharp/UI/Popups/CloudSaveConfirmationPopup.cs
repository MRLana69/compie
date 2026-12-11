using JetBrains.Annotations;
using UI.Generic;
using UI.Popups.CloudSaveConfirmationPopupInternal;
using UnityEngine;

namespace UI.Popups
{
	public class CloudSaveConfirmationPopup : UIPopup
	{
		[SerializeField]
		private UILabel _text;

		[SerializeField]
		private UILabel _badButton;

		[SerializeField]
		private UILabel _goodButton;

		[SerializeField]
		private UISprite _cornerIcon;

		[SerializeField]
		private UISprite _cornerAccentIcon;

		[SerializeField]
		private FitSpriteToWidget _fitCornerIcon;

		[SerializeField]
		private FitSpriteToWidget _fitCornerAccentIcon;

		private CloudSaveConfirmationPopupPayload _payload;

		protected override float screenOffset => 0f;

		protected override void Init()
		{
		}

		protected override void Show()
		{
		}

		private void SetupBasic()
		{
		}

		private void SetupConfirmation(CloudSaveConfirmationPopupPayload payload)
		{
		}

		[UsedImplicitly]
		public void BadButtonClicked()
		{
		}

		[UsedImplicitly]
		public void GoodButtonClicked()
		{
		}

		[UsedImplicitly]
		private void SetupDisconnect()
		{
		}

		[UsedImplicitly]
		private void SetupKeepLocal()
		{
		}

		[UsedImplicitly]
		private void SetupKeepOnline()
		{
		}

		[UsedImplicitly]
		private void SetupLoadProgress()
		{
		}

		private void FlurryLogConfirmationPopup(string parameterValue)
		{
		}
	}
}
