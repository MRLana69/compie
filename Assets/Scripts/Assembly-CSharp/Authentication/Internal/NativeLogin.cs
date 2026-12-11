using System;
using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Authentication.Internal
{
	public class NativeLogin
	{
		private const bool SIMULATE_IN_EDITOR = true;

		private readonly ILoginService _service;

		[CompilerGenerated]
		private Action m_userCanceledLogin;

		private bool isInitialized => false;

		public bool isLoggedIn => false;

		public string displayName => null;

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

		public Coroutine LoginAsync(bool allowSilentSignIn, bool allowSignInPrompt)
		{
			return null;
		}

		public Coroutine LogoutAsync()
		{
			return null;
		}

		private IEnumerator LoginRoutine(bool allowSilentSignIn, bool allowSignInPrompt)
		{
			return null;
		}

		private IEnumerator LogoutRoutine()
		{
			return null;
		}

		private static void Log(string msg, UnityEngine.Object obj = null)
		{
		}

		private static void LogError(string msg, UnityEngine.Object obj = null)
		{
		}
	}
}
