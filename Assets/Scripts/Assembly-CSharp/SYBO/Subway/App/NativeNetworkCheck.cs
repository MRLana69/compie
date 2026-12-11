using System;
using System.Net.Http;
using System.Threading.Tasks;
using SYBO.Core.Logging;
using SYBO.Network.Connection;

namespace SYBO.Subway.App
{
	public class NativeNetworkCheck : AbstractNetworkCheck
	{
		private Log _logger;

		private bool _wasEverAvailable;

		private NetworkConnectionListener _status;

		public override NetworkStatus CurrentNetworkStatus => NetworkStatus.NoConnection;

		public override DateTime ServerTime => default;

		public override bool HasServerTime => false;

		public override bool IsAvailable => false;

		public override bool WasEverAvailable => false;

		public override void Initialize(HttpClient httpClient, Log log)
		{
		}

		public override Task<bool> ScheduleInternetConnectionCheck()
		{
			return null;
		}

		private void OnInternalAvailabilityChanged(bool value)
		{
		}
	}
}
