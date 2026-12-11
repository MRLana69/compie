using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SYBO.Core.Logging;
using SYBO.Network.Connection;

namespace SYBO.Subway.App
{
	public class HttpClientNetworkCheck : AbstractNetworkCheck
	{
		private const string PollingSite = "https://subway.prod.sybo.net/";

		private const int PollTimeDelayMilliseconds = 15000;

		private const int NoNetworkRecovery = 3000;

		private readonly object _syncLock;

		private CancellationTokenSource _cancellationTokenSource;

		private CancellationTokenSource _cancellationTokenSourceFocus;

		private TaskScheduler _mainThreadScheduler;

		private bool _isAvailable;

		private bool _wasEverAvailable;

		private bool _paused;

		private DateTime _lastServerTime;

		private bool _hasServerTime;

		private HttpClient _httpClient { get; set; }

		private Task<bool> NetworkUpdateTask { get; set; }

		public override NetworkStatus CurrentNetworkStatus => NetworkStatus.NoConnection;

		public override DateTime ServerTime => default;

		public override bool HasServerTime => false;

		public override bool IsAvailable => false;

		public override bool WasEverAvailable => false;

		private void SetAvailableAs(bool value)
		{
		}

		public override void Initialize(HttpClient httpClient, Log log)
		{
		}

		private void HandleApplicationQuit()
		{
		}

		private void HandleApplicationPause(bool onFocus)
		{
		}

		private Task PollNetworkReachability()
		{
			return null;
		}

		public override Task<bool> ScheduleInternetConnectionCheck()
		{
			return null;
		}

		private Task<bool> UpdateNetworkReachability(CancellationToken token)
		{
			return null;
		}

		private void NotifyAvailabilityChanged(bool status)
		{
		}

		private void Destroy()
		{
		}
	}
}
