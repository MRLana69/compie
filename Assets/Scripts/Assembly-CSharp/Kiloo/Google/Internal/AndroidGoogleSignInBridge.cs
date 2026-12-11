using JetBrains.Annotations;
using UnityEngine;

namespace Kiloo.Google.Internal
{
	internal sealed class AndroidGoogleSignInBridge : GoogleSignInBridge
	{
		private AndroidJavaObject _plugin;

		[UsedImplicitly]
		private void Awake()
		{
		}

		private bool PluginInit()
		{
			return false;
		}

		protected override bool PluginIsConnected()
		{
			return false;
		}

		protected override void PluginConnect()
		{
		}

		protected override bool PluginSignIn(bool silent)
		{
			return false;
		}

		protected override bool PluginSignOut()
		{
			return false;
		}

		public static bool IsSupported()
		{
			return false;
		}

		public static GoogleSignInBridge Create()
		{
			return null;
		}
	}
}
