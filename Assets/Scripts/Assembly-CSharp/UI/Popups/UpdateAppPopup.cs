using JetBrains.Annotations;
using UI.Generic.Layout;
using UnityEngine;

namespace UI.Popups
{
	public class UpdateAppPopup : CharacterPopup
	{
		private static bool _isUpdateNowOnScreen;

		private static bool _hasShownThisSession;

		[SerializeField]
		private UILabel _title;

		[SerializeField]
		private UILabel _buttonLabel;

		[SerializeField]
		private UILabel _changeListLabel;

		[SerializeField]
		private Layout _buttonLayout;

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

		[UsedImplicitly]
		public void CloseClicked()
		{
		}

		[UsedImplicitly]
		public void OkClicked()
		{
		}

		public static void AllowAgainThisSession()
		{
		}

		public override void GainFocus()
		{
		}

		public override void LoseFocus()
		{
		}

		public static void ShowIfNeeded()
		{
		}
	}
}
