using System;
using System.Collections.Generic;

namespace Kiloo.Common.HTTP.Internal
{
	internal static class Hosts
	{
		private class HostData
		{
			public DateTime backOffUntil;

			public double lastBackOffDuration;
		}

		private static readonly Dictionary<string, HostData> _hostData;

		public static void BackOff(string host, double minTime, double maxTime)
		{
		}

		public static void BackOff(string host, double seconds)
		{
		}

		public static void BackOff(string host, DateTime until)
		{
		}

		public static void DontBackOff(string host)
		{
		}

		public static double GetBackOffSeconds(string host)
		{
			return 0.0;
		}

		private static void Log(string msg)
		{
		}
	}
}
