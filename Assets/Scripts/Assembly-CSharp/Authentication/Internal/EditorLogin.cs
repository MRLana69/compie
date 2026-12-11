using System;
using System.Collections;
using System.Runtime.CompilerServices;

namespace Authentication.Internal
{
	public class EditorLogin : ILoginService
	{
		private const float SIMULATED_LOGIN_TIME = 1f;

		private const float SIMULATED_LOGOUT_TIME = 0.5f;

		private const bool SIMULATE_LOGIN_FAIL = false;

		private const string SIMULATED_USER_NAME = "EditorUser";

		private const string SIMULATED_USER_ALIAS = "EditorAlias";

		[CompilerGenerated]
		private Action m_userCanceledLogin;

		public bool isLoggedIn { get; private set; }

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
	}
}
