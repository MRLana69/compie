using System;
using System.Collections;
using System.Runtime.CompilerServices;
using Authentication.Internal;
using Kiloo.Common.Backend;
using Kiloo.Common.Backend.Authentication;
using UnityEngine;

namespace Authentication
{
	public class Auth
	{
		private class AuthResult
		{
			public bool success { get; set; }

			public Error error { get; set; }
		}

		private static Auth _instance;

		private const string DEFAULT_AUTH_BASE_URL = "https://auth.kiloo-games.com/";

		private const string ONLINESETTINGS_AUTH_URL_KEY = "kilooauth_url";

		private const bool ALLOW_ANONYMOUS_IN_EDITOR = true;

		private NativeLogin _native;

		private KilooAuth _kilooAuth;

		[CompilerGenerated]
		private Action m_authenticatedEvent;

		private const int LOGIN_VERSION = 1;

		private static Auth instance => null;

		private bool allowAnonymous => false;

		public static string kilooTag => null;

		public static bool isInitialized => false;

		public static bool isLoggedIn => false;

		public static bool isAuthorized => false;

		public static KilooAuth kilooAuth => null;

		public static string displayName => null;

		private event Action authenticatedEvent
		{
			add
			{
			}
			remove
			{
			}
		}

		public static event Action authenticated
		{
			add
			{
			}
			remove
			{
			}
		}

		private static bool IsSupported()
		{
			return false;
		}

		public static Coroutine Init(bool userActivated)
		{
			return null;
		}

		public static Coroutine SignOut()
		{
			return null;
		}

		public static void Reset()
		{
		}

		public static void CreateKilooAuth()
		{
		}

		private IEnumerator InitRoutine(bool allowSilentSignIn, bool allowSignInPrompt)
		{
			return null;
		}

		private IEnumerator InitNativeAndLoginAsync(bool allowSilentSignIn, bool allowSignInPrompt)
		{
			return null;
		}

		private IEnumerator LogoutAsync()
		{
			return null;
		}

		private void InitKilooAuth()
		{
		}

		private void OnUserCanceledLogin()
		{
		}

		public static void DeleteKilooAuthDebug()
		{
		}

		private static void Log(string msg, UnityEngine.Object obj = null)
		{
		}

		private static void LogError(string msg, UnityEngine.Object obj = null)
		{
		}
	}
}
