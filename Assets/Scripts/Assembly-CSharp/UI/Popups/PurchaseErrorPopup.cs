using UnityEngine;

namespace UI.Popups
{
	public class PurchaseErrorPopup : UIPopup
	{
		[SerializeField]
		private UILabel _title;

		[SerializeField]
		private UILabel _description;

		[SerializeField]
		private UILabel _okButtonLabel;

		private bool isInRun => false;

		protected override float screenOffset => 0f;

		public override bool ShouldShowTopBar()
		{
			return false;
		}

		protected override void Show()
		{
		}

		protected override void Hide()
		{
		}
	}
}
