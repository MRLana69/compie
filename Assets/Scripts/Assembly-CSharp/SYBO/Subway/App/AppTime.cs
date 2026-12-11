using System;

namespace SYBO.Subway.App
{
	public class AppTime
	{
		private AppServerTime _serverTime;

		private AppClientTime _clientTime;

		private long _appStartTime;

		public DateTime ServerTime => default;

		public DateTime ClientTime => default;

		public DateTime ClientLocalTime => default;

		public DateTime ClientToday => default;

		public AppClientTime Client => null;

		public long ClientUnixTime => 0L;

		public long ClientUnixToday => 0L;

		public void Initialize()
		{
		}

		public long GetAppElapsedTime()
		{
			return 0L;
		}

		public DateTime FromUnixTime(long unixTime)
		{
			return default;
		}
	}
}
