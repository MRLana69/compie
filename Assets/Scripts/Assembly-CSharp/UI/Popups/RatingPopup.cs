using JetBrains.Annotations;
using UI.Generic.Layout;
using UnityEngine;

namespace UI.Popups
{
	public class RatingPopup : CharacterPopup
	{
		[SerializeField]
		private UILabel bigLabel;

		[SerializeField]
		private UILabel pleaseLabel;

		[SerializeField]
		private UILabel rateButtonLabel;

		[SerializeField]
		private UILabel cancelButtonLabel;

		[SerializeField]
		private UILabel notAgainLabel;

		[SerializeField]
		private UIToggle notAgainCheckBox;

		[SerializeField]
		private Layout _checkMarkLayout;

		protected override float screenOffset => 0f;

		protected override void Show()
		{
		}

		[UsedImplicitly]
		public void OkClicked()
		{
		}

		[UsedImplicitly]
		public void CancelClicked()
		{
		}
	}
}
