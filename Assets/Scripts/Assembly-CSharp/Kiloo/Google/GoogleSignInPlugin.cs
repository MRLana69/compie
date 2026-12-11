using System;
using System.Collections;
using System.Runtime.CompilerServices;
using Kiloo.Google.Internal;
using UnityEngine;

namespace Kiloo.Google
{
	public sealed class GoogleSignInPlugin
	{
		public delegate void ProfileUpdatedHandler(IGoogleProfile oldProfile, IGoogleProfile newProfile);

		private readonly IGoogleSignInBridge _bridge;

		[CompilerGenerated]
		private ProfileUpdatedHandler m_profileUpdated;

		public static bool isSupported => false;

		public static GoogleSignInPlugin instance { get; private set; }

		public bool profileIsUpdated { get; private set; }

		public IGoogleProfile profile { get; private set; }

		public bool isSignedIn => false;

		public static bool isInitialized => false;

		public event ProfileUpdatedHandler profileUpdated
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

		private GoogleSignInPlugin()
		{
		}

		public static void Init()
		{
		}

		public Coroutine SignIn(GoogleSignInPluginRequest request = null, Action<GoogleSignInPluginRequest> onComplete = null)
		{
			return null;
		}

		public Coroutine SignOut(GoogleSignInPluginRequest request = null, Action<GoogleSignInPluginRequest> onComplete = null)
		{
			return null;
		}

		private IEnumerator SignInCoroutine(GoogleSignInPluginRequest request, Action<GoogleSignInPluginRequest> onComplete)
		{
			return null;
		}

		private IEnumerator SignOutCoroutine(GoogleSignInPluginRequest request, Action<GoogleSignInPluginRequest> onComplete)
		{
			return null;
		}

		private void UpdateProfile(IGoogleProfile newProfile)
		{
		}

		private void CompleteRequest(GoogleSignInPluginRequest request, Action<GoogleSignInPluginRequest> onComplete, string context, IGoogleProfile requestProfile = null, int errorCode = 0, string errorMessage = null)
		{
		}

		private static bool AreEqual(IGoogleProfile a, IGoogleProfile b)
		{
			return false;
		}

		private static void LogError(string msg)
		{
		}

		private static void Log(string msg, params object[] args)
		{
		}
	}
}
