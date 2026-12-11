using System;
using System.Net.Http;
using System.Threading.Tasks;
using SYBO.Core.Logging;
using SYBO.Network.Connection;

namespace SYBO.Subway.App
{
	public class AppNetwork
	{
		private const string ClientVersionHeader = "Client-Version";

		private const int HttpClientTimeout = 10000;

		private AbstractNetworkCheck _check;

		private Log _logger;

		public HttpClient HttpClient { get; private set; }

		public bool IsCompletelyOffline => false;

		public bool IsAvailable => false;

		public bool WasEverAvailable => false;

		public NetworkStatus CurrentNetworkStatus => NetworkStatus.NoConnection;

		public DateTime ServerTime => default;

		public bool HasServerTime => false;

		public event Action<bool> OnChanged
		{
			add
			{
			}
			remove
			{
			}
		}

		public void Initialize()
		{
		}

		public Task<bool> ScheduleInternetConnectionCheck()
		{
			return null;
		}
	}
}
