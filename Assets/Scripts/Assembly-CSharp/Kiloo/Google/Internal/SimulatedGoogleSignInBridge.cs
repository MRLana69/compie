using System;
using System.Collections;

namespace Kiloo.Google.Internal
{
	internal sealed class SimulatedGoogleSignInBridge : GoogleSignInBridge
	{
		[Serializable]
		public class Profile
		{
			public string displayName;

			public string userId;

			public string photoUrl;

			public string idToken;
		}

		[Serializable]
		public class SignInResult
		{
			public Profile profile;

			public int errorCode;

			public string errorMessage;
		}

		public string userId;

		public string displayName;

		public int signInError;

		public string signInErrorMessage;

		public float latency;

		private const string PHOTO_URL_FORMAT = "http://imaginary-photo-cdn.com/{0}/picture";

		private bool _connected;

		private bool _signedIn;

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

		private string MakeIdToken()
		{
			return null;
		}

		private IEnumerator WaitAndDo(float wait, Action action)
		{
			return null;
		}
	}
}
