using System;

namespace SYBO.Subway.App
{
	internal class AppServerTime
	{
		private readonly object _updateLockObject;

		private readonly object _getLockObject;

		private int _nowCacheTicks;

		private DateTime _nowCache;

		private DateTime _lastServerTime;

		private DateTime _lastSyncTime;

		private AppClientTime _clientTime;

		private AppNetwork _network;

		public DateTime ServerTime => default;

		public void Initialize(AppClientTime clientTime)
		{
		}

		private void OnNetworkChanged(bool value)
		{
		}

		private void SetServerTime(DateTime serverTime)
		{
		}

		private void UpdateCachedTime()
		{
		}
	}
}
