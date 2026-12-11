using System;
using System.Collections;
using System.Runtime.CompilerServices;
using Kiloo.GameCenter;

namespace Authentication.Internal
{
	public class GameCenterLogin : ILoginService
	{
		private const float LOGIN_TIMEOUT = 5f;

		private GameCenterPlugin.LocalPlayer _user;

		private bool _isConsideredLoggedIn;

		private bool _waitForAuthEvent;

		[CompilerGenerated]
		private Action m_userCanceledLogin;

		public bool isLoggedIn => false;

		public string displayName => null;

		public string alias => null;

		public event Action userCanceledLogin
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public IEnumerator Login(bool allowSilentSignIn, bool allowSignInPrompt)
		{
			return null;
		}

		public IEnumerator Logout()
		{
			return null;
		}

		private void OnAuthenticateHandler(bool view, int errorCode, string error)
		{
		}
	}
}
