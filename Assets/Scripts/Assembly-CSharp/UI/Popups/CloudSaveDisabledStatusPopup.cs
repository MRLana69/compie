using System.Collections;
using JetBrains.Annotations;
using UI.Generic.Layout;
using UnityEngine;

namespace UI.Popups
{
	public class CloudSaveDisabledStatusPopup : UIPopup
	{
		[SerializeField]
		private UILabel _headline;

		[SerializeField]
		private UILabel _message1;

		[SerializeField]
		private UILabel _message2;

		[SerializeField]
		private UILabel _buttonLabel;

		[SerializeField]
		private UISprite _background;

		[SerializeField]
		private UIWidget _skyline;

		[SerializeField]
		private Layout _horizontalLayout;

		[SerializeField]
		private Layout _verticalLayout;

		[SerializeField]
		private UIButtonOverlayOff _buttonOverlay;

		[SerializeField]
		private UISprite _spinner;

		[SerializeField]
		private UISprite _glow;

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

		private void SetupBasic()
		{
		}

		private void ResetPopup()
		{
		}

		[UsedImplicitly]
		public void ButtonClicked()
		{
		}

		private IEnumerator ButtonClicked_Routine()
		{
			return null;
		}
	}
}
