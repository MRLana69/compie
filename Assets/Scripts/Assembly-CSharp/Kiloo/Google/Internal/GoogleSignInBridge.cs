using System;
using System.Collections;
using JetBrains.Annotations;
using UnityEngine;

namespace Kiloo.Google.Internal
{
	internal abstract class GoogleSignInBridge : MonoBehaviour, IGoogleSignInBridge, IDisposable
	{
		private class ConnectResult : IGoogleConnectResult
		{
			public string errorMessage { get; set; }

			public int errorCode { get; set; }
		}

		[Serializable]
		[UsedImplicitly]
		private class SignInResultReceivedPayload
		{
			public ProfilePayload profile;

			public string errorMessage;

			public int errorCode;
		}

		[Serializable]
		[UsedImplicitly]
		private class ProfilePayload
		{
			public string displayName;

			public string photoUrl;

			public string serverAuthCode;

			public string userId;
		}

		[Serializable]
		[UsedImplicitly]
		private class ConnectionSuspendedPayload
		{
			public int cause;
		}

		[Serializable]
		[UsedImplicitly]
		private class ConnectionFailedPayload
		{
			public string errorMessage;

			public int errorCode;
		}

		private class GoogleSignInResult : IGoogleSignInResult
		{
			public IGoogleProfile profile { get; set; }

			public string errorMessage { get; set; }

			public int errorCode { get; set; }
		}

		private class GoogleProfile : IGoogleProfile
		{
			public string displayName { get; set; }

			public string photoUrl { get; set; }

			public string serverAuthCode { get; set; }

			public string userId { get; set; }
		}

		private bool _connectionIsSuspended;

		private GoogleSignInBridgeRequest<IGoogleConnectResult> _pendingConnectRequest;

		private GoogleSignInBridgeRequest<IGoogleSignInResult> _pendingSignInRequest;

		private GoogleSignInBridgeRequest<IGoogleSignOutResult> _pendingSignOutRequest;

		public void Dispose()
		{
		}

		public bool IsConnected()
		{
			return false;
		}

		public Coroutine Connect(GoogleSignInBridgeRequest<IGoogleConnectResult> request)
		{
			return null;
		}

		public Coroutine SignIn(GoogleSignInBridgeRequest<IGoogleSignInResult> request, bool silent)
		{
			return null;
		}

		public Coroutine SignOut(GoogleSignInBridgeRequest<IGoogleSignOutResult> request)
		{
			return null;
		}

		protected abstract bool PluginIsConnected();

		protected abstract void PluginConnect();

		protected abstract bool PluginSignIn(bool silent);

		protected abstract bool PluginSignOut();

		private IEnumerator ConnectCoroutine([NotNull] GoogleSignInBridgeRequest<IGoogleConnectResult> request)
		{
			return null;
		}

		private IEnumerator SignInCoroutine(GoogleSignInBridgeRequest<IGoogleSignInResult> request, bool silent)
		{
			return null;
		}

		private IEnumerator SignOutCoroutine(GoogleSignInBridgeRequest<IGoogleSignOutResult> request)
		{
			return null;
		}

		private IGoogleSignInResult ToGoogleSignInResult(SignInResultReceivedPayload signInResultReceivedPayload)
		{
			return null;
		}

		private IGoogleProfile ToGoogleProfile(ProfilePayload profile)
		{
			return null;
		}

		[UsedImplicitly]
		private void OnGoogleConnected()
		{
		}

		[UsedImplicitly]
		private void OnGoogleConnectionSuspended(string payload)
		{
		}

		[UsedImplicitly]
		private void OnGoogleConnectionFailed(string payload)
		{
		}

		[UsedImplicitly]
		private void OnGoogleSignInResultReceived(string payload)
		{
		}

		[UsedImplicitly]
		private void OnGoogleSignedOut()
		{
		}
	}
}
