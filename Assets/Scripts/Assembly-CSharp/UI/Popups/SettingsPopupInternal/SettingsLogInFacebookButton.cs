using System;
using JetBrains.Annotations;
using UI.Generic.Layout;
using UnityEngine;

namespace UI.Popups.SettingsPopupInternal
{
	public class SettingsLogInFacebookButton : MonoBehaviour
	{
		[SerializeField]
		private UILabel _title;

		[SerializeField]
		private UILabel _description;

		[SerializeField]
		private Layout _layout;

		[SerializeField]
		private UISprite _fbIcon;

		[SerializeField]
		private UISprite _spinner;

		[SerializeField]
		private GameObject _overlay;

		[SerializeField]
		private UISprite _fill;

		private SettingsPopup _settingsPopup;

		private bool _facebookLoginRunning;

		public void InitButton(SettingsPopup settingsPopup)
		{
		}

		[UsedImplicitly]
		private void OnClick()
		{
		}

		private void OnFacebookLoginResult(bool loggedIn)
		{
		}

		private void QueueFacebookFailSlideIn(Action onFinishCallback)
		{
		}

		private void OnFailSlideInFinish()
		{
		}

		private void FacebookStatusChanged(bool success)
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void SetToLogInState()
		{
		}

		private void SetToConnectingState()
		{
		}
	}
}
