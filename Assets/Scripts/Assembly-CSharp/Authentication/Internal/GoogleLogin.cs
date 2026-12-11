using System;
using System.Collections;
using System.Runtime.CompilerServices;
using Kiloo.Google;

namespace Authentication.Internal
{
	public class GoogleLogin : ILoginService
	{
		private GoogleSignInPlugin _google;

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
	}
}
