using System;
using JetBrains.Annotations;
using SYBO.Core.Logging;
using UnityEngine;

namespace SYBO.Network.Connection;

internal class NCListenerPlugin
{
	private class InternetCheckCallback : AndroidJavaProxy
	{
		private readonly Action<InternetCheckResponse> _responseCallback;

		public InternetCheckCallback(Action<InternetCheckResponse> responseCallback)
			: base((string)null)
		{
		}

		[UsedImplicitly]
		public void OnInternetStatusReceived(bool online, int timeMS)
		{
		}
	}

	private class NetworkStatusCallback : AndroidJavaProxy
	{
		private readonly Action<int> _responseCallback;

		public NetworkStatusCallback(Action<int> responseCallback)
			: base((string)null)
		{
		}

		[UsedImplicitly]
		public void OnReceivedNetworkStatus(int status)
		{
		}
	}

	private static string AndroidHelperClassName;

	private static string AndroidInternetCallbackInterfaceName;

	private static string AndroidNetworkStatusCallbackInterfaceName;

	private readonly Log _logger;

	private readonly AndroidJavaObject _javaHelperInst;

	public Action<NetworkStatus> OnReceiveNetworkStatus;

	public NCListenerPlugin(Log logger)
	{
	}

	public void ShutDown()
	{
	}
}
