using JetBrains.Annotations;
using UnityEngine;

namespace UI.Popups
{
	public class WithdrawConsentPopup : UIPopup
	{
		[SerializeField]
		private UILabel _header;

		[SerializeField]
		private UILabel _bodyText;

		[SerializeField]
		private UILabel _requirement;

		[SerializeField]
		private UILabel _verification;

		[SerializeField]
		private UILabel _okLabel;

		[SerializeField]
		private UILabel _cancelLabel;

		protected override float screenOffset => 0f;

		protected override void Init()
		{
		}

		[UsedImplicitly]
		public void WithdrawClicked()
		{
		}

		[UsedImplicitly]
		public void OnClose()
		{
		}

		[UsedImplicitly]
		public void OnNoClicked()
		{
		}

		private void LogWithdraw(string result)
		{
		}
	}
}
