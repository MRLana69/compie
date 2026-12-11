using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace SYBO.Components.Utilities
{
	[Serializable]
	[ExecuteInEditMode]
	public class NetworkReachabilityMonitor : SingletonMonoBehaviour<NetworkReachabilityMonitor>
	{
		public UnityEvent OnNetworkReachabilityChanged;

		private const int TimeDelayBetweenPolling = 1;

		private NetworkReachability _previousNetworkReachability;

		private Coroutine _checkNetworkReachability;

		public bool IsNetworkReachable => false;

		public NetworkReachability NetworkReachability => NetworkReachability.NotReachable;

		protected override void SubclassInitialize()
		{
		}

		protected override void OnDestroy()
		{
		}

		private IEnumerator PollToCheckNetworkReachability()
		{
			return null;
		}
	}
}
