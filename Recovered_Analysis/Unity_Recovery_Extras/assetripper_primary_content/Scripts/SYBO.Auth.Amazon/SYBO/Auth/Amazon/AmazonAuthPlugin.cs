using System;
using JetBrains.Annotations;
using UnityEngine;

namespace SYBO.Auth.Amazon;

internal class AmazonAuthPlugin
{
	private class SignInCallback : AndroidJavaProxy
	{
		private readonly Action<string, string, string> _onSuccess;

		private readonly Action<string, bool> _onError;

		public SignInCallback(Action<string, string, string> onSuccess, Action<string, bool> onError)
			: base((string)null)
		{
		}

		[UsedImplicitly]
		public void OnError(string error, bool wasCancel)
		{
		}

		[UsedImplicitly]
		public void OnSuccess(string userID, string userName, string authToken)
		{
		}
	}

	private readonly AndroidJavaObject _unityActivity;

	private readonly AndroidJavaClass _pluginWrapper;

	public AmazonAuthRequest StartAuthRequest()
	{
		return null;
	}

	public void Disconnect()
	{
	}
}
