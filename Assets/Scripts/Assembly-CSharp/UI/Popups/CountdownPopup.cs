using UnityEngine;

namespace UI.Popups
{
	public class CountdownPopup : UIPopup
	{
		[SerializeField]
		private UILabel _countdownStartingLabel;

		[SerializeField]
		private UILabel _countdownLabel;

		private Vector3 _cachedCountdownLabelScale;

		private CountdownPopupManager _countdownPopupManager;

		protected override void Init()
		{
		}

		protected override void Show()
		{
		}

		protected override void Hide()
		{
		}

		public override bool ShouldShowTopBar()
		{
			return false;
		}

		public override void BackButtonPressed()
		{
		}

		private void Update()
		{
		}

		private void OnCountdownEnded()
		{
		}
	}
}
