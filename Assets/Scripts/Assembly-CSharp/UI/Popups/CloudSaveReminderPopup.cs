using JetBrains.Annotations;
using UnityEngine;

namespace UI.Popups
{
	public class CloudSaveReminderPopup : UIPopup
	{
		[SerializeField]
		private UILabel _headline;

		[SerializeField]
		private UILabel _subline;

		[SerializeField]
		private UILabel _messageLabel;

		[SerializeField]
		private UILabel _disableLabel;

		[SerializeField]
		private UILabel _fixLabel;

		[SerializeField]
		private UIWidget _skyline;

		[SerializeField]
		private UISprite _background;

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

		[UsedImplicitly]
		public void DisableClicked()
		{
		}

		[UsedImplicitly]
		public void FixClicked()
		{
		}

		[UsedImplicitly]
		public void CloseClicked()
		{
		}

		private void FlurryLogOnButtonClicked(string buttonClicked)
		{
		}
	}
}
